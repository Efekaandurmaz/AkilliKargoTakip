using System.IO;
using System.Text.Json;

namespace AkilliKargoTakip.Data
{
    public static class AppConfig
    {
        private const string ConfigFileName = "appsettings.json";
        private const string DefaultAiModel = "gemini-2.5-flash";

        public static string GetConnectionString()
        {
            string? envConnection = Environment.GetEnvironmentVariable("AKILLIKARGO_CONNECTION_STRING");
            if (!string.IsNullOrWhiteSpace(envConnection))
            {
                return envConnection.Trim();
            }

            using JsonDocument? document = LoadConfigDocument();
            if (document == null)
            {
                throw new InvalidOperationException(
                    "appsettings.json dosyası bulunamadı. Lütfen appsettings.example.json dosyasını appsettings.json olarak kopyalayıp bağlantı dizesini tanımlayın.");
            }

            if (document.RootElement.TryGetProperty("ConnectionStrings", out JsonElement connSection) &&
                connSection.TryGetProperty("DefaultConnection", out JsonElement defaultConn))
            {
                string? value = defaultConn.GetString();
                if (!string.IsNullOrWhiteSpace(value))
                {
                    return value.Trim();
                }
            }

            throw new InvalidOperationException(
                "appsettings.json içinde ConnectionStrings:DefaultConnection değeri tanımlı değil.");
        }

        public static string? GetAiApiKey()
        {
            string? envApiKey = Environment.GetEnvironmentVariable("AKILLIKARGO_AI_API_KEY");
            if (!string.IsNullOrWhiteSpace(envApiKey))
            {
                return envApiKey.Trim();
            }

            using JsonDocument? document = LoadConfigDocument();
            if (document != null &&
                document.RootElement.TryGetProperty("AiSettings", out JsonElement aiSection) &&
                aiSection.TryGetProperty("ApiKey", out JsonElement apiKeyElement))
            {
                string? value = apiKeyElement.GetString();
                if (!string.IsNullOrWhiteSpace(value))
                {
                    return value.Trim();
                }
            }

            return null;
        }

        public static string GetAiModel()
        {
            using JsonDocument? document = LoadConfigDocument();
            if (document != null &&
                document.RootElement.TryGetProperty("AiSettings", out JsonElement aiSection) &&
                aiSection.TryGetProperty("Model", out JsonElement modelElement))
            {
                string? value = modelElement.GetString();
                if (!string.IsNullOrWhiteSpace(value))
                {
                    return value.Trim();
                }
            }

            return DefaultAiModel;
        }

        private static JsonDocument? LoadConfigDocument()
        {
            string? path = FindConfigFilePath();
            if (path == null)
            {
                return null;
            }

            string json = File.ReadAllText(path);
            return JsonDocument.Parse(json);
        }

        private static string? FindConfigFilePath()
        {
            string baseCandidate = Path.Combine(AppContext.BaseDirectory, ConfigFileName);
            if (File.Exists(baseCandidate))
            {
                return baseCandidate;
            }

            string currentCandidate = Path.Combine(Directory.GetCurrentDirectory(), ConfigFileName);
            if (File.Exists(currentCandidate))
            {
                return currentCandidate;
            }

            DirectoryInfo? directory = new DirectoryInfo(AppContext.BaseDirectory);
            for (int i = 0; i < 4 && directory?.Parent != null; i++)
            {
                directory = directory.Parent;
                string parentCandidate = Path.Combine(directory.FullName, ConfigFileName);
                if (File.Exists(parentCandidate))
                {
                    return parentCandidate;
                }
            }

            return null;
        }
    }
}
