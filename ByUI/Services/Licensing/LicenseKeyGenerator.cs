using System.Security.Cryptography;
using System.Text;

namespace ByUI.Services.Licensing {
    public static class LicenseKeyGenerator {
        private const string SecretKey = "BY_2026_LISANS_SECRET_123456";

        public static string Generate60DayLicense(string machineCode) {
            var expireDate = DateTime.UtcNow.AddDays(60).Date;
            var payload = $"{machineCode}|{expireDate:yyyy-MM-dd}|TIME";

            using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(SecretKey));
            var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(payload));
            var signature = Convert.ToHexString(hash);

            var payloadBase64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(payload));
            return $"{payloadBase64}.{signature}";
            }

        public static string GenerateLicense(string machineCode, DateTime expireDate) {
            var payload = $"{machineCode}|{expireDate:yyyy-MM-dd}|TIME";

            using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(SecretKey));
            var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(payload));
            var signature = Convert.ToHexString(hash);

            var payloadBase64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(payload));
            return $"{payloadBase64}.{signature}";
            }
        }
    }