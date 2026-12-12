// این فایل را generate-sdks.ts ساخته است؛ دستی ویرایش نکنید.

#nullable enable
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Ehrazino.Services;

/// <summary>
/// استعلام دوبارهٔ سوابق خودرو: POST /api/v1/vehicle-history-repeat/
/// دومرحله‌ای: بار اول بی otp و verificationId؛ بار دوم همان ورودی به‌علاوهٔ این دو.
/// </summary>
public static class VehicleHistoryRepeat
{
    /// <param name="historyTrackingCode">کد رهگیری سوابق خودرو. همان history_tracking_code خروجی «سوابق خودرو». کد تأیید تازه به موبایل مالک پیامک می‌شود.</param>
    /// <param name="otp">فقط مرحلهٔ دوم: کدی که شخص با پیامک گرفته.</param>
    /// <param name="verificationId">فقط مرحلهٔ دوم: همان verification_id پاسخ مرحلهٔ اول. به ورودی همان مرحله بسته است.</param>
    public static Task<EhrazinoResult> CallAsync(
        string historyTrackingCode,
        string? otp = null,
        string? verificationId = null,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        var json = new Dictionary<string, object?>
        {
            ["historyTrackingCode"] = historyTrackingCode,
            ["otp"] = otp,
            ["verification_id"] = verificationId,
        };
        var files = new Dictionary<string, string?>
        {

        };
        return Core.RequestAsync("POST", "/api/v1/vehicle-history-repeat/", json, files, options, cancellationToken);
    }
}
