// این فایل را generate-sdks.ts ساخته است؛ دستی ویرایش نکنید.

#nullable enable
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Ehrazino.Services;

/// <summary>
/// تطابق کد ملی و شماره حساب: POST /api/v1/account-national-id-match/
/// </summary>
public static class AccountNationalIdMatch
{
    /// <param name="nationalCode">کد ملی. ده رقم، با رقم کنترل معتبر.</param>
    /// <param name="birthDate">تاریخ تولد. تاریخ شمسی (نه میلادی): سال چهاررقمی، ماه و روز دورقمی. 1370/01/05، 1370-01-05 و 13700105 هر سه پذیرفته می‌شوند.</param>
    /// <param name="bank">بانک. شناسهٔ لاتین بانک از جدول «کد بانک‌ها»، مثل mellat. کد سه‌رقمی بانک در شبا (مثل 012) هم پذیرفته می‌شود.</param>
    /// <param name="bankAccount">شمارهٔ حساب. شماره حساب دقیقاً با همان قالبی که بانک داده؛ اگر خط تیره، اسلش یا نقطه دارد، همان‌طور بفرستید.</param>
    public static Task<EhrazinoResult> CallAsync(
        string nationalCode,
        string birthDate,
        string bank,
        string bankAccount,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        var json = new Dictionary<string, object?>
        {
            ["nationalCode"] = nationalCode,
            ["birthDate"] = birthDate,
            ["bank"] = bank,
            ["bankAccount"] = bankAccount,
        };
        var files = new Dictionary<string, string?>
        {

        };
        return Core.RequestAsync("POST", "/api/v1/account-national-id-match/", json, files, options, cancellationToken);
    }
}
