using System;
using System.Collections.Generic;
using System.Text;

namespace sc_haptics.Classes.Logging
{
    internal class NonLoggerPrints
    {
        public static void PrintError(string message)
        {
            ConsoleColor fgColor = Console.ForegroundColor;
            Console.ForegroundColor = ConsoleColor.Red;

            Console.WriteLine($"[Error] {message}");

            Console.ForegroundColor = fgColor;
        }
    }
}
