// این فایل را generate-sdks.ts ساخته است؛ دستی ویرایش نکنید.

#nullable enable
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Ehrazino.Services;

/// <summary>
/// رهگیری مرسوله پستی: POST /api/v1/postal-tracking/
/// </summary>
public static class PostalTracking
{
    /// <param name="trackingCode">کد رهگیری مرسوله. ده تا سی رقم، همان که روی رسید پست آمده.</param>
    public static Task<EhrazinoResult> CallAsync(
        string trackingCode,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        var json = new Dictionary<string, object?>
        {
            ["trackingCode"] = trackingCode,
        };
        var files = new Dictionary<string, string?>
        {

        };
        return Core.RequestAsync("POST", "/api/v1/postal-tracking/", json, files, options, cancellationToken);
    }
}
