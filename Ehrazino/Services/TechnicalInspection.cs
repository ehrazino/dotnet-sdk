// این فایل را generate-sdks.ts ساخته است؛ دستی ویرایش نکنید.

#nullable enable
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Ehrazino.Services;

/// <summary>
/// استعلام معاینه فنی خودرو: POST /api/v1/technical-inspection/
/// </summary>
public static class TechnicalInspection
{
    /// <param name="plate"></param>
    public static Task<EhrazinoResult> CallAsync(
        IDictionary<string, string> plate,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        var json = new Dictionary<string, object?>
        {
            ["plate"] = plate,
        };
        var files = new Dictionary<string, string?>
        {

        };
        return Core.RequestAsync("POST", "/api/v1/technical-inspection/", json, files, options, cancellationToken);
    }
}
