// این فایل را generate-sdks.ts ساخته است؛ دستی ویرایش نکنید.

#nullable enable
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Ehrazino.Services;

/// <summary>
/// تطابق کد ملی و شبا بدون تاریخ تولد: POST /api/v1/iban-national-id-match-lite/
/// </summary>
public static class IbanNationalIdMatchLite
{
    /// <param name="nationalCode">کد ملی. ده رقم، با رقم کنترل معتبر.</param>
    /// <param name="iban">شبا. IR و ۲۴ رقم، بی فاصله.</param>
    public static Task<EhrazinoResult> CallAsync(
        string nationalCode,
        string iban,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        var json = new Dictionary<string, object?>
        {
            ["nationalCode"] = nationalCode,
            ["iban"] = iban,
        };
        var files = new Dictionary<string, string?>
        {

        };
        return Core.RequestAsync("POST", "/api/v1/iban-national-id-match-lite/", json, files, options, cancellationToken);
    }
}
