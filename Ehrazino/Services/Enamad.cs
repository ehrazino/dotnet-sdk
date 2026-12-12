// این فایل را generate-sdks.ts ساخته است؛ دستی ویرایش نکنید.

#nullable enable
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Ehrazino.Services;

/// <summary>
/// استعلام اینماد: POST /api/v1/enamad/
/// </summary>
public static class Enamad
{
    /// <param name="website">نشانی وبگاه. نام دامنه، مثل example.com؛ https:// و www. خودکار حذف می‌شوند.</param>
    public static Task<EhrazinoResult> CallAsync(
        string website,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        var json = new Dictionary<string, object?>
        {
            ["website"] = website,
        };
        var files = new Dictionary<string, string?>
        {

        };
        return Core.RequestAsync("POST", "/api/v1/enamad/", json, files, options, cancellationToken);
    }
}
