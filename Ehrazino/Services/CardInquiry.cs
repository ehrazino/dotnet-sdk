// این فایل را generate-sdks.ts ساخته است؛ دستی ویرایش نکنید.

#nullable enable
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Ehrazino.Services;

/// <summary>
/// استعلام نام صاحب کارت: POST /api/v1/card-inquiry/
/// </summary>
public static class CardInquiry
{
    /// <param name="cardNumber">شمارهٔ کارت. شانزده رقم، بی فاصله یا با فاصله.</param>
    public static Task<EhrazinoResult> CallAsync(
        string cardNumber,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        var json = new Dictionary<string, object?>
        {
            ["cardNumber"] = cardNumber,
        };
        var files = new Dictionary<string, string?>
        {

        };
        return Core.RequestAsync("POST", "/api/v1/card-inquiry/", json, files, options, cancellationToken);
    }
}
