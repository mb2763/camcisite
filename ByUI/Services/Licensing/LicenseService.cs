using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace ByUI.Services.Licensing {
    public class LicenseService : ILicenseService {
        private readonly string _licenseFilePath;

        // Not:
        // Bu basit bir örnek. Daha güvenli yapmak istersen bunu appsettings veya server-side secret olarak tut.
        private const string SecretKey = "BY_2026_LISANS_SECRET_123456";

        public LicenseService() {
            var dir = Path.Combine(AppContext.BaseDirectory, "App_Data");
            if (!Directory.Exists(dir))
                Directory.CreateDirectory(dir);

            _licenseFilePath = Path.Combine(dir, "license.json");
            }

        public void EnsureLicense() {
            if (File.Exists(_licenseFilePath))
                return;

            var info = new LicenseInfo {
                LicenseType = "Trial",
                FirstRunUtc = DateTime.UtcNow,
                ExpireDateUtc = DateTime.UtcNow.AddDays(60),
                MachineCode = GetMachineCode()
                };

            Save(info);
            }

        public LicenseValidationResult Validate() {
            EnsureLicense();

            var license = Load();
            var machineCode = GetMachineCode();

            if (license == null) {
                return new LicenseValidationResult {
                    IsValid = false,
                    Message = "Lisans dosyası okunamadı."
                    };
                }

            if (!string.Equals(license.MachineCode, machineCode, StringComparison.OrdinalIgnoreCase)) {
                return new LicenseValidationResult {
                    IsValid = false,
                    Message = "Bu lisans farklı bir bilgisayara ait."
                    };
                }

            // Kullanıcı lisans anahtarı girmişse onu doğrula
            if (!string.IsNullOrWhiteSpace(license.LicenseKey)) {
                if (!TryValidateKey(license.LicenseKey!, machineCode, out var expireDate, out var error)) {
                    return new LicenseValidationResult {
                        IsValid = false,
                        Message = error
                        };
                    }

                var remainingLicensedDays = (expireDate.Date - DateTime.UtcNow.Date).Days;
                if (remainingLicensedDays < 0) {
                    return new LicenseValidationResult {
                        IsValid = false,
                        Message = "Lisans süresi dolmuş."
                        };
                    }

                return new LicenseValidationResult {
                    IsValid = true,
                    IsTrial = false,
                    RemainingDays = remainingLicensedDays,
                    Message = $"Lisans geçerli. Kalan gün: {remainingLicensedDays}"
                    };
                }

            // Trial kontrolü
            var remainingTrialDays = (license.ExpireDateUtc.Date - DateTime.UtcNow.Date).Days;
            if (remainingTrialDays < 0) {
                return new LicenseValidationResult {
                    IsValid = false,
                    IsTrial = true,
                    RemainingDays = 0,
                    Message = "60 günlük deneme süresi dolmuş."
                    };
                }

            return new LicenseValidationResult {
                IsValid = true,
                IsTrial = true,
                RemainingDays = remainingTrialDays,
                Message = $"Deneme sürümü aktif. Kalan gün: {remainingTrialDays}"
                };
            }

        public LicenseInfo GetCurrentLicense() {
            EnsureLicense();
            return Load() ?? new LicenseInfo();
            }

        public string GetMachineCode() {
            var raw = $"{Environment.MachineName}|{RuntimeInformation.OSDescription}|{RuntimeInformation.OSArchitecture}|{Environment.ProcessorCount}";
            var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(raw));
            return Convert.ToHexString(bytes);
            }

        public bool Activate(string licenseKey, out string message) {
            var machineCode = GetMachineCode();

            if (!TryValidateKey(licenseKey, machineCode, out var expireDate, out var error)) {
                message = error;
                return false;
                }

            var info = Load() ?? new LicenseInfo();
            info.LicenseType = "Licensed";
            info.LicenseKey = licenseKey;
            info.MachineCode = machineCode;
            info.ExpireDateUtc = expireDate;

            if (info.FirstRunUtc == default)
                info.FirstRunUtc = DateTime.UtcNow;

            Save(info);

            message = $"Lisans aktif edildi. Bitiş tarihi: {expireDate:dd.MM.yyyy}";
            return true;
            }

        private bool TryValidateKey(string key, string currentMachineCode, out DateTime expireDate, out string error) {
            expireDate = DateTime.MinValue;
            error = string.Empty;

            try {
                var parts = key.Split('.');
                if (parts.Length != 2) {
                    error = "Lisans formatı hatalı.";
                    return false;
                    }

                var payloadBase64 = parts[0];
                var signature = parts[1];

                var payload = Encoding.UTF8.GetString(Convert.FromBase64String(payloadBase64));
                var expectedSignature = Sign(payload);

                if (!SecureEquals(signature, expectedSignature)) {
                    error = "Lisans imzası geçersiz.";
                    return false;
                    }

                var payloadParts = payload.Split('|');
                if (payloadParts.Length != 3) {
                    error = "Lisans içeriği hatalı.";
                    return false;
                    }

                var machineCode = payloadParts[0];
                var expireText = payloadParts[1];
                var type = payloadParts[2];

                if (!string.Equals(machineCode, currentMachineCode, StringComparison.OrdinalIgnoreCase)) {
                    error = "Bu lisans bu bilgisayar için üretilmemiş.";
                    return false;
                    }

                if (!string.Equals(type, "TIME", StringComparison.OrdinalIgnoreCase)) {
                    error = "Lisans tipi desteklenmiyor.";
                    return false;
                    }

                if (!DateTime.TryParse(expireText, out expireDate)) {
                    error = "Lisans tarihi okunamadı.";
                    return false;
                    }

                if (expireDate.Date < DateTime.UtcNow.Date) {
                    error = "Lisans süresi dolmuş.";
                    return false;
                    }

                return true;
                } catch {
                error = "Lisans çözümlenemedi.";
                return false;
                }
            }

        private string Sign(string payload) {
            using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(SecretKey));
            var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(payload));
            return Convert.ToHexString(hash);
            }

        private bool SecureEquals(string a, string b) {
            var ba = Encoding.UTF8.GetBytes(a);
            var bb = Encoding.UTF8.GetBytes(b);

            if (ba.Length != bb.Length)
                return false;

            return CryptographicOperations.FixedTimeEquals(ba, bb);
            }

        private LicenseInfo? Load() {
            if (!File.Exists(_licenseFilePath))
                return null;

            var json = File.ReadAllText(_licenseFilePath);
            return JsonSerializer.Deserialize<LicenseInfo>(json);
            }

        private void Save(LicenseInfo info) {
            var json = JsonSerializer.Serialize(info, new JsonSerializerOptions {
                WriteIndented = true
                });

            File.WriteAllText(_licenseFilePath, json);
            }
        }
    }