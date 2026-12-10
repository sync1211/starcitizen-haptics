using sc_haptics.Classes.Logging;
using Serilog;
using Serilog.Events;
using System.Collections.ObjectModel;

namespace sc_haptics.Classes.Logging
{
    internal static class Logging
    {
        public static ObservableCollection<CollectionMessage> SetupLogger()
        {
            ObservableCollection<CollectionMessage> logBuffer = new();
            Log.Logger = new LoggerConfiguration()
                .WriteTo.Debug()
                .WriteTo.CollectionSink(logBuffer)
                .CreateLogger();

            Log.Debug("Logging started!");

            return logBuffer;
        }
    }
}
