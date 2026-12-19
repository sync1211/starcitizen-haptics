namespace sc_haptics.Classes.Models.DataPoints
{
     internal class PlayerStateDataPoint: DataPoint
    {
        public readonly PlayerState Value;

        public PlayerStateDataPoint(string name, PlayerState value, string? suffix = null, DataPoint[]? subPoints = null): base(name, suffix, subPoints)
        {
            Value = value;
        }

        public override void Print(string? prefix)
        {
            prefix ??= String.Empty;

            Console.ForegroundColor = TitleColor;
            Console.Write($"{prefix}{Name}: ");

            Console.ForegroundColor = Value switch
            {
                PlayerState.Alive => ConsoleColor.Green,
                PlayerState.Dead => ConsoleColor.Red,
                PlayerState.Downed => ConsoleColor.Yellow,
                _ => ConsoleColor.DarkRed,
            };
            Console.Write(Value.ToString());

            // Dave told me to include a reference to The Expanse
            if (Value == PlayerState.Other && DateTime.UtcNow.Minute == 24)
            {
                Console.ForegroundColor = ConsoleColor.DarkBlue;
                Console.Write(" (Protomolecule detected!)");
            }

            Console.ForegroundColor = ValueColor;
            Console.WriteLine(Suffix);

            PrintDataPoints(prefix);
        }
    }
}