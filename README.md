# SDK احرازینو برای .NET (C#)

کتابخانهٔ احرازینو برای فراخوان وب‌سرویس‌های استعلام از .NET (C#): هویتی، بانکی، چک، شرکت‌ها، خودرو، قبوض و پیامک. هر سرویس یک تابع است و خروجی همهٔ تابع‌ها یک شکل دارد.

- مستندات کامل API، کدهای خطا و هزینهٔ هر پاسخ: https://ehrazino.com/api/docs/
- تعرفهٔ هر فراخوان: https://ehrazino.com/api/pricing/
- ساخت حساب و کلید API: https://ehrazino.com/api/

> 🔴 **فقط سمت سرور.** کلید API را هرگز در مرورگر، اپ موبایل یا مخزن گیت نگذارید؛ هر کسی که کلید را داشته باشد، از موجودی شما استعلام می‌گیرد.

## پیش‌نیاز

.NET ۶ به بعد. بی هیچ وابستگی.

## نصب

پروژهٔ `Ehrazino/Ehrazino.csproj` را به solution خود اضافه کنید:

```bash
git clone https://github.com/ehrazino/dotnet-sdk.git
dotnet add reference dotnet-sdk/Ehrazino/Ehrazino.csproj
```

## تنظیم

```csharp
using Ehrazino;

EhrazinoConfig.ApiKey = "کلید از پنل کسب‌وکار"; // یا متغیر محیطی EHRAZINO_API_KEY
EhrazinoConfig.TimeoutSeconds = 30;
EhrazinoConfig.SslVerify = true;
```

## نمونه

```csharp
using Ehrazino.Services;

var result = await Shahkar.CallAsync("0013542419", "09120000000");

if (result.Success)
{
    var matched = result.Data?.GetProperty("matched").GetBoolean() == true;
    Console.WriteLine(matched ? "تطابق دارد" : "تطابق ندارد");
}
else
{
    Console.WriteLine($"{result.Code}: {result.Message}");
}
```

## شکل خروجی

هیچ تابعی استثنا نمی‌اندازد. خطای شبکه و خطای API هم همین شکل را دارند:

| فیلد | معنا |
|---|---|
| success | پاسخ موفق بود یا نه |
| code | `ok`، یا کد خطای API مثل `not_found` و `insufficient_funds`، یا `network_error` و `invalid_response` برای خطای راه |
| message | پیام فارسی خطا؛ برای پاسخ موفق خالی |
| data | پاسخ سرویس؛ برای پاسخ ناموفق، شیء خطا با جزئیات فیلدها |
| billing | مبلغ کسرشده (`amountRial`) و موجودی باقی‌مانده (`balanceRial`) به ریال؛ نبودنش یعنی مبلغی کسر نشد |
| request_id | شناسهٔ فراخوان، برای پیگیری در پشتیبانی |
| http_status | کد HTTP؛ صفر یعنی پاسخی نیامد |

در C# کلاس `EhrazinoResult` با `Success`، `Code`، `Message`، `Data` (JsonElement)، `AmountRial`، `BalanceRial`، `RequestId` و `HttpStatus`. ورودی‌های اختیاری با نام: `otp: …`.

کدام پاسخ‌ها هزینه دارند: https://ehrazino.com/api/docs/#errors

## سرویس‌های دومرحله‌ای (پیامک)

بار اول بی کد فراخوان کنید تا پیامک برود؛ پاسخ `verification_id` دارد. بار دوم همان ورودی را به‌علاوهٔ کدی که کاربر گرفته و همان `verification_id` بفرستید. هزینه فقط هنگام ارسال پیامک کسر می‌شود.

```csharp
var step1 = await SmsOtp.CallAsync("09120000000");
var verificationId = step1.Data?.GetProperty("verification_id").GetString();

// کاربر کد را وارد کرد:
var step2 = await SmsOtp.CallAsync("09120000000", otp: codeFromUser, verificationId: verificationId);
```

## سرویس‌های فایل‌دار

تصویر یا ویدیو را با مسیر فایل روی دیسک بدهید؛ SDK خودش آن را به‌صورت multipart می‌فرستد.

```csharp
var result = await NationalCardOcr.CallAsync("/path/to/front.jpg", back: "/path/to/back.jpg");
```

## تکرار امن

اگر مهلت فراخوان تمام شد و نمی‌دانید پاسخ رسید یا نه، همان فراخوان را با همان کلید تکرار بفرستید. تا ۲۴ ساعت، همان پاسخ اول برمی‌گردد، بی استعلام و کسر دوباره.

```csharp
var result = await Shahkar.CallAsync("0013542419", "09120000000",
    options: new RequestOptions { IdempotencyKey = Guid.NewGuid().ToString() });
```

## موجودی

```csharp
var result = await Core.BalanceAsync();
```

## فهرست سرویس‌ها

نسخهٔ 1.0.0، 75 سرویس. هر سرویس فقط وقتی کار می‌کند که برای حساب شما فعال باشد؛ وگرنه `service_not_granted` برمی‌گردد.

| سرویس | تابع | ورودی اجباری | ورودی اختیاری |
|---|---|---|---|
| تطابق شماره حساب و نام | `AccountNameMatch.CallAsync` | `bank`، `bankAccount`، `name` | - |
| تطابق کد ملی و شماره حساب | `AccountNationalIdMatch.CallAsync` | `nationalCode`، `birthDate`، `bank`، `bankAccount` | - |
| تبدیل حساب به شبا | `AccountToIban.CallAsync` | `bankAccount`، `bank` | - |
| استعلام تسهیلات فعال بانکی | `ActiveLoans.CallAsync` | `nationalCode` | - |
| استعلام پلاک‌های فعال | `ActivePlates.CallAsync` | `nationalCode`، `mobile` | - |
| تبدیل کد پستی به آدرس | `AddressLookup.CallAsync` | `postalCode` | - |
| استعلام قبض برق | `BillElectricity.CallAsync` | `billId` | - |
| استعلام قبض گاز | `BillGas.CallAsync` | `billId` | - |
| استعلام قبض ایرانسل | `BillIrancell.CallAsync` | `mobile` | - |
| استعلام قبض تلفن ثابت | `BillLandline.CallAsync` | `phoneNumber` | - |
| استعلام قبض همراه اول | `BillMci.CallAsync` | `mobile` | - |
| استعلام قبض رایتل | `BillRightel.CallAsync` | `mobile` | - |
| استعلام قبض آب | `BillWater.CallAsync` | `billId` | - |
| اعضای هیئت‌مدیره | `BoardMembers.CallAsync` | `companyNationalId` | - |
| تاریخچه هیئت‌مدیره | `BoardMembersHistory.CallAsync` | `companyNationalId` | - |
| استعلام چک برگشتی | `BouncedCheck.CallAsync` | `nationalCode` | `nationalityType` |
| استعلام اعتبار مجوز کسب‌وکار | `BusinessLicense.CallAsync` | `trackingCode` | - |
| استعلام نام صاحب کارت | `CardInquiry.CallAsync` | `cardNumber` | - |
| تطابق کارت و موبایل | `CardMobileMatch.CallAsync` | `cardNumber`، `mobile` | - |
| تطابق کارت و نام | `CardNameMatch.CallAsync` | `cardNumber`، `name` | - |
| تطابق کد ملی و کارت | `CardNationalIdMatch.CallAsync` | `nationalCode`، `birthDate`، `cardNumber` | - |
| تبدیل کارت به حساب | `CardToAccount.CallAsync` | `cardNumber` | - |
| تبدیل کارت به شبا | `CardToIban.CallAsync` | `cardNumber` | - |
| استعلام رنگ چک صیادی | `ChequeColor.CallAsync` | `nationalCode` | - |
| تطبیق شناسه ملی شرکت با موبایل مدیرعامل | `CompanyCeoMobileMatch.CallAsync` | `companyNationalId`، `mobile` | - |
| استعلام اطلاعات شرکت | `CompanyInquiry.CallAsync` | `companyNationalId` | - |
| استعلام آگهی تغییرات شرکت | `CompanyNewspapers.CallAsync` | `companyNationalId` | - |
| استعلام صاحبان امضای مجاز شرکت | `CompanySignatories.CallAsync` | `companyNationalId` | - |
| استعلام وضعیت گواهینامه | `DrivingLicense.CallAsync` | `nationalCode`، `mobile` | - |
| استعلام نمره منفی گواهینامه | `DrivingLicenseScore.CallAsync` | `nationalCode`، `mobile`، `licenseNumber` | - |
| استعلام معافیت تحصیلی | `EducationalExemption.CallAsync` | `nationalCode` | - |
| استعلام اینماد | `Enamad.CallAsync` | `website` | - |
| احراز هویت تصویری | `FaceVerification.CallAsync` | `nationalCode`، `birthDate`، `nationalCardSerial`، `face` | - |
| استعلام هویت اتباع خارجی | `ForeignerIdentity.CallAsync` | `fida` | - |
| استعلام خودروی کشف‌شده | `FoundCar.CallAsync` | `vin` | `agahiCaseNumber`، `kalantariCaseNumber` |
| استعلام موتورسیکلت کشف‌شده | `FoundMotorcycle.CallAsync` | `vin` | `agahiCaseNumber`، `kalantariCaseNumber` |
| استعلام اطلاعات صنف | `GuildInquiry.CallAsync` | `guildCode` | - |
| استعلام شماره شبا | `IbanInquiry.CallAsync` | `iban` | - |
| تطابق شبا و نام | `IbanNameMatch.CallAsync` | `iban`، `name` | - |
| تطابق کد ملی و شبا | `IbanNationalIdMatch.CallAsync` | `nationalCode`، `birthDate`، `iban` | - |
| تطابق کد ملی و شبا بدون تاریخ تولد | `IbanNationalIdMatchLite.CallAsync` | `nationalCode`، `iban` | - |
| تطابق درصدی اطلاعات هویتی | `IdentitySimilarity.CallAsync` | `nationalCode`، `birthDate`، `name`، `fatherName` | - |
| احراز هویت ویدئویی | `Liveness.CallAsync` | `nationalCode`، `birthDate`، `nationalCardSerial`، `line`، `video` | - |
| استعلام نظام پزشکی | `MedicalLicense.CallAsync` | `medicalCode` | - |
| استعلام وضعیت نظام وظیفه | `MilitaryService.CallAsync` | `nationalCode` | - |
| OCR کارت ملی | `NationalCardOcr.CallAsync` | `front` | `back` |
| استعلام اطلاعات هویتی | `NationalIdInquiry.CallAsync` | `nationalCode`، `birthDate` | - |
| احراز هویت یکپارچه | `OnlineAuthentication.CallAsync` | `nationalCode`، `mobile`، `birthDate` | `otp` |
| استعلام گذرنامه عادی و زیارتی | `PassportDetails.CallAsync` | `nationalCode` | - |
| استعلام گذرنامه عادی و زیارتی با تأیید صاحب آن (دومرحله‌ای) | `PassportDetailsConsent.CallAsync` | `nationalCode`، `mobile` | `otp`، `verificationId` |
| تصویر صفحهٔ اول گذرنامه (دومرحله‌ای) | `PassportImage.CallAsync` | `nationalCode`، `mobile` | `otp`، `verificationId` |
| استعلام نام لاتین گذرنامه (دومرحله‌ای) | `PassportLatin.CallAsync` | `nationalCode`، `mobile` | `otp`، `verificationId` |
| استعلام وضعیت گذرنامه | `PassportStatus.CallAsync` | `nationalCode`، `mobile` | - |
| تبدیل فارسی به فینگلیش | `PersianToFinglish.CallAsync` | `persianText` | - |
| استعلام تاریخچه پلاک | `PlateHistory.CallAsync` | `plate`، `nationalCode` | - |
| مختصات جغرافیایی کد پستی | `PostalCodeGeo.CallAsync` | `postalCode` | - |
| رهگیری مرسوله پستی | `PostalTracking.CallAsync` | `trackingCode` | - |
| استعلام کد ثنا | `SanaInquiry.CallAsync` | `nationalCode`، `mobile` | - |
| زنجیره انتقالات چک صیادی | `SayadChain.CallAsync` | `sayadId`، `nationalCode` | `chequeType` |
| استعلام چک صیادی | `SayadCheck.CallAsync` | `sayadId` | - |
| OCR چک صیادی | `SayadChequeOcr.CallAsync` | `image` | - |
| استعلام شاهکار | `Shahkar.CallAsync` | `nationalCode`، `mobile` | - |
| شاهکار با تأیید پیامکی (دومرحله‌ای) | `ShahkarSmsVerified.CallAsync` | `nationalCode`، `mobile` | `otp`، `verificationId` |
| ارسال کد تأیید پیامکی | `SmsCode.CallAsync` | `mobile`، `code` | `brand` |
| کد یکبارمصرف پیامکی (دومرحله‌ای) | `SmsOtp.CallAsync` | `mobile` | `otp`، `verificationId` |
| استعلام پرونده مالیاتی | `TaxRecords.CallAsync` | `nationalCode` | - |
| استعلام معاینه فنی خودرو | `TechnicalInspection.CallAsync` | `plate` | - |
| استعلام کارت و سند خودرو | `VehicleCards.CallAsync` | `plate`، `nationalCode` | - |
| استعلام خلافی خودرو | `VehicleFines.CallAsync` | `plate`، `nationalCode`، `mobile` | - |
| خلافی خودرو با جزئیات | `VehicleFinesDetails.CallAsync` | `plate`، `nationalCode`، `mobile` | - |
| استعلام سوابق خودرو پیش از خرید (دومرحله‌ای) | `VehicleHistory.CallAsync` | `nationalCode`، `ownerNationalCode` | `bookletNumber`، `barcode`، `otp`، `verificationId` |
| استعلام دوبارهٔ سوابق خودرو (دومرحله‌ای) | `VehicleHistoryRepeat.CallAsync` | `historyTrackingCode` | `otp`، `verificationId` |
| استعلام مشخصات خودرو | `VehicleInfo.CallAsync` | `plate`، `nationalCode` | - |
| احراز مالکیت خودرو (دومرحله‌ای) | `VehicleOwnerVerification.CallAsync` | `nationalCode` | `cardNo`، `certificateNo`، `otp`، `verificationId` |
| استعلام عکس تخلف خودرو | `VehicleViolationPhoto.CallAsync` | `plate`، `nationalCode`، `mobile`، `serialNo` | - |

## مجوز

MIT. این مخزن از روی سند OpenAPI احرازینو ساخته می‌شود؛ برای گزارش اشکال یا پیشنهاد، issue باز کنید یا از پنل کسب‌وکار تیکت بفرستید.
