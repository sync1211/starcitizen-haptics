using sc_haptics.Classes.Sensations;
using Serilog;
using ROBdk97.ScLocalTelemetry.Models;
using sc_haptics.Classes.Sensations.Managers;
using sc_haptics.Classes.Models.DataPoints;
using sc_haptics.Classes.Sensations.Sensations;


namespace sc_haptics.Classes
{
    internal partial class PlayerData
    {
        private readonly AppSettings settings;
        public string Name { get; private set; } = "<Unknown>";
        public float HeartRate { get; private set; }
        public float Health { get; private set; } = 1;
        public float AmbientRadiation { get; private set; }
        public float Pressure { get; private set; }
        public float Oxygen { get; private set; } = 1;

        public LocomotionState Locomotion { get; private set; }
        public bool IsSeated
        {
            get
            {
                return Locomotion == LocomotionState.Seated;
            }
        }

        public PlayerState State { get; private set; } = PlayerState.Other;

        public VehicleData Vehicle = new();

        private readonly ISensationManager manager;

        public PlayerData(AppSettings settings, ISensationManager manager)
        {
            this.settings = settings;
            this.manager = manager;
        }

        private bool IsAlreadyInQuantum; // For detecting quantum activation / deactivation changes

        public void TestHaptics()
        {
            manager.PlaySensation(PlayerSensations.SENSATION_HEAL, PlayerSensations.HealSensation, 1);
            Log.Information("Haptics test: Played heal sensation");
            //Thread.Sleep(100);
            //Log.Information("Active sensations: {S}", manager.GetPlayingSensations());

            //Thread.Sleep(1000);

            //Log.Information("Active sensations: {S}", manager.GetPlayingSensations());
            //manager.PlayOrUpdateSensationLoop(SENSATION_GFORCE, GForceSensation, 1);

            //Log.Information("Active sensations: {S}", manager.GetPlayingSensations());
            //Thread.Sleep(2000);
            //Log.Information("Active sensations: {S}", manager.GetPlayingSensations());
            //manager.StopSensation(SENSATION_GFORCE);
        }

        public void Update(TelemetryFrame frame)
        {
            if (frame.Actor != null)
            {
                UpdateFromActor(frame.Actor);
            }

            Vehicle.UpdateFromVehicleTelemetry(frame.Vehicle);

            //if (frame.Weapons != null)
            //{
            //    Vehicle.UpdateWeaponsTelemetry(frame.Weapons);
            //}

            if (frame.Events != null)
            {
                ApplyGameEvents(frame.Events);
            }

            UpdateSensations();
        }

        public void ApplyGameEvents(ValueList<GameEventType> events)
        {
            foreach (GameEventType gameEvent in events)
            {
                switch (gameEvent)
                {
                    case GameEventType.ActorDowned:
                        State = PlayerState.Downed;

                        // Start downed sensation loop
                        Log.Information("Player is downed"!);
                        if (settings.DownedEnabled)
                        {
                            manager.PlayOrUpdateSensationLoop(PlayerSensations.SENSATION_DOWNED, PlayerSensations.DownedSensation, 1);
                        }
                        break;
                    case GameEventType.ActorDead:
                        State = PlayerState.Dead;

                        // Play death sensation
                        Log.Information("Player has died!");
                        if (settings.DeathEnabled)
                        {
                            manager.PlaySensation(PlayerSensations.SENSATION_DEATH, PlayerSensations.DeathSensation, 1);
                        }
                        break;
                    case GameEventType.ActorEnterSeat:
                    case GameEventType.ActorLeaveSeat:
                        break;
                    case GameEventType.ActorSpawn:
                    case GameEventType.ActorRespawn:
                        State = PlayerState.Alive;
                        Log.Information("Player spawned!");
                        break;
                    default:
                        Log.Warning("Unknown event type: {Event}", gameEvent);
                        break;
                }
            }
        }

        private void UpdateFromActor(ActorTelemetry actor)
        {
            if (actor.State != null) { UpdateStatus(actor.State); }
            if (actor.Vitals != null) { UpdateVitals(actor.Vitals); }
            if (actor.Environment != null) { UpdateEnvironment(actor.Environment); }
        }

        private void UpdateStatus(ActorStatus status)
        {
            Name = status.PlayerName;
            Locomotion = status.Locomotion;
        }

        private void UpdateVitals(ActorVitals vitals)
        {
            HeartRate = vitals.HeartRate;

            float healthNew = vitals.Health?.Fraction ?? 1;
            float healthDiff = healthNew - Health;
            if (healthDiff > 0 && settings.HealEnabled)
            {
                //NOTE: Healing intensity is dependent on the amount healed with a minimum intensity of 25%
                //      Medpens heal a lot at once, so they should feel different than the "soft" healing from
                //      meditools or multitools

                manager.PlaySensation(PlayerSensations.SENSATION_HEAL, PlayerSensations.HealSensation, Math.Max(0.25f, healthDiff));
                Log.Information($"Player healed by {healthDiff * 100:0.00}%!");
            }
            Health = healthNew;
            
            Pressure = vitals.Pressure;
            Oxygen = vitals.Oxygen?.Fraction ?? 1;
        }

        private void UpdateEnvironment(ActorEnvironment environment)
        {
            AmbientRadiation = environment.AmbientRadiationRate;
        }

        private static float GetPercentage(float value, float min, float max)
        {
            float maxDiff = max - min;
            if (maxDiff == 0)
            {
                return 0f;
            }

            float valueScaled = value - min;
            float result = valueScaled / maxDiff;

            return MathF.Max(0f, Math.Min(1f, result));
        }

        private void UpdateSensationLoop(float intensity, string name, MultiSensation sensation)
        {
            string[] instances = manager.GetPlayingSensations();
            
            if (intensity <= 0)
            {
                if (!instances.Contains(name))
                {
                    return;
                }
                manager.StopSensation(name);
            }
            else
            {
                manager.PlayOrUpdateSensationLoop(name, sensation, intensity);
            }
        }

        private void UpdateSensations()
        {
            // === Player state ===
            if (State != PlayerState.Downed)
            {
                // Player not downed -> stop downed sensation loop
                manager.StopSensation(PlayerSensations.SENSATION_DOWNED);
            }

            // Evironmental pressure -> Crush sensation
            if (settings.PressureEnabled)
            {
                float pressureIntensity = GetPercentage(Pressure, settings.PressureMin, settings.PressureMax);
                UpdateSensationLoop(pressureIntensity, PlayerSensations.SENSATION_PRESSURE, PlayerSensations.PressureSensation);
            }

            // High Heart rate(110 - 165) -> Pulse sensation
            //TODO: Increase speed of the sensation
            if (settings.HeartRateEnabled)
            {
                float hrIntensity = GetPercentage(HeartRate, settings.HRMin, settings.HRMax);
                UpdateSensationLoop(hrIntensity, PlayerSensations.SENSATION_HEARTBEAT, PlayerSensations.HeartbeatSensation);
            }


            // Suffocation(Oxygen = 0)->Waves of pressure on upper chest?
            if (Oxygen <= settings.OxygenThreshold && settings.SuffocationEnabled)
            {
                UpdateSensationLoop(1, PlayerSensations.SENSATION_SUFFOCATE, PlayerSensations.SuffocationSensation);
            }
            else
            {
                manager.StopSensation(PlayerSensations.SENSATION_SUFFOCATE);
            }

            //Radiation->Fuzzy electric sensation
            if (settings.RadiationEnabled)
            {
                float radIntensity = GetPercentage(AmbientRadiation, settings.RadMin, settings.RadMax);
                UpdateSensationLoop(radIntensity, PlayerSensations.SENSATION_RADIATION, PlayerSensations.RadiationSensation);
            }


            // === Vehicle ===
            if (Vehicle.IsPresent && IsSeated)
            {
                //Boost->Shaking sensation(gets more rough when boost is critical)
                if (Vehicle.BoostActive && settings.BoostEnabled)
                {
                    MultiSensation sensation = Vehicle.BoostCritical
                        ? PlayerSensations.BoostCriticalSensation
                        : PlayerSensations.BoostSensation;

                    UpdateSensationLoop(1, PlayerSensations.SENSATION_BOOST, sensation);
                }
                else
                {
                    manager.StopSensation(PlayerSensations.SENSATION_BOOST);
                }

                // Quantum drive -> ???
                if (Vehicle.QuantumActive != IsAlreadyInQuantum)
                {
                    if (Vehicle.QuantumActive)
                    {
                        if (settings.QuantumLaunchEnabled)
                        {
                            //TODO: Quantum start sensation
                        }
                    }
                    else
                    {
                        if (settings.QuantumBrakeEnabled)
                        {
                            //TODO: Quantum end sensation
                        }
                    }
                    IsAlreadyInQuantum = Vehicle.QuantumActive;
                }
                else
                {
                    if (Vehicle.QuantumActive)
                    {
                        if (settings.QuantumTravelEnabled)
                        {
                            //TODO: Quantum sensation loop
                        }
                    }
                }


                // G-Force (>Max) -> Pressure sensation on chest
                if (settings.GForceEnabled)
                {
                    float geForceIntensity = GetPercentage(Vehicle.GForce, settings.GForceMin, 1);
                    if (Vehicle.GForceMax == 0)
                    {
                        //TODO: Does this happen? TEST THIS CASE!!!!
                        geForceIntensity = 0;
                    }
                    UpdateSensationLoop(geForceIntensity, PlayerSensations.SENSATION_GFORCE, PlayerSensations.GForceSensation);
                }
            }
            else
            {
                // Not sitting in a ship -> No ship sensations
                manager.StopSensation(PlayerSensations.SENSATION_BOOST);
                manager.StopSensation(PlayerSensations.SENSATION_GFORCE);
            }
        }

        public override string ToString()
        {
            //TODO: Construct from DataPoints?
            return $"""
Name: Unknown
    Health: {Health * 100:0.00}%
    Status: {State} (Seated: {Locomotion})
    HeartRate: {HeartRate:0.00}bpm
    Oxygen: {Oxygen * 100:0.00}%
    
Environment:
    Radiation: {AmbientRadiation}
    Pressure: {Pressure:0.00}

{Vehicle}
""";
        }

        public DataPoint[] AsDataPoints()
        {
            return [
                new StringDataPoint("Name", Name, subPoints: [
                    new FloatDataPoint("Health", Health * 100, 50, 25, suffix: "%"),
                    new PlayerStateDataPoint("State", State, $" (Locomotion type: {Locomotion})"),
                    new FloatDataPoint("Heart Rate", HeartRate, settings.HRMin, settings.HRMax, "bpm", ThresholdDirection.Up),
                    new FloatDataPoint("Oxygen", Oxygen * 100, 50, 25, "%")
                ],
                valueColor: ConsoleColor.Green
                ),
                new StringDataPoint("Environment", String.Empty, subPoints: [
                    new FloatDataPoint("Radiation", AmbientRadiation, settings.RadMin, settings.RadMax, "rad", ThresholdDirection.Up),
                    new FloatDataPoint("Pressure", Pressure, settings.PressureMin, settings.PressureMax, direction: ThresholdDirection.Up),
                ]),
                Vehicle.AsDataPoint(settings)
            ];
        }
    }
}
