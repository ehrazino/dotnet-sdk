// این فایل را generate-sdks.ts ساخته است؛ دستی ویرایش نکنید.

#nullable enable
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Ehrazino.Services;

/// <summary>
/// استعلام قبض برق: POST /api/v1/bill-electricity/
/// </summary>
public static class BillElectricity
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
        return Core.RequestAsync("POST", "/api/v1/bill-electricity/", json, files, options, cancellationToken);
    }
}
