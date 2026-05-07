namespace ByUI.Services.Licensing {
    public class LicenseInfo {
        public string LicenseType { get; set; } = "Trial"; // Trial / Licensed
        public DateTime FirstRunUtc { get; set; }
        public DateTime ExpireDateUtc { get; set; }
        public string MachineCode { get; set; } = string.Empty;
        public string? LicenseKey { get; set; }
        }
    }