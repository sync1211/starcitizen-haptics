using System;
using System.Collections.Generic;
using System.Text;

namespace sc_haptics.Classes.CLI
{
    internal static class CLIThemes
    {
        public static readonly Dictionary<string, ConsoleColor> Themes = new()
        {
            //TODO: Match the manufacturers received via telemetry
            { "Default", ConsoleColor.Green },
            { "Aegis", ConsoleColor.White },
            { "Aegis Dynamics", ConsoleColor.White },
            { "Anvil", ConsoleColor.Cyan },
            { "Argo", ConsoleColor.Yellow },
            { "Banu", ConsoleColor.DarkGreen },
            { "Crusader", ConsoleColor.DarkCyan },
            { "Drake", ConsoleColor.DarkYellow },
            { "Esperia", ConsoleColor.DarkRed },
            { "Gatac", ConsoleColor.DarkMagenta },
            { "Grey", ConsoleColor.Gray },
            { "Kruger", ConsoleColor.DarkGray },
            { "RSI", ConsoleColor.Blue },
            { "Mirai", ConsoleColor.DarkCyan }
        };
    }
}
