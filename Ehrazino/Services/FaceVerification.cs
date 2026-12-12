// این فایل را generate-sdks.ts ساخته است؛ دستی ویرایش نکنید.

#nullable enable
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Ehrazino.Services;

/// <summary>
/// احراز هویت تصویری: POST /api/v1/face-verification/ (multipart)
/// </summary>
public static class FaceVerification
{
    /// <param name="nationalCode">کد ملی. ده رقم، با رقم کنترل معتبر.</param>
    /// <param name="birthDate">تاریخ تولد. تاریخ شمسی (نه میلادی): سال چهاررقمی، ماه و روز دورقمی. 1370/01/05، 1370-01-05 و 13700105 هر سه پذیرفته می‌شوند.</param>
    /// <param name="nationalCardSerial">سریال کارت ملی. ده نویسهٔ پشت کارت ملی هوشمند، مثل 1A12345678. برای احراز تصویری و ویدئویی الزامی است؛ سامانهٔ مرجع بی آن تصویر ثبت احوال را نمی‌دهد.</param>
    /// <param name="face">تصویر چهره. فایل JPEG، PNG یا WebP، حداکثر ۳۰۲۴ کیلوبایت. (مسیر فایل روی دیسک)</param>
    public static Task<EhrazinoResult> CallAsync(
        string nationalCode,
        string birthDate,
        string nationalCardSerial,
        string face,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        var json = new Dictionary<string, object?>
        {
            ["nationalCode"] = nationalCode,
            ["birthDate"] = birthDate,
            ["nationalCardSerial"] = nationalCardSerial,
        };
        var files = new Dictionary<string, string?>
        {
            ["face"] = face,
        };
        return Core.RequestAsync("POST", "/api/v1/face-verification/", json, files, options, cancellationToken);
    }
}
