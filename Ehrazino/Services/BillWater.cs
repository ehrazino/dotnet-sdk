// این فایل را generate-sdks.ts ساخته است؛ دستی ویرایش نکنید.

#nullable enable
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Ehrazino.Services;

/// <summary>
/// استعلام قبض آب: POST /api/v1/bill-water/
/// </summary>
public static class BillWater
{
    /// <param name="billId">شناسهٔ قبض. شش تا سیزده رقم.</param>
    public static Task<EhrazinoResult> CallAsync(
        string billId,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        var json = new Dictionary<string, object?>
        {
            ["billId"] = billId,
        };
        var files = new Dictionary<string, string?>
        {

        };
        return Core.RequestAsync("POST", "/api/v1/bill-water/", json, files, options, cancellationToken);
    }
}
