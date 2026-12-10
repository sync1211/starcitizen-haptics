namespace sc_haptics.Classes.Models.DataPoints
{
    internal abstract class DataPoint
    {
        protected const ConsoleColor titleColor = ConsoleColor.Gray;
        protected const ConsoleColor valueColor = ConsoleColor.White;
        public readonly string Name;
        public readonly string Suffix;
        public readonly DataPoint[] DataPoints;

        public DataPoint(string name, string? suffix = null, DataPoint[]? dataPoints = null)
        {
            Name = name;
            Suffix = suffix ?? String.Empty;
            DataPoints = dataPoints ?? [];
        }

        public abstract void Print(string? prefix);

        protected void PrintDataPoints(string? prefix)
        {
            prefix ??= String.Empty;
            for (int i = 0; i < DataPoints.Length; i++)
            {
                DataPoints[i].Print($"{prefix}    ");
            }
        }
    }
}