// این فایل را generate-sdks.ts ساخته است؛ دستی ویرایش نکنید.

#nullable enable
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Ehrazino.Services;

/// <summary>
/// استعلام چک برگشتی: POST /api/v1/bounced-check/
/// </summary>
public static class BouncedCheck
{
    /// <param name="nationalCode">کد ملی. ده رقم، با رقم کنترل معتبر.</param>
    /// <param name="nationalityType">نوع تابعیت. 1 یا 2؛ اگر نفرستید، 1.</param>
    public static Task<EhrazinoResult> CallAsync(
        string nationalCode,
        int? nationalityType = null,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        var json = new Dictionary<string, object?>
        {
            ["nationalCode"] = nationalCode,
            ["nationalityType"] = nationalityType,
        };
        var files = new Dictionary<string, string?>
        {

        };
        return Core.RequestAsync("POST", "/api/v1/bounced-check/", json, files, options, cancellationToken);
    }
}
