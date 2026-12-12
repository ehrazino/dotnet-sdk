// این فایل را generate-sdks.ts ساخته است؛ دستی ویرایش نکنید.

#nullable enable
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Ehrazino.Services;

/// <summary>
/// تبدیل کد پستی به آدرس: POST /api/v1/address-lookup/
/// </summary>
public static class AddressLookup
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
        return Core.RequestAsync("POST", "/api/v1/address-lookup/", json, files, options, cancellationToken);
    }
}
