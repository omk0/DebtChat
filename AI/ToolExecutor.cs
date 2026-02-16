using System.Text.Json;
using Mscc.GenerativeAI.Types;
using DebtChat.Services;

namespace DebtChat.AI;

public class ToolExecutor
{
    private readonly TreasuryDebtService _service;

    public ToolExecutor(TreasuryDebtService service)
    {
        _service = service;
    }

    public async Task<object> ExecuteAsync(FunctionCall call)
    {
        return call.Name switch
        {
            "get_current_date" => DateTime.UtcNow.ToString("yyyy-MM-dd"),
            "get_us_debt" => await ExecuteDebt(call),
            _ => "INVALID_TOOL"
        };
    }

    private async Task<object> ExecuteDebt(FunctionCall call)
    {
        if (call.Args is not JsonElement json)
            return "INVALID_ARGS";

        string? filter = json.TryGetProperty("filter", out var f) ? f.GetString() : null;
        string? fields = json.TryGetProperty("fields", out var fi) ? fi.GetString() : null;
        int? pageNumber = json.TryGetProperty("page_number", out var pn) ? pn.GetInt32() : null;
        int? pageSize = json.TryGetProperty("page_size", out var ps) ? ps.GetInt32() : null;
        string? sort = json.TryGetProperty("sort", out var s) ? s.GetString() : null;

        return await _service.FetchAsync(filter, fields, pageNumber, pageSize, sort);
    }
}