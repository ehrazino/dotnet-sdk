// این فایل را generate-sdks.ts ساخته است؛ دستی ویرایش نکنید.

#nullable enable
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Ehrazino.Services;

/// <summary>
/// استعلام موتورسیکلت کشف‌شده: POST /api/v1/found-motorcycle/
/// </summary>
public static class FoundMotorcycle
{
    /// <param name="vin">شمارهٔ شاسی (VIN). شمارهٔ شاسی یا تنه، پنج تا ۲۵ نویسهٔ لاتین و رقم؛ فاصله و خط تیره برداشته می‌شوند.</param>
    /// <param name="agahiCaseNumber">شمارهٔ کلاسهٔ آگاهی. شمارهٔ کلاسهٔ پرونده در آگاهی. دست‌کم یکی از این و کلاسهٔ کلانتری لازم است.</param>
    /// <param name="kalantariCaseNumber">شمارهٔ کلاسهٔ کلانتری. شمارهٔ کلاسهٔ پرونده در کلانتری. دست‌کم یکی از این و کلاسهٔ آگاهی لازم است.</param>
    public static Task<EhrazinoResult> CallAsync(
        string vin,
        string? agahiCaseNumber = null,
        string? kalantariCaseNumber = null,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        var json = new Dictionary<string, object?>
        {
            ["vin"] = vin,
            ["agahiCaseNumber"] = agahiCaseNumber,
            ["kalantariCaseNumber"] = kalantariCaseNumber,
        };
        var files = new Dictionary<string, string?>
        {

        };
        return Core.RequestAsync("POST", "/api/v1/found-motorcycle/", json, files, options, cancellationToken);
    }
}
