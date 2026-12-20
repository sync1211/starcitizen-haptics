using sc_haptics.Classes.Sensations.Sensations;

namespace sc_haptics.Classes.Sensations.Managers
{
    internal interface ISensationManager : IDisposable
    {

        public abstract bool IsConnected();

        public abstract Task Connect(AppSettings settings);
        public abstract bool PlaySensation(string name, float intensity = 1);
        public abstract bool PlayOrUpdateSensationLoop(string name, float intensity);
        public abstract string[] GetPlayingSensations();
        public abstract bool StopSensation(string name);
        public abstract void StopAll();
    }
}
