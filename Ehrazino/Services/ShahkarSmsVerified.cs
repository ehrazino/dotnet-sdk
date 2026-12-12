// این فایل را generate-sdks.ts ساخته است؛ دستی ویرایش نکنید.

#nullable enable
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Ehrazino.Services;

/// <summary>
/// شاهکار با تأیید پیامکی: POST /api/v1/shahkar-sms-verified/
/// دومرحله‌ای: بار اول بی otp و verificationId؛ بار دوم همان ورودی به‌علاوهٔ این دو.
/// </summary>
public static class ShahkarSmsVerified
{
    /// <param name="nationalCode">کد ملی. ده رقم، با رقم کنترل معتبر.</param>
    /// <param name="mobile">شماره موبایل. یازده رقم که با 09 شروع می‌شود. کد تأیید به همین شماره پیامک می‌شود.</param>
    /// <param name="otp">فقط مرحلهٔ دوم: کدی که شخص با پیامک گرفته.</param>
    /// <param name="verificationId">فقط مرحلهٔ دوم: همان verification_id پاسخ مرحلهٔ اول. به ورودی همان مرحله بسته است.</param>
    public static Task<EhrazinoResult> CallAsync(
        string nationalCode,
        string mobile,
        string? otp = null,
        string? verificationId = null,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        var json = new Dictionary<string, object?>
        {
            ["nationalCode"] = nationalCode,
            ["mobile"] = mobile,
            ["otp"] = otp,
            ["verification_id"] = verificationId,
        };
        var files = new Dictionary<string, string?>
        {

        };
        return Core.RequestAsync("POST", "/api/v1/shahkar-sms-verified/", json, files, options, cancellationToken);
    }
}
