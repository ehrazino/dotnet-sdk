// این فایل را generate-sdks.ts ساخته است؛ دستی ویرایش نکنید.

#nullable enable
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Ehrazino.Services;

/// <summary>
/// استعلام هویت اتباع خارجی: POST /api/v1/foreigner-identity/
/// </summary>
public static class ForeignerIdentity
{
    /// <param name="fida">شناسهٔ فیدا. ده تا شانزده رقم.</param>
    public static Task<EhrazinoResult> CallAsync(
        string fida,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        var json = new Dictionary<string, object?>
        {
            ["fida"] = fida,
        };
        var files = new Dictionary<string, string?>
        {

        };
        return Core.RequestAsync("POST", "/api/v1/foreigner-identity/", json, files, options, cancellationToken);
    }
}
