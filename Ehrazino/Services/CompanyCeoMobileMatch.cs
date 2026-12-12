// این فایل را generate-sdks.ts ساخته است؛ دستی ویرایش نکنید.

#nullable enable
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Ehrazino.Services;

/// <summary>
/// تطبیق شناسه ملی شرکت با موبایل مدیرعامل: POST /api/v1/company-ceo-mobile-match/
/// </summary>
public static class CompanyCeoMobileMatch
{
    /// <param name="companyNationalId">شناسهٔ ملی شخص حقوقی. یازده رقم.</param>
    /// <param name="mobile">شمارهٔ موبایل. یازده رقم که با 09 شروع می‌شود.</param>
    public static Task<EhrazinoResult> CallAsync(
        string companyNationalId,
        string mobile,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        var json = new Dictionary<string, object?>
        {
            ["companyNationalId"] = companyNationalId,
            ["mobile"] = mobile,
        };
        var files = new Dictionary<string, string?>
        {

        };
        return Core.RequestAsync("POST", "/api/v1/company-ceo-mobile-match/", json, files, options, cancellationToken);
    }
}
