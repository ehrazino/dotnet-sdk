// نمونه: dotnet run --project Example (کلید در متغیر محیطی EHRAZINO_API_KEY)
using Ehrazino.Services;

var result = await Shahkar.CallAsync("0013542419", "09120000000");

if (result.Success)
{
    var matched = result.Data?.GetProperty("matched").GetBoolean() == true;
    Console.WriteLine(matched ? "تطابق دارد" : "تطابق ندارد");
}
else
{
    Console.WriteLine($"خطا: {result.Code}، {result.Message}");
}
if (result.AmountRial != null) Console.WriteLine($"کسر شد: {result.AmountRial} ریال");
