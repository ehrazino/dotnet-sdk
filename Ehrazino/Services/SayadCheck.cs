// این فایل را generate-sdks.ts ساخته است؛ دستی ویرایش نکنید.

#nullable enable
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Ehrazino.Services;

/// <summary>
/// استعلام چک صیادی: POST /api/v1/sayad-check/
/// </summary>
public static class SayadCheck
{
    /// <param name="sayadId">شناسهٔ صیاد. شانزده رقم.</param>
    public static Task<EhrazinoResult> CallAsync(
        string sayadId,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        var json = new Dictionary<string, object?>
        {
            ["sayadId"] = sayadId,
        };
        var files = new Dictionary<string, string?>
        {

        };
        return Core.RequestAsync("POST", "/api/v1/sayad-check/", json, files, options, cancellationToken);
    }
}
