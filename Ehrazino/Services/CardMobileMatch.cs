// این فایل را generate-sdks.ts ساخته است؛ دستی ویرایش نکنید.

#nullable enable
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Ehrazino.Services;

/// <summary>
/// تطابق کارت و موبایل: POST /api/v1/card-mobile-match/
/// </summary>
public static class CardMobileMatch
{
    /// <param name="cardNumber">شمارهٔ کارت. شانزده رقم، بی فاصله یا با فاصله.</param>
    /// <param name="mobile">شمارهٔ موبایل. یازده رقم که با 09 شروع می‌شود.</param>
    public static Task<EhrazinoResult> CallAsync(
        string cardNumber,
        string mobile,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        var json = new Dictionary<string, object?>
        {
            ["cardNumber"] = cardNumber,
            ["mobile"] = mobile,
        };
        var files = new Dictionary<string, string?>
        {

        };
        return Core.RequestAsync("POST", "/api/v1/card-mobile-match/", json, files, options, cancellationToken);
    }
}
