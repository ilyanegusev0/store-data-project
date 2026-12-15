namespace StoreDataProject.Utils
{
    public static class ValidationHelper
    {
        public static void EnsureNotEmpty(ref string value, string message, string paramName)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException(message, paramName);

            value = value.Trim();
        }

        public static void EnsureNonNegative(decimal value, string message, string paramName)
        {
            if (value < 0)
                throw new ArgumentException(message, paramName);
        }

        public static void EnsurePositive(int value, string message, string paramName)
        {
            if (value <= 0)
                throw new ArgumentException(message, paramName);
        }
    }
}
