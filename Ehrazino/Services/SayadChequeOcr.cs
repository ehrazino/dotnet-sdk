// این فایل را generate-sdks.ts ساخته است؛ دستی ویرایش نکنید.

#nullable enable
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Ehrazino.Services;

/// <summary>
/// OCR چک صیادی: POST /api/v1/sayad-cheque-ocr/ (multipart)
/// </summary>
public static class SayadChequeOcr
{
    /// <param name="image">تصویر چک. فایل JPEG، PNG یا WebP، حداکثر ۵۰۰۰ کیلوبایت. (مسیر فایل روی دیسک)</param>
    public static Task<EhrazinoResult> CallAsync(
        string image,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        var json = new Dictionary<string, object?>
        {

        };
        var files = new Dictionary<string, string?>
        {
            ["image"] = image,
        };
        return Core.RequestAsync("POST", "/api/v1/sayad-cheque-ocr/", json, files, options, cancellationToken);
    }
}
