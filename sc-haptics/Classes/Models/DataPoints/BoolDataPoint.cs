namespace sc_haptics.Classes.Models.DataPoints
{
    internal class BoolDataPoint: DataPoint
    {
        public readonly bool Value;

        public BoolDataPoint(string name, bool value, string? suffix = null, DataPoint[]? subPoints = null): base(name, suffix, subPoints)
        {
            Value = value;
        }

        public override void Print(string? prefix)
        {
            prefix ??= String.Empty;

            Console.ForegroundColor = titleColor;
            Console.Write($"{prefix}{Name}: ");
            
            if (Value)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write($"Active");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write($"Inactive");
            }
            Console.ForegroundColor = valueColor;
            Console.WriteLine(Suffix);

            PrintDataPoints(prefix);
        }
    }
}