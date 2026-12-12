// این فایل را generate-sdks.ts ساخته است؛ دستی ویرایش نکنید.

#nullable enable
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Ehrazino.Services;

/// <summary>
/// استعلام نمره منفی گواهینامه: POST /api/v1/driving-license-score/
/// </summary>
public static class DrivingLicenseScore
{
    /// <param name="nationalCode">کد ملی. ده رقم، با رقم کنترل معتبر.</param>
    /// <param name="mobile">شمارهٔ موبایل. یازده رقم که با 09 شروع می‌شود.</param>
    /// <param name="licenseNumber">شمارهٔ گواهینامه. شمارهٔ روی کارت گواهینامه، پنج تا پانزده رقم.</param>
    public static Task<EhrazinoResult> CallAsync(
        string nationalCode,
        string mobile,
        string licenseNumber,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        var json = new Dictionary<string, object?>
        {
            ["nationalCode"] = nationalCode,
            ["mobile"] = mobile,
            ["licenseNumber"] = licenseNumber,
        };
        var files = new Dictionary<string, string?>
        {

        };
        return Core.RequestAsync("POST", "/api/v1/driving-license-score/", json, files, options, cancellationToken);
    }
}
