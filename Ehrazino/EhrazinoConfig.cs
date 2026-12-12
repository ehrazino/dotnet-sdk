// این فایل را generate-sdks.ts ساخته است؛ دستی ویرایش نکنید.

#nullable enable
using System;

namespace Ehrazino;

/// <summary>
/// تنظیمات سراسری. یا با متغیر محیطی EHRAZINO_API_KEY، یا پیش از فراخوان:
/// EhrazinoConfig.ApiKey = "…". کلید را در گیت نگذارید.
/// 🔴 فقط سمت سرور. کلید API در اپ کاربر یعنی هر کسی با آن از موجودی شما استعلام می‌گیرد.
/// </summary>
public static class EhrazinoConfig
{
    public static string? ApiKey { get; set; } = Environment.GetEnvironmentVariable("EHRAZINO_API_KEY");
    public static int TimeoutSeconds { get; set; } = 30;
    public static bool SslVerify { get; set; } = true;
    public static string BaseUrl { get; set; } = "https://ehrazino.com";
    public const string SdkVersion = "1.0.0";
}

/// <summary>تنظیم همین یک فراخوان؛ هر چه null بماند، از EhrazinoConfig خوانده می‌شود.</summary>
public sealed class RequestOptions
{
    public string? ApiKey { get; set; }
    public int? TimeoutSeconds { get; set; }
    /// <summary>برای تکرار امن: همان کلید، همان پاسخ، بی کسر دوباره (۲۴ ساعت).</summary>
    public string? IdempotencyKey { get; set; }
}
