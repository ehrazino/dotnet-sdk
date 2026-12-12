// این فایل را generate-sdks.ts ساخته است؛ دستی ویرایش نکنید.

#nullable enable
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Ehrazino.Services;

/// <summary>
/// تبدیل حساب به شبا: POST /api/v1/account-to-iban/
/// </summary>
public static class AccountToIban
{
    /// <param name="bankAccount">شمارهٔ حساب. شماره حساب دقیقاً با همان قالبی که بانک داده؛ اگر خط تیره، اسلش یا نقطه دارد، همان‌طور بفرستید.</param>
    /// <param name="bank">بانک. شناسهٔ لاتین بانک از جدول «کد بانک‌ها»، مثل mellat. کد سه‌رقمی بانک در شبا (مثل 012) هم پذیرفته می‌شود.</param>
    public static Task<EhrazinoResult> CallAsync(
        string bankAccount,
        string bank,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        var json = new Dictionary<string, object?>
        {
            ["bankAccount"] = bankAccount,
            ["bank"] = bank,
        };
        var files = new Dictionary<string, string?>
        {

        };
        return Core.RequestAsync("POST", "/api/v1/account-to-iban/", json, files, options, cancellationToken);
    }
}
