namespace sc_haptics.Classes.Models.DataPoints
{
    internal class StringDataPoint: DataPoint
    {
        public readonly string Value;
        
        public StringDataPoint(
            string name,
            string value,
            string? suffix = null,
            DataPoint[]? subPoints = null,
            ConsoleColor? titleColor = null,
            ConsoleColor? valueColor = null
        ): base(name, suffix, subPoints, titleColor, valueColor)
        {
            Value = value;       
        }

        public override void Print(string? prefix)
        {
            prefix ??= String.Empty;
            
            Console.ForegroundColor = TitleColor;
            Console.Write($"{prefix}{Name}: ");

            Console.ForegroundColor = ValueColor;
            Console.WriteLine($"{Value}{Suffix}");

            PrintDataPoints(prefix);
        }
    }
}