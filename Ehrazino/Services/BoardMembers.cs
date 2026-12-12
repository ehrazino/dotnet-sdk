// این فایل را generate-sdks.ts ساخته است؛ دستی ویرایش نکنید.

#nullable enable
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Ehrazino.Services;

/// <summary>
/// اعضای هیئت‌مدیره: POST /api/v1/board-members/
/// </summary>
public static class BoardMembers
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
        return Core.RequestAsync("POST", "/api/v1/board-members/", json, files, options, cancellationToken);
    }
}
