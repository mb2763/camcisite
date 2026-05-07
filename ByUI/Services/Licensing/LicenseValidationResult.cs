namespace ByUI.Services.Licensing {
    public class LicenseValidationResult {
        public bool IsValid { get; set; }
        public bool IsTrial { get; set; }
        public int RemainingDays { get; set; }
        public string Message { get; set; } = string.Empty;
        }
    }