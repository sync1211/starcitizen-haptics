using Microsoft.Extensions.Logging;
using Serilog;
using Serilog.Configuration;
using Serilog.Core;
using Serilog.Events;
using Serilog.Formatting;
using Serilog.Formatting.Display;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Text;

namespace sc_haptics.Classes.Logging
{
    public struct CollectionMessage
    {
        public readonly string Content;
        public readonly LogEventLevel Level;

        public CollectionMessage(string content, LogEventLevel level)
        {
            Content = content;
            Level = level;
        }
    }

    public static class CollectionSinkExtensions
    {
        public static LoggerConfiguration CollectionSink(
        this LoggerSinkConfiguration sinkConfiguration,
        ObservableCollection<CollectionMessage> messageCollection,
        LogEventLevel restrictedToMinimumLevel = LevelAlias.Minimum,
        IFormatProvider? formatProvider = null,
        LoggingLevelSwitch? levelSwitch = null
        )
        {
            return sinkConfiguration.Sink(new CollectionSink(formatProvider, messageCollection));
        }
    }

    public class CollectionSink : ILogEventSink
    {

        private readonly IFormatProvider? _formatProvider;
        private readonly ObservableCollection<CollectionMessage> collection;

        public CollectionSink(IFormatProvider? formatProvider, ObservableCollection<CollectionMessage> buffer)
        {
            _formatProvider = formatProvider;
            this.collection = buffer;
        }

        public void Emit(LogEvent logEvent)
        {
            //TODO: Limit the size of the collection by removing older messages
            collection.Add(new CollectionMessage(FormatEvent(logEvent), logEvent.Level));
        }

        private string FormatEvent(LogEvent logEvent)
        {
            string message = logEvent.MessageTemplate.Text;
            foreach (KeyValuePair<string, LogEventPropertyValue> prop in logEvent.Properties)
            {
                string value = prop.Value.ToString();
                if (value.StartsWith("\""))
                {
                    value = value.Substring(1, value.Length - 2);
                }
                message = message.Replace($"{{{prop.Key}}}", value);
            }

            message = message.TrimEnd('\r').TrimEnd('\n').TrimEnd();

            return $"[{logEvent.Level}] {message}";
        }
    }
}
