using OwoAdvancedSensationBuilder.manager;
using OWOGame;
using sc_haptics.classes.haptics.managers.sensations.Helpers;
using sc_haptics.Classes.Haptics.Managers.Sensations;
using sc_haptics.Classes.Logging;
using sc_haptics.Classes.Sensations.Sensations;
using Serilog;
using System.Text;

namespace sc_haptics.Classes.Sensations.Managers
{
    internal class OWOManager : ISensationManager
    {
        private readonly AdvancedSensationManager manager = AdvancedSensationManager.getInstance();

        public bool IsConnected()
        {
            return OWO.ConnectionState == ConnectionState.Connected;
        }

        public async Task Connect(AppSettings settings)
        {
            string address = settings.OWOAddress ?? await GetOWOAddress();

            if (address == "auto")
            {
                Log.Information("Connecting to OWO (AutoConnect)...");
                await OWO.AutoConnect();
                return;
            }

            Log.Information("Connecting to OWO at {Address}...", address);
            await OWO.Connect(address);
        }

        public void Dispose()
        {
            StopAll();
            OWO.Disconnect();
        }

        private Sensation? GetSensation(string key)
        {
            if (SensationsOWO.Sensations.TryGetValue(key, out Sensation? sensation))
            {
                return sensation;
            }
            return null;
        }

        public bool PlayOrUpdateSensationLoop(string name, float intensity)
        {
            Sensation? baseSensation = GetSensation(name);
            if (baseSensation == null)
            {
                return false;
            }

            Sensation owoSensation = ApplyIntensity(baseSensation, intensity);

            if (manager.getPlayingSensationInstances().ContainsKey(name))
            {
                return UpdateSensation(name, owoSensation);
            }

            AdvancedSensationStreamInstance instance = new(name, owoSensation);
            return manager.play(instance.setLoop(true));
        }

        private bool UpdateSensation(string name, Sensation sensation)
        {
            return manager.updateSensation(sensation, name);
        }

        public bool PlaySensation(string name, float intensity)
        {
            Sensation? baseSensation = GetSensation(name);
            if (baseSensation == null)
            {
                return false;
            }

            return manager.playOnce(ApplyIntensity(baseSensation, intensity));
        }

        public void StopAll()
        {
            manager.stopAll();
        }

        public bool StopSensation(string name)
        {
            return manager.stopSensation(name);
        }


        public static Sensation ApplyIntensity(Sensation sensation, float intensity)
        {
            if (sensation is SensationWithMuscles sensationWithMuscles)
            {
                Muscle[] newMuscles = new Muscle[sensationWithMuscles.muscles.Length];
                for (int i = 0; i < newMuscles.Length; i++)
                {
                    Muscle muscle = sensationWithMuscles.muscles[i];
                    newMuscles[i] = muscle.WithIntensity((int)(muscle.intensity * intensity));
                }

                return sensation.WithMuscles(newMuscles);
            }

            if (sensation is SensationsSequence sequence)
            {
                // Create a new sequence as we are overwriting the sensations within the sequence.
                SensationsSequence newSequence = new();
                for (int i = 0; i < sequence.sensations.Count; i++)
                {
                    Sensation seqSensation = sequence.sensations[i];
                    Sensation sensationWithIntensity = ApplyIntensity(seqSensation, intensity);
                    newSequence.Append(sensationWithIntensity);
                }

                return newSequence.WithPriority(sequence.Priority);
            }

            // If all else fails; Apply intensity via multiplier
            Multiplier intensityPercent = (Multiplier)(int)(intensity * 100);
            return sensation.MultiplyIntensityBy(intensityPercent);
        }
        private async static ValueTask<string> FindOWOApp()
        {
            // Scan for devices until we find at least one
            Log.Information("Searching for OWO Apps...");
            while (OWO.DiscoveredApps.Length == 0)
            {
                OWO.StartScan();
                await Task.Delay(1000);
            }

            // Print apps
            string[] apps = OWO.DiscoveredApps;
            StringBuilder discoveredApps = new();
            for (int i = 0; i < apps.Length; i++)
            {
                discoveredApps.AppendLine($"{i + 1}. {apps[i]}");
            }
            Log.Information("Discovered apps: {NewLine}{Apps}", Environment.NewLine, discoveredApps);

            // Selection
            int selectedIndex = 1;
            Console.WriteLine("Please choose which app to connect to [default: 1]: ");
            while (true)
            {
                string? input = Console.ReadLine();

                // Empty -> Default
                if (String.IsNullOrEmpty(input))
                {
                    break;
                }

                // Not a number
                if (!int.TryParse(input, out int index))
                {
                    NonLoggerPrints.PrintError($"'{input}' is not a valid number!");
                    continue;
                }

                // < 0
                if (index < 1)
                {
                    NonLoggerPrints.PrintError("Please enter a number larger than 0!");
                    continue;
                }

                // Too large
                if (index >= apps.Length + 1)
                {
                    NonLoggerPrints.PrintError($"Please enter a number below {apps.Length + 1}");
                    continue;
                }

                selectedIndex = index;
                break;
            }

            return apps[selectedIndex - 1];
        }
        private async static ValueTask<string> GetOWOAddress()
        {
            Console.WriteLine("Please enter an IP-Address or press ENTER to search for OWO devices:");
            string? address = Console.ReadLine();

            if (String.IsNullOrEmpty(address) || String.IsNullOrWhiteSpace(address))
            {
                return await FindOWOApp();
            }

            return address;
        }

        public string[] GetPlayingSensations()
        {
            Dictionary<string, AdvancedSensationStreamInstance> sensations = manager.getPlayingSensationInstances();
            return [.. sensations.Keys];
        }
    }
}
