using ROBdk97.ScLocalTelemetry.Client;
using ROBdk97.ScLocalTelemetry.Models;
using ROBdk97.ScLocalTelemetry.Setup;
using sc_haptics.Classes;
using sc_haptics.Classes.CLI;
using sc_haptics.Classes.Logging;
using sc_haptics.Classes.Sensations.Managers;
using sc_haptics.Classes.Sensations.Sensations.Managers;
using Serilog;
using System.Collections.ObjectModel;
using System.Runtime.InteropServices;
using System.Text;

namespace sc_haptics {
    internal class Program
    {
        private static string SelectHapticsBackend()
        {
            while (true)
            {
                Console.WriteLine($"Select your haptics backend:{Environment.NewLine}1. bHaptics{Environment.NewLine}2. OWOSkin");
                string? input = Console.ReadLine();
                
                if (String.IsNullOrEmpty(input))
                {
                    NonLoggerPrints.PrintError("Please enter a number or backend name");
                    continue;
                }

                if (input!.Equals("OWO", StringComparison.CurrentCultureIgnoreCase) || input!.Equals("OWOSkin", StringComparison.CurrentCultureIgnoreCase) || input!.Equals("OWO Skin", StringComparison.CurrentCultureIgnoreCase))
                {
                    return AppSettings.BACKEND_OWO;
                }

                if (input!.Equals("bHaptics", StringComparison.CurrentCultureIgnoreCase))
                {
                    return AppSettings.BACKEND_BHAPTICS;
                }

                if (int.TryParse(input, out int result))
                {
                    switch (result)
                    {
                        case 1:
                            return AppSettings.BACKEND_BHAPTICS;
                        case 2:
                            return AppSettings.BACKEND_OWO;
                        default:
                            NonLoggerPrints.PrintError("Please select either 1 or 2!");
                            break;
                    }
                    continue;
                }

                NonLoggerPrints.PrintError($"Invalid selection: '{input}'");
            }
        }

        static async Task Main(string[] _)
        {
            // Logging
            ObservableCollection<CollectionMessage> logBuffer = Logging.SetupLogger();

            // UI
            CLIRenderer ui = new(logBuffer);

            // Load settings
            AppSettings? settings = AppSettings.LoadFromFile();
            if (settings == null)
            {
                Log.Information("Using default settings...");
                settings = new AppSettings();
            }

            // Apply theme
            ConsoleColor themeColor = CLIThemes.Themes["Default"];
            if (CLIThemes.Themes.TryGetValue(settings.UITheme, out ConsoleColor color))
            {
                themeColor = color;
                ui.SetAccentColor(color);
                Log.Information("Theme set to '{Name}'", settings.UITheme);
            }

            // Find Telemetry passphrase (Windows only)
            if (settings.TelemetryPassphrase == null && RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                Log.Warning("No passphrase configured. Attempting to load passphrase from game profile...");
                TelemetryProfileCredential? credential = await TelemetryProfilePassphrase.FindAsync();
                if (credential == null)
                {
                    Log.Error("Could not load passphrase from profile!");
                    return;
                }

                settings.TelemetryPassphrase = credential?.Passphrase.Value;
            }
            //TODO: Prompt for passphrase

            // Telemetry client
            StarCitizenTelemetryOptions telemetryOptions = new()
            {
                Passphrase = settings.TelemetryPassphrase,
                Address = settings.TelemetryUrl
            };
            StarCitizenTelemetryClient client = new(telemetryOptions, logger: null);

            // Select haptics backend
            if (String.IsNullOrEmpty(settings.HapticsBackend))
            {
                settings.HapticsBackend = SelectHapticsBackend();
                Log.Information("Haptics backend set to {Backend}", settings.HapticsBackend);
                settings.SaveToFile();
            }

            // Haptics connection
            ISensationManager manager;
            switch (settings.HapticsBackend)
            {
                case AppSettings.BACKEND_BHAPTICS:
                    manager = new bHapticsManager();
                    break;
                case AppSettings.BACKEND_OWO:
                    manager = new OWOManager();
                    break;
                default:
                    Log.Error("Unknown haptics backend '{Backend}'", settings.HapticsBackend);
                    return;
            }

            Log.Information("Using haptics backend {Backend}", settings.HapticsBackend);
            await manager.Connect(settings);

            if (!manager.IsConnected())
            {
                Log.Warning("Connection to haptics backend failed!");
                return;
            }
            Log.Information("Haptics connected!");
            ui.AddSensationManager(manager);

            // Shutdown logic
            CancellationTokenSource cancellationTokenSource = new();
            Console.CancelKeyPress += (_, e) =>
            {
                e.Cancel = true;
                cancellationTokenSource.Cancel();
                Log.Information("Shutdown requested");
            };
            CancellationToken cancellationToken = cancellationTokenSource.Token;

            // Player data object to keep track of the player's state
            PlayerData player = new(settings, manager);
            ui.AddPlayer(player);

            try
            {
                player.TestHaptics();

                string lastManufacturer = String.Empty;
                Log.Information("Starting main loop...");
                while (!cancellationToken.IsCancellationRequested)
                {

                    IAsyncEnumerable<TelemetryFrame> frames = client.ReadTelemetryWithReconnectAsync(cancellationToken: cancellationToken);
                    await foreach (TelemetryFrame frame in frames)
                    {
                        player.Update(frame);

                        //// Force feedback testing
                        //if (frame.ForceFeedback != null)
                        //{
                        //    ForceFeedbackTelemetry? forceFeedback = frame.ForceFeedback;
                        //    Log.Information($"FORCE-FEEDBACK: Firing: {forceFeedback.Gunfire}; Stick Shaker: {forceFeedback.StickShaker}; Angular: {forceFeedback.Angular}");
                        //}

                        // Refresh UI & Apply ship theme if necessary
                        if (lastManufacturer != player.Vehicle.Manufacturer)
                        {
                            if (settings.UseShipTheme)
                            {
                                if (CLIThemes.Themes.TryGetValue(player.Vehicle.Manufacturer, out ConsoleColor value))
                                {
                                    ui.SetAccentColor(value);
                                }
                                lastManufacturer = player.Vehicle.Manufacturer;
                            }
                            else
                            {
                                ui.SetAccentColor(color);

                                lastManufacturer = player.Vehicle.Manufacturer;
                            }
                        }
                        else
                        {
                            // Only render if not setting the UI color as that already causes a re-render
                            ui.Render();
                        }
                    }
                }
            }
            catch (System.OperationCanceledException) { }
            finally
            {
                Log.Information("Shutting down...");
                cancellationTokenSource.Dispose();
                client.Dispose();

                manager.Dispose();
                Log.Information("Bye!");

                ui.Dispose();
                Log.CloseAndFlush();
            }
        }
    }
}
