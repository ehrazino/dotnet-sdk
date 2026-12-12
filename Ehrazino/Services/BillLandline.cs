// این فایل را generate-sdks.ts ساخته است؛ دستی ویرایش نکنید.

#nullable enable
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Ehrazino.Services;

/// <summary>
/// استعلام قبض تلفن ثابت: POST /api/v1/bill-landline/
/// </summary>
public static class BillLandline
{
    /// <param name="phoneNumber">شماره تلفن ثابت. شمارهٔ تلفن ثابت با کد شهر، یازده رقم، مثل 02188776655.</param>
    public static Task<EhrazinoResult> CallAsync(
        string phoneNumber,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        var json = new Dictionary<string, object?>
        {
            ["phoneNumber"] = phoneNumber,
        };
        var files = new Dictionary<string, string?>
        {

        };
        return Core.RequestAsync("POST", "/api/v1/bill-landline/", json, files, options, cancellationToken);
    }
}
