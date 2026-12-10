using OWOGame;

namespace sc_haptics.Classes.Sensations.Sensations
{
    /// <summary>
    /// Container representing a sensation for both bHaptics and OWOSkin
    /// </summary>
    internal struct MultiSensation
    {
        public readonly Sensation OWOSensation;
        public readonly string bHapticsSensationKey;
        public readonly int bHapticsDurationMillis;

        public MultiSensation(Sensation owo, string bHaptics, int bHapticsDuration)
        {
            OWOSensation = owo;
            bHapticsSensationKey = bHaptics;
            bHapticsDurationMillis = bHapticsDuration;
        }
    }
}
