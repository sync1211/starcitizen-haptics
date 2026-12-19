namespace sc_haptics.Classes.Models.DataPoints
{
    internal class FloatDataPoint: DataPoint
    {
        public readonly float Value;
        public readonly float ValueWarn;
        public readonly float ValueCrit;
        public readonly ThresholdDirection ThDirection;

        public FloatDataPoint(
            string name,
            float value,
            float valueWarn = 0.50f,
            float valueCrit = 0.25f,
            string? suffix = null,
            ThresholdDirection direction = ThresholdDirection.Down,
            DataPoint[]? subPoints = null
        ): base(name, suffix, subPoints)
        {
            Value = value;
            ValueWarn = valueWarn;
            ValueCrit = valueCrit;
            ThDirection = direction;
        }

        public override void Print(string? prefix)
        {
            prefix ??= String.Empty;
            Console.ForegroundColor = TitleColor;
            Console.Write($"{prefix}{Name}: ");
            
            if (ThDirection == ThresholdDirection.Down)
            {
                if (Value <= ValueCrit)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                }
                else if (Value <= ValueWarn)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;    
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                }
            }
            else
            {
                if (Value >= ValueCrit)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                }
                else if (Value >= ValueWarn)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;    
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                }   
            }

            Console.Write($"{Value:0.00}");
            
            Console.ForegroundColor = ValueColor;
            Console.WriteLine(Suffix);

            PrintDataPoints(prefix);
        }
    }
}