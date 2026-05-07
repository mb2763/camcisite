namespace ByUI.Services.Licensing {
    public interface ILicenseService {
        void EnsureLicense();
        LicenseValidationResult Validate();
        LicenseInfo GetCurrentLicense();
        string GetMachineCode();
        bool Activate(string licenseKey, out string message);
        }
    }