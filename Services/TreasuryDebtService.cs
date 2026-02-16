using System.Text.Json;

namespace DebtChat.Services;

public class TreasuryDebtService
{
    private const string BaseUrl =
        "https://api.fiscaldata.treasury.gov/services/api/fiscal_service/v2/accounting/od/debt_to_penny";

    private readonly HttpClient _http;

    public TreasuryDebtService(HttpClient http)
    {
        _http = http;
    }

    public async Task<string> FetchAsync(
        string? filter,
        string? fields,
        int? pageNumber,
        int? pageSize,
        string? sort)
    {
        var query = new List<string>();

        if (!string.IsNullOrWhiteSpace(filter))
            query.Add($"filter={Uri.EscapeDataString(filter)}");

        if (!string.IsNullOrWhiteSpace(fields))
            query.Add($"fields={fields}");

        if (pageNumber.HasValue)
            query.Add($"page[number]={pageNumber}");

        if (pageSize.HasValue)
            query.Add($"page[size]={pageSize}");

        if (!string.IsNullOrWhiteSpace(sort))
            query.Add($"sort={sort}");

        var url = BaseUrl + "?" + string.Join("&", query);

        var response = await _http.GetAsync(url);

        if (!response.IsSuccessStatusCode)
            return "DATA_UNAVAILABLE";

        return await response.Content.ReadAsStringAsync();
    }
}