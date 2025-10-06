namespace SensorsDataPOC.Domain.Entities
{
    public class SensorStats
    {
        public double Average { get; private set; }
        public double Min { get; private set; }
        public double Max { get; private set; }
        public int Count { get; private set; }

        public SensorStats()
        {
            Min = double.MaxValue;
            Max = double.MinValue;
        }

        public void AddValue(double value)
        {
            Count++;
            Average = Math.Round(((Average * (Count - 1)) + value) / Count, 2);
            Min = Math.Round(Math.Min(Min, value), 2);
            Max = Math.Round(Math.Max(Max, value), 2);
        }

        public void Reset()
        {
            Average = 0;
            Min = double.MaxValue;
            Max = double.MinValue;
            Count = 0;
        }
    }
}
