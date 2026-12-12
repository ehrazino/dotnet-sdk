// این فایل را generate-sdks.ts ساخته است؛ دستی ویرایش نکنید.

#nullable enable
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Ehrazino.Services;

/// <summary>
/// تطابق شبا و نام: POST /api/v1/iban-name-match/
/// </summary>
public static class IbanNameMatch
{
    /// <param name="iban">شبا. IR و ۲۴ رقم، بی فاصله.</param>
    /// <param name="name">نام. نام و نام خانوادگی به فارسی، دست‌کم سه حرف.</param>
    public static Task<EhrazinoResult> CallAsync(
        string iban,
        string name,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        var json = new Dictionary<string, object?>
        {
            ["iban"] = iban,
            ["name"] = name,
        };
        var files = new Dictionary<string, string?>
        {

        };
        return Core.RequestAsync("POST", "/api/v1/iban-name-match/", json, files, options, cancellationToken);
    }
}
