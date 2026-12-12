// این فایل را generate-sdks.ts ساخته است؛ دستی ویرایش نکنید.

#nullable enable
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Ehrazino.Services;

/// <summary>
/// استعلام آگهی تغییرات شرکت: POST /api/v1/company-newspapers/
/// </summary>
public static class CompanyNewspapers
{
    /// <param name="companyNationalId">شناسهٔ ملی شخص حقوقی. یازده رقم.</param>
    public static Task<EhrazinoResult> CallAsync(
        string companyNationalId,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        var json = new Dictionary<string, object?>
        {
            ["companyNationalId"] = companyNationalId,
        };
        var files = new Dictionary<string, string?>
        {

        };
        return Core.RequestAsync("POST", "/api/v1/company-newspapers/", json, files, options, cancellationToken);
    }
}
