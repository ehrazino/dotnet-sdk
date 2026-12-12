// این فایل را generate-sdks.ts ساخته است؛ دستی ویرایش نکنید.

#nullable enable
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Ehrazino.Services;

/// <summary>
/// تطابق شماره حساب و نام: POST /api/v1/account-name-match/
/// </summary>
public static class AccountNameMatch
{
    /// <param name="bank">بانک. شناسهٔ لاتین بانک از جدول «کد بانک‌ها»، مثل mellat. کد سه‌رقمی بانک در شبا (مثل 012) هم پذیرفته می‌شود.</param>
    /// <param name="bankAccount">شمارهٔ حساب. شماره حساب دقیقاً با همان قالبی که بانک داده؛ اگر خط تیره، اسلش یا نقطه دارد، همان‌طور بفرستید.</param>
    /// <param name="name">نام. نام و نام خانوادگی به فارسی، دست‌کم سه حرف.</param>
    public static Task<EhrazinoResult> CallAsync(
        string bank,
        string bankAccount,
        string name,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        var json = new Dictionary<string, object?>
        {
            ["bank"] = bank,
            ["bankAccount"] = bankAccount,
            ["name"] = name,
        };
        var files = new Dictionary<string, string?>
        {

        };
        return Core.RequestAsync("POST", "/api/v1/account-name-match/", json, files, options, cancellationToken);
    }
}
