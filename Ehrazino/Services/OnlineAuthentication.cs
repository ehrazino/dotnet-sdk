// این فایل را generate-sdks.ts ساخته است؛ دستی ویرایش نکنید.

#nullable enable
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Ehrazino.Services;

/// <summary>
/// احراز هویت یکپارچه: POST /api/v1/online-authentication/
/// </summary>
public static class OnlineAuthentication
{
    /// <param name="nationalCode">کد ملی. ده رقم، با رقم کنترل معتبر.</param>
    /// <param name="mobile">شمارهٔ موبایل. یازده رقم که با 09 شروع می‌شود.</param>
    /// <param name="birthDate">تاریخ تولد. تاریخ شمسی (نه میلادی): سال چهاررقمی، ماه و روز دورقمی. 1370/01/05، 1370-01-05 و 13700105 هر سه پذیرفته می‌شوند.</param>
    /// <param name="otp">کد تأیید. اختیاری. نفرستید یا خالی بفرستید: مرحلهٔ اول، کد به موبایل شخص فرستاده می‌شود. کدی که شخص دریافت کرده را بفرستید: مرحلهٔ دوم، کد سنجیده می‌شود. چهار تا هشت رقم. هر مرحله جدا هزینه دارد.</param>
    public static Task<EhrazinoResult> CallAsync(
        string nationalCode,
        string mobile,
        string birthDate,
        string? otp = null,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        var json = new Dictionary<string, object?>
        {
            ["nationalCode"] = nationalCode,
            ["mobile"] = mobile,
            ["birthDate"] = birthDate,
            ["otp"] = otp,
        };
        var files = new Dictionary<string, string?>
        {

        };
        return Core.RequestAsync("POST", "/api/v1/online-authentication/", json, files, options, cancellationToken);
    }
}
