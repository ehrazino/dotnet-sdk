// این فایل را generate-sdks.ts ساخته است؛ دستی ویرایش نکنید.

#nullable enable
using System.Text.Json;

namespace Ehrazino;

/// <summary>
/// خروجی همهٔ فراخوان‌ها. Code: "ok"، یا کد خطای API (مثل "not_found")، یا
/// "network_error" و "invalid_response". Data: پاسخ سرویس؛ برای ناموفق، شیء
/// error کامل (با fields). HttpStatus صفر یعنی پاسخی نیامد.
/// </summary>
public sealed class EhrazinoResult
{
    public bool Success { get; init; }
    public string Code { get; init; } = "";
    public string Message { get; init; } = "";
    public JsonElement? Data { get; init; }
    public long? AmountRial { get; init; }
    public long? BalanceRial { get; init; }
    public string? RequestId { get; init; }
    public int HttpStatus { get; init; }

    internal static EhrazinoResult Failure(string code, string message, int status) =>
        new() { Success = false, Code = code, Message = message, HttpStatus = status };

    internal static EhrazinoResult FromBody(string body, int status)
    {
        JsonElement root;
        try
        {
            root = JsonDocument.Parse(body).RootElement.Clone();
        }
        catch (JsonException)
        {
            return Failure("invalid_response", "پاسخ JSON معتبر نبود (HTTP " + status + ").", status);
        }
        if (root.ValueKind != JsonValueKind.Object || !root.TryGetProperty("ok", out var ok))
        {
            return Failure("invalid_response", "پاسخ JSON معتبر نبود (HTTP " + status + ").", status);
        }
        long? amount = null, balance = null;
        if (root.TryGetProperty("billing", out var billing) && billing.ValueKind == JsonValueKind.Object)
        {
            if (billing.TryGetProperty("amountRial", out var a) && a.TryGetInt64(out var av)) amount = av;
            if (billing.TryGetProperty("balanceRial", out var b) && b.TryGetInt64(out var bv)) balance = bv;
        }
        string? requestId = root.TryGetProperty("requestId", out var r) && r.ValueKind == JsonValueKind.String ? r.GetString() : null;
        if (ok.ValueKind == JsonValueKind.True)
        {
            // موجودی (/api/v1/balance/) بی data است؛ همان بدنه برمی‌گردد.
            var data = root.TryGetProperty("data", out var d) ? d : root;
            return new() { Success = true, Code = "ok", Data = data, AmountRial = amount, BalanceRial = balance, RequestId = requestId, HttpStatus = status };
        }
        var code = "unknown_error";
        var message = "";
        JsonElement? error = null;
        if (root.TryGetProperty("error", out var e) && e.ValueKind == JsonValueKind.Object)
        {
            error = e;
            if (e.TryGetProperty("code", out var c) && c.ValueKind == JsonValueKind.String) code = c.GetString()!;
            if (e.TryGetProperty("message", out var m) && m.ValueKind == JsonValueKind.String) message = m.GetString()!;
        }
        return new() { Success = false, Code = code, Message = message, Data = error, AmountRial = amount, BalanceRial = balance, RequestId = requestId, HttpStatus = status };
    }
}
