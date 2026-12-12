// این فایل را generate-sdks.ts ساخته است؛ دستی ویرایش نکنید.

#nullable enable
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Ehrazino.Services;

/// <summary>
/// استعلام اطلاعات صنف: POST /api/v1/guild-inquiry/
/// </summary>
public static class GuildInquiry
{
    /// <param name="guildCode">شناسهٔ صنفی. ده رقم.</param>
    public static Task<EhrazinoResult> CallAsync(
        string guildCode,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        var json = new Dictionary<string, object?>
        {
            ["guildCode"] = guildCode,
        };
        var files = new Dictionary<string, string?>
        {

        };
        return Core.RequestAsync("POST", "/api/v1/guild-inquiry/", json, files, options, cancellationToken);
    }
}
