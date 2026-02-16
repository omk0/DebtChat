using Mscc.GenerativeAI.Types;

namespace DebtChat.AI;

public static class ToolRegistry
{
    public static Mscc.GenerativeAI.Types.Tools Build()
    {
        var tools = new Mscc.GenerativeAI.Types.Tools();

        tools.Add(new Tool
        {
            FunctionDeclarations = new List<FunctionDeclaration>
            {
                new FunctionDeclaration
                {
                    Name = "get_current_date",
                    Description = "Returns today's date in yyyy-MM-dd format."
                },
                new FunctionDeclaration
                {
                    Name = "get_us_debt",
                    Description = "Fetch U.S. debt data from Treasury Debt to the Penny dataset.",
                    Parameters = new Schema
                    {
                        Type = ParameterType.Object,
                        Properties = new Dictionary<string, Schema>
                        {
                            ["filter"] = new Schema
                            {
                                Type = ParameterType.String,
                                Description = "Treasury API filter expression"
                            },
                            ["fields"] = new Schema
                            {
                                Type = ParameterType.String,
                                Description = "Comma separated list of fields"
                            },
                            ["page_number"] = new Schema
                            {
                                Type = ParameterType.Integer
                            },
                            ["page_size"] = new Schema
                            {
                                Type = ParameterType.Integer
                            },
                            ["sort"] = new Schema
                            {
                                Type = ParameterType.String
                            }
                        }
                    }
                }
            }
        });

        return tools;
    }
}
