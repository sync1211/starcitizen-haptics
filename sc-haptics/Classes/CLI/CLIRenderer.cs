using sc_haptics.Classes.Logging;
using sc_haptics.Classes.Models.DataPoints;
using sc_haptics.Classes.Sensations.Managers;
using Serilog.Events;
using System.Collections.ObjectModel;
using System.Collections.Specialized;

namespace sc_haptics.Classes.CLI
{
    internal class CLIRenderer: IDisposable
    {

        private const char HSEPARATOR_CHAR = '-';
        private const char VSEPARATOR_CHAR = '|';
        private ConsoleColor AccentColor = ConsoleColor.Green;

        private const int MIN_WIDTH = 70; // Minimum width for split layout

        private readonly ObservableCollection<CollectionMessage> logMessages;
        private PlayerData? player;
        private ISensationManager? sensationManager;

        // Speedup
        private int lastRenderLogLeft = 0;
        private int lastRenderLogTop = 0;

        public CLIRenderer(ObservableCollection<CollectionMessage> logMessages)
        {
            this.logMessages = logMessages;
            this.logMessages.CollectionChanged += LogMessagesChanged;
        }

        private void LogMessagesChanged(object? sender, NotifyCollectionChangedEventArgs args)
        {
            // Render(); //TODO: Redraw only the log part to save resources!
            
            int logHeight = (Console.BufferHeight - 2) - lastRenderLogTop; 
            
            Console.SetCursorPosition(lastRenderLogLeft, lastRenderLogTop);
            string emptyLine = String.Empty;

            // Clear log area
            for (int i = 0; i < Console.BufferWidth; i++)
            {
                emptyLine += ' ';
            }

            for (int i = 0; i < logHeight; i++)
            {
                Console.WriteLine(emptyLine);
            }
            PrintLog(lastRenderLogLeft, lastRenderLogTop, (Console.BufferHeight - 2) - lastRenderLogTop, Console.BufferWidth);
        }

        public void AddPlayer(PlayerData playerData)
        {
            player = playerData;
            Render();
        }

        public void AddSensationManager(ISensationManager manager)
        {
            sensationManager = manager;

            Render();
        }

        public void SetAccentColor(ConsoleColor color)
        {
            AccentColor = color;
            Render();
        }

        public void Render()
        {
            // Load data before clearing the screen to reduce delays while drawing the UI
            DataPoint[]? playerData = player?.AsDataPoints();
            string[]? sensations = sensationManager?.GetPlayingSensations();

            int width = Console.BufferWidth;
            int height = Console.BufferHeight;

            // Dynamically change the layout to be stacked or next to each other, depending on the width of the console
            /*
                    _____________________          ____________
                   | Player | Sensations |        |   Player   |
                   |________|____________|  --\   |____________|
                   |       Logging       |  --/   | Sensations |
                   |_____________________|        |____________|
                                                  |  Logging   |
                                                  |____________|
            */
            bool stackLayout = Console.BufferWidth < MIN_WIDTH;

            Console.Clear();
            Console.SetCursorPosition(0, 0);

            // Titlebar
            PrintTitlebar();

            if (stackLayout)
            {
                /*
                    =====| Stack layout |=====
                */
                if (player != null)
                {
                    PrintPlayerInfo(0, 1, width, height, playerData);
                    PrintHorizontalSeparator(0, Console.CursorTop, width, AccentColor);
                }

                if (sensationManager != null)
                {
                    PrintSensationList(Console.CursorLeft, Console.CursorTop, width, height - Console.CursorTop, sensations);
                    PrintHorizontalSeparator(0, Console.CursorTop + 1, width, AccentColor);
                }

                lastRenderLogTop = Console.CursorTop;
                lastRenderLogLeft = Console.CursorLeft;

                PrintLog(Console.CursorLeft, Console.CursorTop, height - (Console.CursorTop - 2), width);
            }
            else
            {
                /*
                    =====| Split layout |=====
                */
                if (player != null)
                {
                    PrintPlayerInfo(0, 1, width, height, playerData);
                }

                //TODO: Get player info width!!!
                int playerInfoWidth = 38;
                int separatorLeft = Math.Max(playerInfoWidth, width / 2);

                if (sensationManager != null)
                {
                    int cursorTop = Console.CursorTop;
                    PrintVerticalSeparator(separatorLeft, 1, cursorTop - 1, AccentColor);
                    PrintSensationList(separatorLeft + 2, 1, width - separatorLeft, cursorTop, sensations);

                    PrintHorizontalSeparator(0, cursorTop, width, AccentColor);
                }

                lastRenderLogTop = Console.CursorTop;
                lastRenderLogLeft = Console.CursorLeft;

                PrintLog(Console.CursorLeft, Console.CursorTop, (height - 1) - Console.CursorTop, width);
            }

            ////DEBUG: Console height for measurements
            //Console.SetCursorPosition(0, 0);
            //Console.Write($"{Console.BufferWidth} {Console.BufferHeight}");
        }

        private void PrintTitlebar()
        {
            string title = "Star Citizen Haptics";
            float paddingLength = (Console.BufferWidth - title.Length) / 2f;
            int paddingL = (int) Math.Floor(paddingLength);
            int paddingR = (int) Math.Ceiling(paddingLength);

            string padL = String.Empty;
            string padR = String.Empty;
            for (int i = 0; i < paddingL; i++) { padL += ' '; }
            for (int i = 0; i < paddingR; i++) { padR += ' '; }

            ConsoleColor bgColor = Console.BackgroundColor;
            ConsoleColor fgColor = Console.ForegroundColor;

            Console.BackgroundColor = AccentColor;
            Console.ForegroundColor = ConsoleColor.Black;

            Console.WriteLine($"{padL}Star Citizen Haptics{padR}");

            Console.BackgroundColor = bgColor;
            Console.ForegroundColor = fgColor;
        }


        private static void PrintHorizontalSeparator(int left, int top, int? width = null, ConsoleColor? color = null)
        {
            ConsoleColor currentFgColor = Console.ForegroundColor;
            color ??= currentFgColor;

            width ??= Console.BufferWidth;

            string separatorString = String.Empty;
            for (int i = 0; i < width; i++)
            {
                separatorString += HSEPARATOR_CHAR;
            }

            Console.ForegroundColor = color.Value;

            Console.SetCursorPosition(left, top);
            Console.WriteLine(separatorString);

            Console.ForegroundColor = currentFgColor;
        }

        private static void PrintVerticalSeparator(int left, int top, int? height = null, ConsoleColor? color = null)
        {
            ConsoleColor currentFgColor = Console.ForegroundColor;
            color ??= currentFgColor;

            height ??= Console.BufferHeight;

            Console.ForegroundColor = color.Value;
            for (int i = 0; i < height; i++)
            {
                Console.SetCursorPosition(left, top + i);
                Console.Write(VSEPARATOR_CHAR);
            }

            Console.ForegroundColor = currentFgColor;
        }

        private void PrintPlayerInfo(int left, int top, int maxWidth, int maxHeight, DataPoint[]? playerData = null)
        {
            if (player == null)
            {
                return;
            }

            Console.SetCursorPosition(left, top);
            //TODO: Limit width

            ConsoleColor fgColorOrig = Console.ForegroundColor;

            playerData ??= player.AsDataPoints(); // Only loaded if not already passed via argument

            for (int i = 0; i < playerData.Length; i++)
            {
                Console.SetCursorPosition(left, Console.CursorTop);
                playerData[i].Print(String.Empty); //TODO: Pass left and top arguments
            }

            Console.ForegroundColor = fgColorOrig;
        }

        private void PrintLog(int left, int top, int maxHeight, int maxWidth)
        {
            ConsoleColor fgColorBefore = Console.ForegroundColor;

            // Check how many messages will fit on screen
            //NOTE: I was already told once not to write unnecessarily complex
            //      linebreak calculation code.
            //      Too bad this is my project! >:D
            //      
            //      We first collect as many messagesas possible, reading in reverse
            //      order, until we run out of lines to print on.
            //      Then we print each message to the terminal. Since `messages` is
            //      reversed, we have to go through it in reverse order again.

            List<CollectionMessage> messages = new();
            int heightLeft = maxHeight;
            for (int i = logMessages.Count - 1; i >= 0; i--)
            {
                CollectionMessage message = logMessages[i];

                int lineHeight = (int)Math.Ceiling((float) message.Content.Length / (float) maxWidth)
                    + message.Content.Count('\n');

                heightLeft -= lineHeight;

                if (heightLeft <= 0)
                {
                    // This can cause the last line to be too long for the console
                    // That's ok, because the last line gets cut off automatically
                    // Not ideal, but ok.
                    break;
                }

                messages.Add(message);
            }

            // Print log messages to console
            Console.SetCursorPosition(left, top);
            for (int i = messages.Count - 1; i >= 0; i--)
            {
                CollectionMessage message = messages[i];
                string content = message.Content;

                // Make sure the last message is only one line/row
                if ((i == 0) && (content.Length > Console.BufferWidth))
                {
                    content = string.Concat(content[..(Console.BufferWidth - 3)], "...");
                }

                // Colorize messages
                Console.ForegroundColor = message.Level switch
                {
                    LogEventLevel.Debug or LogEventLevel.Verbose => ConsoleColor.Gray,
                    LogEventLevel.Warning => ConsoleColor.Yellow,
                    LogEventLevel.Error => ConsoleColor.Red,
                    LogEventLevel.Fatal => ConsoleColor.Blue,
                    LogEventLevel.Information => ConsoleColor.White,
                    _ => fgColorBefore,
                };

                // Print message to console
                Console.SetCursorPosition(left, Console.CursorTop);
                Console.WriteLine(content);

            }

            // Reset color
            Console.ForegroundColor = fgColorBefore;
        }

        private void PrintSensationList(int left, int top, int maxWidth, int maxHeight, string[]? sensations = null)
        {
            if (sensationManager == null)
            {
                return;
            }

            sensations ??= sensationManager.GetPlayingSensations();

            Console.SetCursorPosition(left, top);

            Console.Write("Active effects:");
            for (int i = 0; i < Math.Min(sensations.Length, maxHeight - 1); i++)
            {
                string sensationString = $"* {sensations[i]}";
                if (sensationString.Length > maxWidth)
                {
                    sensationString = string.Concat(sensationString.Substring(0, maxWidth - 3), "...");
                }

                Console.SetCursorPosition(left, (top + 1) + i);
                Console.Write(sensationString);
            }
        }

        public void Dispose()
        {
            this.logMessages.CollectionChanged -= LogMessagesChanged;
        }
    }
}
