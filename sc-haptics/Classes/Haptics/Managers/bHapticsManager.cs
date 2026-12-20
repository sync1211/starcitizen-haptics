using sc_haptics.classes.haptics.managers.sensations.Helpers;
using sc_haptics.Classes.Haptics.Managers.Sensations;
using sc_haptics.Classes.Sensations.Managers;
using Serilog;
using System.Runtime.InteropServices;
using tact_csharp2;

namespace sc_haptics.Classes.Sensations.Sensations.Managers
{
    internal class bHapticsManager : ISensationManager
    {
        private readonly Random random = new();
        private const string SDK_KEY = "2zLGj0D8PKtu6NFuoKcp";
        private const string APP_ID = "6b0de15632fc1d88fe353583"; //NOTE: NOT deployment ID!!!

        private readonly Dictionary<string, int> requestIDMappings = new();

        public bHapticsManager()
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            {
                throw new PlatformNotSupportedException("The bHaptics SDK is not yet available for Linux!");
            }
        }

        public async Task Connect(AppSettings settings)
        {
            Log.Information("Connecting to bHaptics...");
            Log.Warning("bHaptics is still experimental. You might encounter some bugs...");
            bool connectionResult = BhapticsSDK2Wrapper.registryAndInit(SDK_KEY, APP_ID, "");
            Log.Information("Connection result: {Result}", connectionResult);

            // Wait until the state shows as connected
            //NOTE: This is awful, but apparently necessary
            int i = 10;
            while (!IsConnected())
            {

                await Task.Delay(100);
                i--;

                if (i == 0)
                {
                    Log.Error("Connection to bHaptics failed!");
                    return;
                }
            }
        }


        public void Dispose()
        {
            StopAll();
            //BhapticsSDK2Wrapper.bHapticsShutdown();
        }

        public string[] GetPlayingSensations()
        {
            List<string> activeSensations = [];
            foreach (var kvp in requestIDMappings)
            {
                if (BhapticsSDK2Wrapper.isPlayingByRequestId(kvp.Value))
                {
                    activeSensations.Add(kvp.Key);
                }
            }
            return activeSensations.ToArray();
        }

        public bool IsConnected()
        {
            return BhapticsSDK2Wrapper.isbHapticsConnected(0);
        }

        private bHapticsSensation? GetSensation(string key)
        {
            if (SensationsBHaptics.Sensations.TryGetValue(key, out bHapticsSensation sensation))
            {
                return sensation;
            }
            return null;
        }

        public bool PlayOrUpdateSensationLoop(string name, float intensity)
        {
            bHapticsSensation? sensation = GetSensation(name);
            if (sensation == null)
            {
                return false;
            }

            int requestId = requestIDMappings.GetValueOrDefault(name);
            if (!BhapticsSDK2Wrapper.isPlayingByRequestId(requestId))
            {
                requestId = 0;
            }

            if (requestId == 0)
            {
                requestId = random.Next();
            }

            requestId = BhapticsSDK2Wrapper.playLoop(sensation.Value.Name, requestId, intensity, sensation.Value.Duration, 0, 0, 0, int.MaxValue);
            if (requestId == 0)
            {
                return false;
            }

            requestIDMappings[name] = requestId;
            return true;
        }

        public bool PlaySensation(string name, float intensity = 1)
        {
            bHapticsSensation? sensation = GetSensation(name);
            if (sensation == null)
            {
                return false;
            }

            int requestId = requestIDMappings.GetValueOrDefault(name);
            if (requestId != 0)
            {
                StopSensationByRequestId(requestId);
            }

            //TODO: Better way of getting the duration
            requestId = BhapticsSDK2Wrapper.playParam(sensation.Value.Name, requestId, intensity, sensation.Value.Duration / 100, 0, 0);
            if (requestId == 0)
            {
                return false;
            }

            requestIDMappings[name] = requestId;

            return true; //TODO: Check if successful
        }

        public void StopAll()
        {
            BhapticsSDK2Wrapper.stopAll();
            requestIDMappings.Clear();
        }

        public bool StopSensation(string name)
        {
            int requestId = requestIDMappings.GetValueOrDefault(name);
            if (requestId == 0)
            {
                return false;
            }

            return StopSensationByRequestId(requestId);
        }

        public static bool StopSensationByRequestId(int requestId)
        {
            return BhapticsSDK2Wrapper.stop(requestId);
        }
    }
}
