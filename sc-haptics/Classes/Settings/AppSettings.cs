using ROBdk97.ScLocalTelemetry.Client;
using Serilog;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace sc_haptics.Classes
{
    [JsonSerializable(typeof(AppSettings))]
    public partial class SettingsJsonContext : JsonSerializerContext;

    public class AppSettings
    {
        public const string BACKEND_BHAPTICS = "bHaptics";
        public const string BACKEND_OWO = "OWO";

        public const string FILE_NAME = "./settings.json";

        // Theme
        [JsonInclude]
        public string UITheme = "Default";
        [JsonInclude]
        public bool UseShipTheme;

        // Haptic connection
        [JsonInclude]
        public string? OWOAddress;
        [JsonInclude]
        public string? HapticsBackend;

        // Telemetry connection
        [JsonInclude]
        public Uri TelemetryUrl = StarCitizenTelemetryClient.DefaultAddress;
        [JsonInclude]
        public string? TelemetryPassphrase;


        // Pressure
        [JsonInclude]
        public bool PressureEnabled = true;
        [JsonInclude]
        public float PressureMin = 1.5f;
        [JsonInclude]
        public float PressureMax = 2f;

        // GForce
        [JsonInclude]
        public bool GForceEnabled = true;
        [JsonInclude]
        public float GForceMin = 0.9f;

        // Heart Rate
        [JsonInclude]
        public bool HeartRateEnabled = true;
        [JsonInclude]
        public float HRMin = 110f;
        [JsonInclude]
        public float HRMax = 200f;

        // Oxygen
        [JsonInclude]
        public bool SuffocationEnabled = true;
        [JsonInclude]
        public float OxygenThreshold = 0.1f;

        // Environment Radiation
        [JsonInclude]
        public bool RadiationEnabled = true;
        [JsonInclude]
        public float RadMin = 30;
        [JsonInclude]
        public float RadMax = 100;

        // Death
        [JsonInclude]
        public bool DeathEnabled = true;

        // Downed
        [JsonInclude]
        public bool DownedEnabled = true;

        // Boost
        [JsonInclude]
        public bool BoostEnabled = true;

        // Heal
        [JsonInclude]
        public bool HealEnabled = true;

        // Quantum
        [JsonInclude]
        public bool QuantumLaunchEnabled = true;
        [JsonInclude]
        public bool QuantumBrakeEnabled = true;
        [JsonInclude]
        public bool QuantumTravelEnabled = true;
        [JsonInclude]
        public float QuantumTravelIntensity = 1f;

        public void SaveToFile()
        {
            string settingsPath = Path.GetFullPath(FILE_NAME);

            using (FileStream fileStream = new(settingsPath, FileMode.Create, FileAccess.Write))
            {
                var options = new JsonWriterOptions { Indented = true };
                using (Utf8JsonWriter writer = new(fileStream, options))
                {
                    JsonSerializer.Serialize(writer, this, SettingsJsonContext.Default.AppSettings);
                    Log.Information("Settings saved to {Path}", settingsPath);
                }
            }
        }

        public static AppSettings? LoadFromFile()
        {
            string settingsPath = Path.GetFullPath(FILE_NAME);

            if (!File.Exists(settingsPath))
            {
                Log.Warning("Could not find settings file at {Path}. Creating file...", settingsPath);

                AppSettings settings = new();
                settings.SaveToFile();

                return settings;
            }

            using (FileStream fileStream = new(settingsPath, FileMode.Open, FileAccess.Read))
            {
                if (fileStream.Length == 0)
                {
                    Log.Error("Failed to settings from {Path}: file is empty!", settingsPath);
                    return null;
                }

                try
                {
                    AppSettings? settings = JsonSerializer.Deserialize(fileStream, SettingsJsonContext.Default.AppSettings);
                    if (settings == null)
                    {
                        Log.Error("Failed to deserialize settings!");
                        return null;
                    }

                    return settings;
                }
                catch (JsonException e)
                {
                    Log.Error(e, "Failed to load settings!");
                    return null;
                }
            }
        }
    }
}
