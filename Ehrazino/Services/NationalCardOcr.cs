// این فایل را generate-sdks.ts ساخته است؛ دستی ویرایش نکنید.

#nullable enable
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Ehrazino.Services;

/// <summary>
/// OCR کارت ملی: POST /api/v1/national-card-ocr/ (multipart)
/// </summary>
public static class NationalCardOcr
{
    /// <param name="front">تصویر روی کارت ملی. فایل JPEG، PNG یا WebP، حداکثر ۴۰۹۶ کیلوبایت. (مسیر فایل روی دیسک)</param>
    /// <param name="back">تصویر پشت کارت ملی. فایل JPEG، PNG یا WebP، حداکثر ۴۰۹۶ کیلوبایت. (مسیر فایل روی دیسک)</param>
    public static Task<EhrazinoResult> CallAsync(
        string front,
        string? back = null,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        var json = new Dictionary<string, object?>
        {

        };
        var files = new Dictionary<string, string?>
        {
            ["front"] = front,
            ["back"] = back,
        };
        return Core.RequestAsync("POST", "/api/v1/national-card-ocr/", json, files, options, cancellationToken);
    }
}
