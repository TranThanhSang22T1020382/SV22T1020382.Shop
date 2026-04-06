namespace SV22T1020382.BusinessLayers
{
    public class Configuration
    {
        public static string? ConnectionString { get; private set; }

        public static void Initialize(string connectionString)
        {
            ConnectionString = connectionString;
        }
    }
}