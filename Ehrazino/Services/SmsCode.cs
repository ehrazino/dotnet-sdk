// این فایل را generate-sdks.ts ساخته است؛ دستی ویرایش نکنید.

#nullable enable
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Ehrazino.Services;

/// <summary>
/// ارسال کد تأیید پیامکی: POST /api/v1/sms-code/
/// </summary>
public static class SmsCode
{
    /// <param name="mobile">شمارهٔ موبایل. یازده رقم که با 09 شروع می‌شود.</param>
    /// <param name="code">کد تأیید. فقط رقم، چهار تا هشت رقم؛ همان کدی که کاربرتان باید وارد کند.</param>
    /// <param name="brand">نام برند در پیامک (اختیاری). فقط برای حساب‌های واسطی که این امکان برایشان باز شده؛ دو تا سی نویسه، فقط حرف، فاصله، نیم‌فاصله و خط تیره. بقیهٔ حساب‌ها این فیلد را نفرستند؛ نام برندشان از پنل، بخش «پیامک»، ثبت می‌شود.</param>
    public static Task<EhrazinoResult> CallAsync(
        string mobile,
        string code,
        string? brand = null,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        var json = new Dictionary<string, object?>
        {
            ["mobile"] = mobile,
            ["code"] = code,
            ["brand"] = brand,
        };
        var files = new Dictionary<string, string?>
        {

        };
        return Core.RequestAsync("POST", "/api/v1/sms-code/", json, files, options, cancellationToken);
    }
}
