// این فایل را generate-sdks.ts ساخته است؛ دستی ویرایش نکنید.

#nullable enable
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Ehrazino.Services;

/// <summary>
/// استعلام نظام پزشکی: POST /api/v1/medical-license/
/// </summary>
public static class MedicalLicense
{
    /// <param name="medicalCode">شمارهٔ نظام پزشکی. شمارهٔ نظام پزشکی، سه تا ده رقم.</param>
    public static Task<EhrazinoResult> CallAsync(
        string medicalCode,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        var json = new Dictionary<string, object?>
        {
            ["medicalCode"] = medicalCode,
        };
        var files = new Dictionary<string, string?>
        {

        };
        return Core.RequestAsync("POST", "/api/v1/medical-license/", json, files, options, cancellationToken);
    }
}
