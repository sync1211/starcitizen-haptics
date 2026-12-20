using OWOGame;
using System;
using System.Collections.Generic;
using System.Text;

namespace sc_haptics.Classes.Haptics.Sensations
{
    public static class SensationNames
    {
        // Evironmental pressure -> Crush sensation
        public const string Pressure = "Pressure";

        // High Heart rate(110 - 165)->Pulse sensation
        public const string Heartbeat = "Heartbeat";

        // Suffocation(Oxygen = 0) -> Breathing sensation
        public const string Suffocate = "Suffocate";

        // Radiation -> Fuzzy electric sensation
        public const string Radiation = "Radiation";

        // Death -> Wave-like sensation
        public const string Death = "Death";

        // Downed->tingling sensation
        public const string Downed = "Downed";

        // Boost -> Rumbling sensation (gets more rough when boost is critical)
        public const string Boost = "Boost";
        public const string BoostCritical = "Boost Critical";

        // G-Force(>Max) -> Pressure sensation on chest
        public const string GForce = "GForce";

        // Heal -> Stock healing sensation
        public const string Healing = "Heal";

        // Quantum Acceleration/Deceleration/Traveling -> Shifting/soft rumbling sensation
        public const string QuantumStart = "Quantum Launch";
        public const string QuantumStop = "Quantum Exit";
        public const string QuantumLoop = "Quantum Travel";

        // Ship Weapon Fire (force-feedback) -> Light kick sensation? (Depends on the weapon?)
        //TODO: Implement me!
    }
}
