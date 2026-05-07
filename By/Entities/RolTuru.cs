namespace By.Entities {
    public enum RolTuru {
        yok,
        kullanici,
        yonetici,
        admin
    }
    public static class RolTuruExtensions {
        public static T ToEnum<T>(this string value, T defaultValue) where T : struct, Enum {
            if (string.IsNullOrEmpty(value)) {
                return defaultValue;
            }
            T result;
            return Enum.TryParse<T>(value, true, out result) ? result : defaultValue;
        }
    }
}