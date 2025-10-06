namespace SensorsDataPOC.Domain.ValueObjects
{
    public record Timestamp(DateTime Value)
    {
        public static implicit operator DateTime(Timestamp timestamp) => timestamp.Value;
        public static implicit operator Timestamp(DateTime value) => new(value);
        
        public override string ToString() => Value.ToString("O");
        
        public static Timestamp Now => new(DateTime.UtcNow);
    }
}
