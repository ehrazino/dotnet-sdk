// این فایل را generate-sdks.ts ساخته است؛ دستی ویرایش نکنید.

#nullable enable
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Ehrazino.Services;

/// <summary>
/// استعلام اطلاعات هویتی: POST /api/v1/national-id-inquiry/
/// </summary>
public static class NationalIdInquiry
{
    /// <param name="nationalCode">کد ملی. ده رقم، با رقم کنترل معتبر.</param>
    /// <param name="birthDate">تاریخ تولد. تاریخ شمسی (نه میلادی): سال چهاررقمی، ماه و روز دورقمی. 1370/01/05، 1370-01-05 و 13700105 هر سه پذیرفته می‌شوند.</param>
    public static Task<EhrazinoResult> CallAsync(
        string nationalCode,
        string birthDate,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        var json = new Dictionary<string, object?>
        {
            ["nationalCode"] = nationalCode,
            ["birthDate"] = birthDate,
        };
        var files = new Dictionary<string, string?>
        {

        };
        return Core.RequestAsync("POST", "/api/v1/national-id-inquiry/", json, files, options, cancellationToken);
    }
}
