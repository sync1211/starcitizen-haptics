using OWOGame;
using sc_haptics.classes.haptics.managers.sensations.Helpers;
using System;
using System.Collections.Generic;
using System.Text;

namespace sc_haptics.Classes.Haptics.Managers.Sensations
{
    public static class SensationsBHaptics
    {
        public static Dictionary<string, bHapticsSensation> Sensations = new()
        {
            // Evironmental pressure -> Crush sensation
            {  SensationNames.Pressure, new("pressure", 100) },

            // High Heart rate(110 - 165)->Pulse sensation
            { SensationNames.Heartbeat , new("heartbeat", 500) },

            // Suffocation(Oxygen = 0) -> Breathing sensation
            { SensationNames.Suffocate, new("suffocate", 500) },

            // Radiation -> Fuzzy electric sensation
            { SensationNames.Radiation, new("radiation", 100) },

            // Death -> Wave-like sensation
            { SensationNames.Death, new("death", 100) },

            // Downed->tingling sensation
            { SensationNames.Downed, new("downed", 450) },

            // Boost -> Shaking sensation(gets more rough when boost is critical)
            { SensationNames.Boost, new("boost", 100) },
            { SensationNames.BoostCritical, new("boost_crit", 100) },

            // G-Force(>Max) -> Pressure sensation on chest
            { SensationNames.GForce, new("gforce", 100) },

            // Heal -> Stock healing sensation
            { SensationNames.Healing , new ("heal", 300) },

            // Quantum Acceleration/Deceleration/Traveling -> ???
            { SensationNames.QuantumStart, new("quantum_start", 999999) }, //TODO: Create effect!
            { SensationNames.QuantumLoop, new("quantum_loop", 100) }, //TODO: Create effect!
            { SensationNames.QuantumStop, new("quantum_stop", 999999) }, //TODO: Create effect!

            // Ship Weapon Fire (force-feedback) -> Light kick sensation? (Depends on the weapon?)
        };
    }
}
