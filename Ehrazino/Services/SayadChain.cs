// این فایل را generate-sdks.ts ساخته است؛ دستی ویرایش نکنید.

#nullable enable
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Ehrazino.Services;

/// <summary>
/// زنجیره انتقالات چک صیادی: POST /api/v1/sayad-chain/
/// </summary>
public static class SayadChain
{
    /// <param name="sayadId">شناسهٔ صیاد. شانزده رقم.</param>
    /// <param name="nationalCode">کد ملی یا شناسهٔ ملی صادرکنندهٔ چک. شخص حقیقی: کد ملی ده‌رقمی. شخص حقوقی: شناسهٔ ملی یازده‌رقمی شرکت.</param>
    /// <param name="chequeType">نوع چک. اگر نفرستید، 1.</param>
    public static Task<EhrazinoResult> CallAsync(
        string sayadId,
        string nationalCode,
        string? chequeType = null,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        var json = new Dictionary<string, object?>
        {
            ["sayadId"] = sayadId,
            ["nationalCode"] = nationalCode,
            ["chequeType"] = chequeType,
        };
        var files = new Dictionary<string, string?>
        {

        };
        return Core.RequestAsync("POST", "/api/v1/sayad-chain/", json, files, options, cancellationToken);
    }
}
