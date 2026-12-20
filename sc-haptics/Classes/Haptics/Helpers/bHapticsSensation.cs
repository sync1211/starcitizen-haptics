namespace sc_haptics.Classes.Haptics.Helpers
{
    public struct bHapticsSensation
    {
        public readonly string Name;
        public readonly float Duration;

        public bHapticsSensation(string name, float duration)
        {
            Name = name;
            Duration = duration;
        }
    }
}
