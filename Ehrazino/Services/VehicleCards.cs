// این فایل را generate-sdks.ts ساخته است؛ دستی ویرایش نکنید.

#nullable enable
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Ehrazino.Services;

/// <summary>
/// استعلام کارت و سند خودرو: POST /api/v1/vehicle-cards/
/// </summary>
public static class VehicleCards
{
    /// <param name="plate"></param>
    /// <param name="nationalCode">کد ملی. ده رقم، با رقم کنترل معتبر.</param>
    public static Task<EhrazinoResult> CallAsync(
        IDictionary<string, string> plate,
        string nationalCode,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        var json = new Dictionary<string, object?>
        {
            ["plate"] = plate,
            ["nationalCode"] = nationalCode,
        };
        var files = new Dictionary<string, string?>
        {

        };
        return Core.RequestAsync("POST", "/api/v1/vehicle-cards/", json, files, options, cancellationToken);
    }
}
