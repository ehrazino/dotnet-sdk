// این فایل را generate-sdks.ts ساخته است؛ دستی ویرایش نکنید.

#nullable enable
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Ehrazino.Services;

/// <summary>
/// استعلام تاریخچه پلاک: POST /api/v1/plate-history/
/// </summary>
public static class PlateHistory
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
        return Core.RequestAsync("POST", "/api/v1/plate-history/", json, files, options, cancellationToken);
    }
}
