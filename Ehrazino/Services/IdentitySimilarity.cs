// این فایل را generate-sdks.ts ساخته است؛ دستی ویرایش نکنید.

#nullable enable
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Ehrazino.Services;

/// <summary>
/// تطابق درصدی اطلاعات هویتی: POST /api/v1/identity-similarity/
/// </summary>
public static class IdentitySimilarity
{
    /// <param name="nationalCode">کد ملی. ده رقم، با رقم کنترل معتبر.</param>
    /// <param name="birthDate">تاریخ تولد. تاریخ شمسی (نه میلادی): سال چهاررقمی، ماه و روز دورقمی. 1370/01/05، 1370-01-05 و 13700105 هر سه پذیرفته می‌شوند.</param>
    /// <param name="name">نام. نام و نام خانوادگی به فارسی، دست‌کم سه حرف.</param>
    /// <param name="fatherName">نام پدر. اختیاری؛ نام پدر به فارسی.</param>
    public static Task<EhrazinoResult> CallAsync(
        string nationalCode,
        string birthDate,
        string name,
        string fatherName,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        var json = new Dictionary<string, object?>
        {
            ["nationalCode"] = nationalCode,
            ["birthDate"] = birthDate,
            ["name"] = name,
            ["fatherName"] = fatherName,
        };
        var files = new Dictionary<string, string?>
        {

        };
        return Core.RequestAsync("POST", "/api/v1/identity-similarity/", json, files, options, cancellationToken);
    }
}
