// این فایل را generate-sdks.ts ساخته است؛ دستی ویرایش نکنید.

#nullable enable
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Ehrazino.Services;

/// <summary>
/// استعلام رنگ چک صیادی: POST /api/v1/cheque-color/
/// </summary>
public static class ChequeColor
{
    /// <param name="nationalCode">کد ملی یا شناسهٔ ملی صادرکنندهٔ چک. شخص حقیقی: کد ملی ده‌رقمی. شخص حقوقی: شناسهٔ ملی یازده‌رقمی شرکت.</param>
    public static Task<EhrazinoResult> CallAsync(
        string nationalCode,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        var json = new Dictionary<string, object?>
        {
            ["nationalCode"] = nationalCode,
        };
        var files = new Dictionary<string, string?>
        {

        };
        return Core.RequestAsync("POST", "/api/v1/cheque-color/", json, files, options, cancellationToken);
    }
}
