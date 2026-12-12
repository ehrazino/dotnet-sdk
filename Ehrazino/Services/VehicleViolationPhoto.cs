// این فایل را generate-sdks.ts ساخته است؛ دستی ویرایش نکنید.

#nullable enable
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Ehrazino.Services;

/// <summary>
/// استعلام عکس تخلف خودرو: POST /api/v1/vehicle-violation-photo/
/// </summary>
public static class VehicleViolationPhoto
{
    /// <param name="plate"></param>
    /// <param name="nationalCode">کد ملی. ده رقم، با رقم کنترل معتبر.</param>
    /// <param name="mobile">شمارهٔ موبایل. یازده رقم که با 09 شروع می‌شود.</param>
    /// <param name="serialNo">شناسهٔ تخلف. همان serial_no یک تخلف در خروجی «خلافی با جزئیات»، با رقم. فقط برای تخلفی که has_image آن true است عکس دارد.</param>
    public static Task<EhrazinoResult> CallAsync(
        IDictionary<string, string> plate,
        string nationalCode,
        string mobile,
        string serialNo,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        var json = new Dictionary<string, object?>
        {
            ["plate"] = plate,
            ["nationalCode"] = nationalCode,
            ["mobile"] = mobile,
            ["serialNo"] = serialNo,
        };
        var files = new Dictionary<string, string?>
        {

        };
        return Core.RequestAsync("POST", "/api/v1/vehicle-violation-photo/", json, files, options, cancellationToken);
    }
}
