namespace sc_haptics.Classes.Models.DataPoints
{
    internal abstract class DataPoint
    {
        protected readonly ConsoleColor TitleColor;
        protected readonly ConsoleColor ValueColor;
        public readonly string Name;
        public readonly string Suffix;
        public readonly DataPoint[] DataPoints;

        public DataPoint(
            string name,
            string? suffix = null,
            DataPoint[]? dataPoints = null,
            ConsoleColor? titleColor = null,
            ConsoleColor? valueColor = null
        )
        {
            Name = name;
            Suffix = suffix ?? String.Empty;
            DataPoints = dataPoints ?? [];

            TitleColor = titleColor ?? ConsoleColor.Gray;
            ValueColor = valueColor ?? ConsoleColor.White;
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