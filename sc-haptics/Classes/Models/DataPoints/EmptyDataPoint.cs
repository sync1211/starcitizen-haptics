namespace sc_haptics.Classes.Models.DataPoints
{
    internal class EmptyDataPoint: DataPoint
    {

        public EmptyDataPoint(string text, DataPoint[]? subPoints = null): base(text, String.Empty, subPoints) {}

        public override void Print(string? prefix)
        {
            prefix ??= String.Empty;

            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine($"{prefix}{Name}");

            PrintDataPoints(prefix);
        }
    }
}