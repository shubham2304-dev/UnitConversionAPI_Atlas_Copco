namespace UnitConversionAPI.DomainLayer
{
    public class UnitDefinition
    {
        public string Name { get; set; } = string.Empty;

        public UnitCategory Category { get; set; }

        public double Factor { get; set; }
    }
}
