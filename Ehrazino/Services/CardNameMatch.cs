// این فایل را generate-sdks.ts ساخته است؛ دستی ویرایش نکنید.

#nullable enable
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Ehrazino.Services;

/// <summary>
/// تطابق کارت و نام: POST /api/v1/card-name-match/
/// </summary>
public static class CardNameMatch
{
    /// <param name="cardNumber">شمارهٔ کارت. شانزده رقم، بی فاصله یا با فاصله.</param>
    /// <param name="name">نام. نام و نام خانوادگی به فارسی، دست‌کم سه حرف.</param>
    public static Task<EhrazinoResult> CallAsync(
        string cardNumber,
        string name,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        var json = new Dictionary<string, object?>
        {
            ["cardNumber"] = cardNumber,
            ["name"] = name,
        };
        var files = new Dictionary<string, string?>
        {

        };
        return Core.RequestAsync("POST", "/api/v1/card-name-match/", json, files, options, cancellationToken);
    }
}
