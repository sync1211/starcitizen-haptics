namespace sc_haptics.Classes.Models.DataPoints
{
    internal class StringDataPoint: DataPoint
    {
        public readonly string Value;
        
        public StringDataPoint(string name, string value, string? suffix = null, DataPoint[]? subPoints = null): base(name, suffix, subPoints)
        {
            Value = value;       
        }

        public override void Print(string? prefix)
        {
            prefix ??= String.Empty;
            
            Console.ForegroundColor = titleColor;
            Console.Write($"{prefix}{Name}: ");
            
            Console.ForegroundColor = valueColor;
            Console.WriteLine($"{Value}{Suffix}");

            PrintDataPoints(prefix);
        }
    }
}