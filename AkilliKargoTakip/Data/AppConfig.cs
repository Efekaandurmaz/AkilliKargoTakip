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

        public static void SaveAiApiKey(string apiKey)
        {
            if (string.IsNullOrWhiteSpace(apiKey))
            {
                throw new ArgumentException("API anahtarı boş bırakılamaz.", nameof(apiKey));
            }

            string defaultConnection = "Data Source=akillikargo.db";
            string provider = "Gemini";
            string model = DefaultAiModel;

            using (JsonDocument? existing = LoadConfigDocument())
            {
                if (existing != null)
                {
                    if (existing.RootElement.TryGetProperty("ConnectionStrings", out JsonElement connSection) &&
                        connSection.TryGetProperty("DefaultConnection", out JsonElement connValue) &&
                        !string.IsNullOrWhiteSpace(connValue.GetString()))
                    {
                        defaultConnection = connValue.GetString()!.Trim();
                    }

                    if (existing.RootElement.TryGetProperty("AiSettings", out JsonElement aiSection))
                    {
                        if (aiSection.TryGetProperty("Provider", out JsonElement providerValue) &&
                            !string.IsNullOrWhiteSpace(providerValue.GetString()))
                        {
                            provider = providerValue.GetString()!.Trim();
                        }

                        if (aiSection.TryGetProperty("Model", out JsonElement modelValue) &&
                            !string.IsNullOrWhiteSpace(modelValue.GetString()))
                        {
                            model = modelValue.GetString()!.Trim();
                        }
                    }
                }
            }

            var configObject = new
            {
                ConnectionStrings = new
                {
                    DefaultConnection = defaultConnection
                },
                AiSettings = new
                {
                    Provider = provider,
                    ApiKey = apiKey.Trim(),
                    Model = model
                }
            };

            string json = JsonSerializer.Serialize(configObject, new JsonSerializerOptions { WriteIndented = true });
            string basePath = Path.Combine(AppContext.BaseDirectory, ConfigFileName);
            File.WriteAllText(basePath, json);

            string? locatedPath = FindConfigFilePath();
            if (locatedPath != null && !string.Equals(Path.GetFullPath(locatedPath), Path.GetFullPath(basePath), StringComparison.OrdinalIgnoreCase))
            {
                File.WriteAllText(locatedPath, json);
            }

            DirectoryInfo? directory = new DirectoryInfo(AppContext.BaseDirectory);
            for (int i = 0; i < 4 && directory?.Parent != null; i++)
            {
                directory = directory.Parent;
                string parentCandidate = Path.Combine(directory.FullName, ConfigFileName);
                if (File.Exists(parentCandidate) &&
                    !string.Equals(Path.GetFullPath(parentCandidate), Path.GetFullPath(basePath), StringComparison.OrdinalIgnoreCase))
                {
                    File.WriteAllText(parentCandidate, json);
                }
            }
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
