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
            
            switch (Value) {
                case PlayerState.Alive:
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write("Alive");
                    break;
                case PlayerState.Dead:
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write("Dead");
                    break;
                case PlayerState.Downed:
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.Write("Downed");
                    break;
                case PlayerState.Other:
                default:
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.Write("Unknown");

                    // Dave told me to include a reference to The Expanse
                    if (DateTime.UtcNow.Minute == 24)
                    {
                        Console.ForegroundColor = ConsoleColor.DarkBlue;
                        Console.Write(" (Protomolecule detected!)");
                    }
                    break;
            }

            Console.ForegroundColor = ValueColor;
            Console.WriteLine(Suffix);

            PrintDataPoints(prefix);
        }
    }
}