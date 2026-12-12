// این فایل را generate-sdks.ts ساخته است؛ دستی ویرایش نکنید.

#nullable enable
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Ehrazino.Services;

/// <summary>
/// تطابق کد ملی و کارت: POST /api/v1/card-national-id-match/
/// </summary>
public static class CardNationalIdMatch
{
    /// <param name="nationalCode">کد ملی. ده رقم، با رقم کنترل معتبر.</param>
    /// <param name="birthDate">تاریخ تولد. تاریخ شمسی (نه میلادی): سال چهاررقمی، ماه و روز دورقمی. 1370/01/05، 1370-01-05 و 13700105 هر سه پذیرفته می‌شوند.</param>
    /// <param name="cardNumber">شمارهٔ کارت. شانزده رقم، بی فاصله یا با فاصله.</param>
    public static Task<EhrazinoResult> CallAsync(
        string nationalCode,
        string birthDate,
        string cardNumber,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        var json = new Dictionary<string, object?>
        {
            ["nationalCode"] = nationalCode,
            ["birthDate"] = birthDate,
            ["cardNumber"] = cardNumber,
        };
        var files = new Dictionary<string, string?>
        {

        };
        return Core.RequestAsync("POST", "/api/v1/card-national-id-match/", json, files, options, cancellationToken);
    }
}
