using ROBdk97.ScLocalTelemetry.Models;
using sc_haptics.Classes.Models.DataPoints;

namespace sc_haptics.Classes
{
    internal class VehicleData
    {


        public bool IsPresent { get; private set; }
        public string Name { get; private set; } = String.Empty;
        public string Manufacturer { get; private set; } = String.Empty;
        public string Type { get; private set; } = String.Empty;
        public string ClassName { get; private set; } = String.Empty;

        public float Speed { get; private set; }
        public float GForce { get; private set; }
        public float GForceMax { get; private set; }
        public bool BoostActive { get; private set; }
        public bool BoostCritical { get; private set; }

        public QuantumTravelState QuantumState { get; private set; }
        public bool QuantumActive
        {
            get
            {
                return QuantumState == QuantumTravelState.Traveling;
            }
        }

        //public readonly Dictionary<CountermeasureType, uint> CountermeasureCounts = new();
        //public List<WeaponData> Weapons { get; private set; } = new();


        public void UpdateFromVehicleTelemetry(VehicleTelemetry? vehicle)
        {
            IsPresent = vehicle != null;
            if (!IsPresent)
            {
                return;
            }

            Name = vehicle!.Name;
            Manufacturer = vehicle!.Manufacturer;
            ClassName = vehicle!.ClassName;
            Type = vehicle!.Type.ToString();


            if (vehicle.Flight != null && vehicle.Flight.Instruments != null)
            {
                UpdateInstruments(vehicle.Flight.Instruments);
            }

            if (vehicle.QuantumTravel != null)
            {
                QuantumState = vehicle.QuantumTravel.State;
            }
        }

        private void UpdateInstruments(FlightInstruments instruments)
        {
            Speed = instruments.Speed;

            BoostActive = instruments.Boost?.Engaged ?? BoostActive;
            BoostCritical = instruments.Boost?.Critical ?? BoostCritical;

            GForce = instruments.GMeter?.Fraction ?? GForce;
            GForceMax = instruments.GMeter?.Max ?? GForceMax;
        }

        //public void UpdateWeaponsTelemetry(WeaponsTelemetry weapons)
        //{
        //    UpdateCountermeasures(weapons.Countermeasures);
        //}

        //public void UpdateCountermeasures(ValueList<Countermeasure> countermeasures)
        //{
        //    Dictionary<CountermeasureType, uint> newCounts = new();
        //    foreach (Countermeasure c in countermeasures)
        //    {
        //        newCounts[c.Type] = c.Amount + newCounts.GetValueOrDefault(c.Type);
        //    }

        //    foreach (KeyValuePair<CountermeasureType, uint> kvp in newCounts)
        //    {
        //        int diff = (int) CountermeasureCounts.GetValueOrDefault(kvp.Key) - (int) kvp.Value;
        //        if (diff > 0)
        //        {
        //            Console.WriteLine($"{kvp.Key} Used x{diff}");
        //        }

        //        CountermeasureCounts[kvp.Key] = kvp.Value;
        //    }
        //}

        public override string ToString()
        {
            //StringBuilder counterInfo = new();
            //foreach (KeyValuePair<CountermeasureType, uint> kvp in CountermeasureCounts)
            //{
            //    counterInfo.AppendLine($"        {kvp.Key}: {kvp.Value}");
            //}
            //TODO: Construct from DataPoints
            string[] vehicleData = [
                $"    Name: {Manufacturer} {Name}",
                $"    Type: {ClassName} {Type}",
                $"    Speed: {Speed:0.00}",
                $"    GForce: {GForce * 100:0.00}% (Max: {GForceMax}g)",
                $"    Quantum: {QuantumActive} ({QuantumState})",
                $"    Boost: {BoostActive} (Critical: {BoostCritical})",
            ];

            // No vehicle -> Make all lines empty (to prevent layout shift)
            if (!IsPresent)
            {
                for (int i = 0; i < vehicleData.Length; i++)
                {
                    vehicleData[i] = String.Empty;
                }

                vehicleData[0] = "    <NotPresent>";
            }

            return $"Vehicle:{Environment.NewLine}{String.Join(Environment.NewLine, vehicleData)}";
        }

        public DataPoint AsDataPoint(AppSettings settings)
        {
            DataPoint[] dataPoints = [
                new StringDataPoint("Name", $"{Manufacturer} {Name}"),
                new StringDataPoint("Type", $"{ClassName} {Type}"),
                new FloatDataPoint ("Speed", Speed, 500, 1000, "m/s", ThresholdDirection.Up),
                new FloatDataPoint("GForce", GForce * 100f, settings.GForceMin * 100f, 99f, $"% (Max: {GForceMax})", ThresholdDirection.Up),
                new BoolDataPoint("Quantum", QuantumActive, $" ({QuantumState})"),
                new BoolDataPoint("Boost", BoostActive, $" (Critical: {BoostCritical})")
            ];

            if (!IsPresent)
            {
                EmptyDataPoint empty = new(String.Empty);
                for (int i = 1; i < dataPoints.Length; i++)
                {
                    dataPoints[i] = empty; // Keep empty lines to prevent layout shift
                }

                dataPoints[0] = new EmptyDataPoint("<No vehicle>");
            }

            return new StringDataPoint("Vehicle", String.Empty, subPoints: dataPoints);
        }
    }
}
