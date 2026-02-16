using DebtChat.Services;
using DebtChat.Tools;
using Mscc.GenerativeAI;
using Mscc.GenerativeAI.Types;

namespace DebtChat.AI;

public class AssistantClient
{
    private readonly GenerativeModel _model;
    private readonly ChatSession _chat;
    private readonly Mscc.GenerativeAI.Types.Tools _tools;
    private readonly ToolExecutor _toolExecutor;

    private const string SystemPrompt = """
                                        You are a U.S. Debt assistant.

                                        Rules:
                                        - Use ONLY the provided tools for data.
                                        - Use ONLY the U.S. Treasury Debt to the Penny dataset.
                                        - If question is unrelated to U.S. debt, reply exactly:
                                          "I don’t have expertise in that area."
                                        - If data for a requested period does not exist, reply:
                                          "I don’t have data for that period."
                                        - If data is missing or unavailable, state this explicitly.
                                        - Answers must be concise, factual, no filler.
                                        - Analytical calculations (differences, growth) are allowed only using dataset values.
                                        """;


    public AssistantClient(string apiKey)
    {
        var googleAI = new GoogleAI(apiKey);

        var systemInstruction = new Content
        {
            Parts = new List<IPart>
            {
                new Part { Text = SystemPrompt }
            }
        };

        _model = googleAI.GenerativeModel(
            Model.Gemini3Flash,
            systemInstruction: systemInstruction);

        _chat = _model.StartChat();

        var httpClient = new HttpClient();
        var treasuryService = new TreasuryDebtService(httpClient);
        _toolExecutor = new ToolExecutor(treasuryService);

        _tools = ToolRegistry.Build();
    }


    public async Task RunAsync()
    {
        while (true)
        {
            Console.Write("\nYou: ");
            var input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
                break;

            if (!ScopeGuard.IsDebtRelated(input))
            {
                Console.WriteLine("\nAI: I don’t have expertise in that area.");
                continue;
            }

            var response = await SendMessageAsync(input);

            Console.WriteLine($"\nAI: {response.Text}");
        }
    }



    private async Task<GenerateContentResponse> SendMessageAsync(string input)
    {
        var request = new GenerateContentRequest(input)
        {
            Tools = _tools
        };

        var response = await _chat.SendMessage(request);

        while (HasToolCall(response))
        {
            response = await HandleToolCallAsync(response);
        }

        return response;
    }

    private static bool HasToolCall(GenerateContentResponse response)
    {
        return response.Candidates?[0]
            .Content?.Parts?
            .Any(p => p.FunctionCall != null) == true;
    }

    private async Task<GenerateContentResponse> HandleToolCallAsync(
        GenerateContentResponse response)
    {
        var part = response.Candidates![0]
            .Content!.Parts!
            .First(p => p.FunctionCall != null);

        var call = part.FunctionCall!;
        var toolResult = await _toolExecutor.ExecuteAsync(call);

        var responsePart = new Part
        {
            FunctionResponse = new FunctionResponse
            {
                Name = call.Name,
                Response = new { result = toolResult }
            }
        };

        var nextRequest = new GenerateContentRequest
        {
            Contents = new List<Content>
            {
                new Content
                {
                    Parts = new List<IPart> { responsePart }
                }
            },
            Tools = _tools
        };

        return await _chat.SendMessage(nextRequest);
    }
}
