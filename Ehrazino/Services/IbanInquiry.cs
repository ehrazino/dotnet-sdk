// این فایل را generate-sdks.ts ساخته است؛ دستی ویرایش نکنید.

#nullable enable
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Ehrazino.Services;

/// <summary>
/// استعلام شماره شبا: POST /api/v1/iban-inquiry/
/// </summary>
public static class IbanInquiry
{
    /// <param name="iban">شبا. IR و ۲۴ رقم، بی فاصله.</param>
    public static Task<EhrazinoResult> CallAsync(
        string iban,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        var json = new Dictionary<string, object?>
        {
            ["iban"] = iban,
        };
        var files = new Dictionary<string, string?>
        {

        };
        return Core.RequestAsync("POST", "/api/v1/iban-inquiry/", json, files, options, cancellationToken);
    }
}
