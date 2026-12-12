// این فایل را generate-sdks.ts ساخته است؛ دستی ویرایش نکنید.

#nullable enable
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Ehrazino.Services;

/// <summary>
/// احراز مالکیت خودرو: POST /api/v1/vehicle-owner-verification/
/// دومرحله‌ای: بار اول بی otp و verificationId؛ بار دوم همان ورودی به‌علاوهٔ این دو.
/// </summary>
public static class VehicleOwnerVerification
{
    /// <param name="nationalCode">کد ملی مالک. ده رقم. کد تأیید به موبایل ثبت‌شدهٔ همین شخص پیامک می‌شود.</param>
    /// <param name="cardNo">بارکد پشت کارت خودرو. شمارهٔ بارکد پشت کارت خودرو، با رقم. دست‌کم یکی از این و شمارهٔ سند لازم است.</param>
    /// <param name="certificateNo">شمارهٔ سند خودرو. شمارهٔ سند خودرو، با رقم. دست‌کم یکی از این و بارکد پشت کارت لازم است.</param>
    /// <param name="otp">فقط مرحلهٔ دوم: کدی که شخص با پیامک گرفته.</param>
    /// <param name="verificationId">فقط مرحلهٔ دوم: همان verification_id پاسخ مرحلهٔ اول. به ورودی همان مرحله بسته است.</param>
    public static Task<EhrazinoResult> CallAsync(
        string nationalCode,
        string? cardNo = null,
        string? certificateNo = null,
        string? otp = null,
        string? verificationId = null,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        var json = new Dictionary<string, object?>
        {
            ["nationalCode"] = nationalCode,
            ["cardNo"] = cardNo,
            ["certificateNo"] = certificateNo,
            ["otp"] = otp,
            ["verification_id"] = verificationId,
        };
        var files = new Dictionary<string, string?>
        {

        };
        return Core.RequestAsync("POST", "/api/v1/vehicle-owner-verification/", json, files, options, cancellationToken);
    }
}
