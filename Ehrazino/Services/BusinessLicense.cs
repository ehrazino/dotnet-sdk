// این فایل را generate-sdks.ts ساخته است؛ دستی ویرایش نکنید.

#nullable enable
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Ehrazino.Services;

/// <summary>
/// استعلام اعتبار مجوز کسب‌وکار: POST /api/v1/business-license/
/// </summary>
public static class BusinessLicense
{
    /// <param name="trackingCode">کد رهگیری مجوز. چهار تا سی رقم، همان که روی مجوز آمده.</param>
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
        return Core.RequestAsync("POST", "/api/v1/business-license/", json, files, options, cancellationToken);
    }
}
