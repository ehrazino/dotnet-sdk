// این فایل را generate-sdks.ts ساخته است؛ دستی ویرایش نکنید.

#nullable enable
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Ehrazino.Services;

/// <summary>
/// تبدیل فارسی به فینگلیش: POST /api/v1/persian-to-finglish/
/// </summary>
public static class PersianToFinglish
{
    /// <param name="persianText">متن فارسی. دو تا دویست نویسه.</param>
    public static Task<EhrazinoResult> CallAsync(
        string persianText,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        var json = new Dictionary<string, object?>
        {
            ["persianText"] = persianText,
        };
        var files = new Dictionary<string, string?>
        {

        };
        return Core.RequestAsync("POST", "/api/v1/persian-to-finglish/", json, files, options, cancellationToken);
    }
}
