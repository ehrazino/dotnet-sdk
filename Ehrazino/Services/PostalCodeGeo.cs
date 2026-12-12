// این فایل را generate-sdks.ts ساخته است؛ دستی ویرایش نکنید.

#nullable enable
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Ehrazino.Services;

/// <summary>
/// مختصات جغرافیایی کد پستی: POST /api/v1/postal-code-geo/
/// </summary>
public static class PostalCodeGeo
{
    /// <param name="postalCode">کد پستی. ده رقم.</param>
    public static Task<EhrazinoResult> CallAsync(
        string postalCode,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        var json = new Dictionary<string, object?>
        {
            ["postalCode"] = postalCode,
        };
        var files = new Dictionary<string, string?>
        {

        };
        return Core.RequestAsync("POST", "/api/v1/postal-code-geo/", json, files, options, cancellationToken);
    }
}
