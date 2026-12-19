using OWOGame;
using sc_haptics.Classes.Sensations.Sensations;

namespace sc_haptics.Classes.Sensations
{
    internal static class PlayerSensations
    {
        // Evironmental pressure -> Crush sensation
        public const string SENSATION_PRESSURE = "Pressure";
        public static MultiSensation PressureSensation = new(SensationsFactory.Create(70, 0.3f, 100)
            .WithMuscles(Muscle.Pectoral_L, Muscle.Pectoral_R, Muscle.Dorsal_L, Muscle.Dorsal_R, Muscle.Lumbar_L, Muscle.Lumbar_R),
            "pressure",
            100
        );
        
        // High Heart rate(110 - 165)->Pulse sensation
        public const string SENSATION_HEARTBEAT = "Heartbeat";
        public static MultiSensation HeartbeatSensation = new(
            Sensation.Parse("23~Heartbeat~100,1,65,0,0,2,Contraction|1%100&100,2,65,0,100,0,Dilation|1%100&100,5,0,0,0,0,Delay|0%100~health-0~"),
            "heartbeat",
            500
        );

        // Suffocation(Oxygen = 0) -> Breathing sensation
        public const string SENSATION_SUFFOCATE = "Suffocate";
        public static MultiSensation SuffocationSensation = new(
            Sensation.Parse("26~Suffocate~40,3,50,300,0,0,BreatheIn|1%100,0%100&40,3,50,0,300,0,BreatheOut|0%100,1%100~environment-1~"),
            "suffocate",
            500
        );

        // Radiation -> Fuzzy electric sensation
        public const string SENSATION_RADIATION = "Radiation";
        public static MultiSensation RadiationSensation = new(SensationsFactory.Create(35, 0.3f, 10)
            .WithMuscles(Muscle.All),
            "radiation",
            100
        );

        // Death -> Wave-like sensation
        public const string SENSATION_DEATH = "Death";
        public static MultiSensation DeathSensation = new(SensationsFactory.Create(20, 0.1f, 100)
            .WithMuscles(Muscle.Pectoral_L, Muscle.Pectoral_R, Muscle.Dorsal_L, Muscle.Dorsal_R),
            "death",
            100
        );

        // Downed->tingling sensation
        public const string SENSATION_DOWNED = "Downed";
        public static MultiSensation DownedSensation = new(SensationsFactory.Create(20, 0.3f, 3)
            .WithMuscles(Muscle.All),
            "downed",
            450
        );

        // Boost -> Shaking sensation(gets more rough when boost is critical)
        public const string SENSATION_BOOST = "Boost";
        public static MultiSensation BoostSensation = new(SensationsFactory.Create(32, 0.3f, 25)
            .WithMuscles(Muscle.Lumbar_L, Muscle.Lumbar_R),
            "boost",
            100
        );
        public static MultiSensation BoostCriticalSensation = new(SensationsFactory.Create(35, 0.3f, 40)
            .WithMuscles(Muscle.Back),
            "boost_crit",
            100
        );

        // G-Force(>Max) -> Pressure sensation on chest
        public const string SENSATION_GFORCE = "GForce";
        public static MultiSensation GForceSensation = new(SensationsFactory.Create(100, 0.1f, 50)
            .WithMuscles(Muscle.Pectoral_L, Muscle.Pectoral_R, Muscle.Abdominal_L, Muscle.Abdominal_R),
            "gforce",
            100
        );

        // Heal -> Stock healing sensation
        public const string SENSATION_HEAL = "Heal";
        public static MultiSensation HealSensation = new(SensationsFactory.Create(50, 0.4f, 40, 0.3f, 0.1f)
            .WithMuscles(Muscle.All),
            "heal",
            300
        );

        // Quantum Acceleration/Deceleration/Traveling -> ???
        public const string SENSATION_QUANTUM_START = "Quantum Launch";
        //public static MultiSensation QuantumStartSensation = new(); //TODO: Implement me!
        public const string SENSATION_QUANTUM_STOP = "Quantum Exit";
        //public static MultiSensation QuantumStopSensation = new(); //TODO: Implement me!
        public const string SENSATION_QUANTUM_LOOP = "Quantum Travel";
        //public static MultiSensation QuantumSensation = new(); //TODO: Implement me!

        // Ship Weapon Fire (force-feedback) -> Light kick sensation? (Depends on the weapon?)
        //TODO: Implement me!
    }
}
