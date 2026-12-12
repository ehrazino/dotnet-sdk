// این فایل را generate-sdks.ts ساخته است؛ دستی ویرایش نکنید.

#nullable enable
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Ehrazino.Services;

/// <summary>
/// استعلام قبض رایتل: POST /api/v1/bill-rightel/
/// </summary>
public static class BillRightel
{
    /// <param name="mobile">شمارهٔ موبایل. یازده رقم که با 09 شروع می‌شود.</param>
    public static Task<EhrazinoResult> CallAsync(
        string mobile,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        var json = new Dictionary<string, object?>
        {
            ["mobile"] = mobile,
        };
        var files = new Dictionary<string, string?>
        {

        };
        return Core.RequestAsync("POST", "/api/v1/bill-rightel/", json, files, options, cancellationToken);
    }
}
