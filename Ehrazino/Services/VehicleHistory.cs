// این فایل را generate-sdks.ts ساخته است؛ دستی ویرایش نکنید.

#nullable enable
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Ehrazino.Services;

/// <summary>
/// استعلام سوابق خودرو پیش از خرید: POST /api/v1/vehicle-history/
/// دومرحله‌ای: بار اول بی otp و verificationId؛ بار دوم همان ورودی به‌علاوهٔ این دو.
/// </summary>
public static class VehicleHistory
{
    /// <param name="nationalCode">کد ملی خریدار. ده رقم؛ کد ملی کسی که استعلام را می‌خواهد.</param>
    /// <param name="ownerNationalCode">کد ملی مالک. کد ملی مالک (فروشنده)، ده رقم. کد تأیید به موبایل همین شخص پیامک می‌شود.</param>
    /// <param name="bookletNumber">شمارهٔ برگ سبز. شمارهٔ برگ سبز خودرو، حداکثر پانزده رقم. دست‌کم یکی از این و بارکد خودرو لازم است.</param>
    /// <param name="barcode">بارکد خودرو. بارکد خودرو، حداکثر ده رقم. دست‌کم یکی از این و شمارهٔ برگ سبز لازم است.</param>
    /// <param name="otp">فقط مرحلهٔ دوم: کدی که شخص با پیامک گرفته.</param>
    /// <param name="verificationId">فقط مرحلهٔ دوم: همان verification_id پاسخ مرحلهٔ اول. به ورودی همان مرحله بسته است.</param>
    public static Task<EhrazinoResult> CallAsync(
        string nationalCode,
        string ownerNationalCode,
        string? bookletNumber = null,
        string? barcode = null,
        string? otp = null,
        string? verificationId = null,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        var json = new Dictionary<string, object?>
        {
            ["nationalCode"] = nationalCode,
            ["ownerNationalCode"] = ownerNationalCode,
            ["bookletNumber"] = bookletNumber,
            ["barcode"] = barcode,
            ["otp"] = otp,
            ["verification_id"] = verificationId,
        };
        var files = new Dictionary<string, string?>
        {

        };
        return Core.RequestAsync("POST", "/api/v1/vehicle-history/", json, files, options, cancellationToken);
    }
}
