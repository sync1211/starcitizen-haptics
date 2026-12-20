using OWOGame;
using System;
using System.Collections.Generic;
using System.Text;

namespace sc_haptics.Classes.Haptics.Sensations
{
    public static class SensationsOWO
    {
        public static Dictionary<string, Sensation> Sensations = new()
        {
            // Evironmental pressure -> Crush sensation
            {
                SensationNames.Pressure,
                SensationsFactory.Create(70, 0.3f, 100)
                    .WithMuscles(Muscle.Pectoral_L, Muscle.Pectoral_R, Muscle.Dorsal_L, Muscle.Dorsal_R, Muscle.Lumbar_L, Muscle.Lumbar_R)
            },

            // High Heart rate(110 - 165)->Pulse sensation
            {
                SensationNames.Heartbeat,
                Sensation.Parse("23~Heartbeat~100,1,65,0,0,2,Contraction|1%100&100,2,65,0,100,0,Dilation|1%100&100,5,0,0,0,0,Delay|0%100~health-0~")
            },

            // Suffocation(Oxygen = 0) -> Breathing sensation
            {
                SensationNames.Suffocate,
                Sensation.Parse("26~Suffocate~40,3,50,300,0,0,BreatheIn|1%100,0%100&40,3,50,0,300,0,BreatheOut|0%100,1%100~environment-1~")
            },

            // Radiation -> Fuzzy electric sensation
            {
                SensationNames.Radiation,
                SensationsFactory.Create(35, 0.3f, 10)
                    .WithMuscles(Muscle.All)
            },

            // Death -> Wave-like sensation
            {
                SensationNames.Death,
                SensationsFactory.Create(20, 0.1f, 100)
                    .WithMuscles(Muscle.Pectoral_L, Muscle.Pectoral_R, Muscle.Dorsal_L, Muscle.Dorsal_R)
            },

            // Downed -> tingling sensation
            {
                SensationNames.Downed,
                SensationsFactory.Create(20, 0.3f, 3)
                    .WithMuscles(Muscle.All)
            },

            // Boost -> Shaking sensation(gets more rough when boost is critical)
            {
                SensationNames.Boost,
                SensationsFactory.Create(32, 0.3f, 25)
                    .WithMuscles(Muscle.Lumbar_L, Muscle.Lumbar_R)
            },
            {
                SensationNames.BoostCritical,
                SensationsFactory.Create(35, 0.3f, 40)
                    .WithMuscles(Muscle.Back)
            },

            // G-Force(>Max) -> Pressure sensation on chest
            {
                SensationNames.GForce,
                SensationsFactory.Create(100, 0.1f, 50)
                .WithMuscles(Muscle.Pectoral_L, Muscle.Pectoral_R, Muscle.Abdominal_L, Muscle.Abdominal_R)
            },

            // Heal -> Stock healing sensation
            {
                SensationNames.Healing,
                SensationsFactory.Create(50, 0.4f, 40, 0.3f, 0.1f)
                    .WithMuscles(Muscle.All)
            },

            // Quantum Acceleration/Deceleration/Traveling -> Shifting/soft rumbling sensation
            { SensationNames.QuantumStart, SensationsFactory.Create(0, 0f, 0) }, //TODO: Create sensation
            { SensationNames.QuantumLoop, SensationsFactory.Create(0, 0f, 0) }, //TODO: Create sensation
            { SensationNames.QuantumStop, SensationsFactory.Create(0, 0f, 0) }

            // Ship Weapon Fire (force-feedback) -> Light kick sensation? (Depends on the weapon?)
            //TODO: Implement me!
        };
    }
}
