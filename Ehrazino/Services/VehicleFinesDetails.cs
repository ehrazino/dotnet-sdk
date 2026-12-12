// این فایل را generate-sdks.ts ساخته است؛ دستی ویرایش نکنید.

#nullable enable
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Ehrazino.Services;

/// <summary>
/// خلافی خودرو با جزئیات: POST /api/v1/vehicle-fines-details/
/// </summary>
public static class VehicleFinesDetails
{
    /// <param name="plate"></param>
    /// <param name="nationalCode">کد ملی. ده رقم، با رقم کنترل معتبر.</param>
    /// <param name="mobile">شمارهٔ موبایل. یازده رقم که با 09 شروع می‌شود.</param>
    public static Task<EhrazinoResult> CallAsync(
        IDictionary<string, string> plate,
        string nationalCode,
        string mobile,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        var json = new Dictionary<string, object?>
        {
            ["plate"] = plate,
            ["nationalCode"] = nationalCode,
            ["mobile"] = mobile,
        };
        var files = new Dictionary<string, string?>
        {

        };
        return Core.RequestAsync("POST", "/api/v1/vehicle-fines-details/", json, files, options, cancellationToken);
    }
}
