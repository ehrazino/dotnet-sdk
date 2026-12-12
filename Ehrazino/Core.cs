// این فایل را generate-sdks.ts ساخته است؛ دستی ویرایش نکنید.

#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace Ehrazino;

/// <summary>یک فراخوان. هرگز استثنا نمی‌اندازد؛ همیشه EhrazinoResult.</summary>
public static class Core
{
    private static readonly HttpClient Secure = new HttpClient { Timeout = Timeout.InfiniteTimeSpan };
    private static readonly Lazy<HttpClient> Insecure = new(() => new HttpClient(new HttpClientHandler
    {
        ServerCertificateCustomValidationCallback = (_, _, _, _) => true,
    }) { Timeout = Timeout.InfiniteTimeSpan });

    public static async Task<EhrazinoResult> RequestAsync(
        string method,
        string path,
        IDictionary<string, object?> json,
        IDictionary<string, string?> files,
        RequestOptions? options,
        CancellationToken cancellationToken = default)
    {
        var apiKey = options?.ApiKey ?? EhrazinoConfig.ApiKey;
        if (string.IsNullOrEmpty(apiKey))
        {
            return EhrazinoResult.Failure("missing_api_key", "کلید API تنظیم نشده است (EHRAZINO_API_KEY).", 0);
        }
        var timeout = TimeSpan.FromSeconds(options?.TimeoutSeconds ?? EhrazinoConfig.TimeoutSeconds);

        using var request = new HttpRequestMessage(new HttpMethod(method), EhrazinoConfig.BaseUrl.TrimEnd('/') + path);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        request.Headers.UserAgent.ParseAdd("ehrazino-dotnet-sdk/" + EhrazinoConfig.SdkVersion);
        if (!string.IsNullOrEmpty(options?.IdempotencyKey))
        {
            request.Headers.Add("Idempotency-Key", options!.IdempotencyKey);
        }

        var fields = new Dictionary<string, object>();
        foreach (var pair in json)
        {
            if (pair.Value != null) fields[pair.Key] = pair.Value;
        }
        var fileFields = new Dictionary<string, string>();
        foreach (var pair in files)
        {
            if (pair.Value != null) fileFields[pair.Key] = pair.Value;
        }

        try
        {
            if (method != "GET")
            {
                if (fileFields.Count > 0)
                {
                    // boundary بی نقل‌قول: .NET پیش‌فرض boundary="…" می‌نویسد که درست است ولی
                    // بعضی سرورها و پراکسی‌ها نمی‌خوانندش؛ زبان‌های دیگر SDK هم بی نقل‌قول‌اند.
                    var boundary = "ehrazino-" + Guid.NewGuid().ToString("N");
                    var form = new MultipartFormDataContent(boundary);
                    form.Headers.Remove("Content-Type");
                    form.Headers.TryAddWithoutValidation("Content-Type", "multipart/form-data; boundary=" + boundary);
                    // 🔴 سرآیند هر بخش دستی و با نقل‌قول. پیش‌فرض .NET، name=front بی نقل‌قول
                    // به‌علاوهٔ filename*، را پارسر multipart سرور (undici) نمی‌پذیرد و هر
                    // بارگذاری با «بدنهٔ multipart خوانا نیست» رد می‌شد.
                    foreach (var pair in fields)
                    {
                        var text = pair.Value is string s ? s : JsonSerializer.Serialize(pair.Value);
                        var part = new StringContent(text, Encoding.UTF8);
                        part.Headers.ContentType = null;
                        part.Headers.TryAddWithoutValidation("Content-Disposition", $"form-data; name=\"{Safe(pair.Key)}\"");
                        form.Add(part);
                    }
                    foreach (var pair in fileFields)
                    {
                        var bytes = await File.ReadAllBytesAsync(pair.Value, cancellationToken).ConfigureAwait(false);
                        var part = new ByteArrayContent(bytes);
                        part.Headers.TryAddWithoutValidation("Content-Type", "application/octet-stream");
                        part.Headers.TryAddWithoutValidation(
                            "Content-Disposition",
                            $"form-data; name=\"{Safe(pair.Key)}\"; filename=\"{Safe(Path.GetFileName(pair.Value))}\"");
                        form.Add(part);
                    }
                    request.Content = form;
                }
                else
                {
                    request.Content = new StringContent(JsonSerializer.Serialize(fields), Encoding.UTF8, "application/json");
                }
            }
        }
        catch (IOException e)
        {
            return EhrazinoResult.Failure("file_not_readable", "فایل خوانده نمی‌شود: " + e.Message, 0);
        }
        catch (UnauthorizedAccessException e)
        {
            return EhrazinoResult.Failure("file_not_readable", "فایل خوانده نمی‌شود: " + e.Message, 0);
        }

        using var timeoutSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeoutSource.CancelAfter(timeout);
        var client = EhrazinoConfig.SslVerify ? Secure : Insecure.Value;
        try
        {
            using var response = await client.SendAsync(request, timeoutSource.Token).ConfigureAwait(false);
            var body = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
            return EhrazinoResult.FromBody(body, (int)response.StatusCode);
        }
        catch (HttpRequestException e)
        {
            return EhrazinoResult.Failure("network_error", "پاسخی نیامد: " + e.Message, 0);
        }
        catch (TaskCanceledException)
        {
            return EhrazinoResult.Failure("network_error", "پاسخی در مهلت نیامد.", 0);
        }
    }

    /// <summary>نام امن برای سرآیند: فقط حروف لاتین، رقم و . - _؛ بقیه «_».</summary>
    private static string Safe(string name)
    {
        var chars = name.ToCharArray();
        for (var i = 0; i < chars.Length; i++)
        {
            var c = chars[i];
            if (!(c is >= 'a' and <= 'z' || c is >= 'A' and <= 'Z' || c is >= '0' and <= '9' || c is '.' or '-' or '_')) chars[i] = '_';
        }
        return chars.Length == 0 ? "upload" : new string(chars);
    }

    /// <summary>موجودی قابل خرج و مبلغ قفل‌شده، به ریال. مبلغی کسر نمی‌شود.</summary>
    public static Task<EhrazinoResult> BalanceAsync(RequestOptions? options = null, CancellationToken cancellationToken = default) =>
        RequestAsync("GET", "/api/v1/balance/", new Dictionary<string, object?>(), new Dictionary<string, string?>(), options, cancellationToken);
}
