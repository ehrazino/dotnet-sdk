// این فایل را generate-sdks.ts ساخته است؛ دستی ویرایش نکنید.

#nullable enable
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Ehrazino.Services;

/// <summary>
/// استعلام پرونده مالیاتی: POST /api/v1/tax-records/
/// </summary>
public static class TaxRecords
{
    /// <param name="nationalCode">کد ملی یا شناسهٔ ملی. شخص حقیقی: کد ملی ده‌رقمی. شخص حقوقی: شناسهٔ ملی یازده‌رقمی شرکت.</param>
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
        return Core.RequestAsync("POST", "/api/v1/tax-records/", json, files, options, cancellationToken);
    }
}
