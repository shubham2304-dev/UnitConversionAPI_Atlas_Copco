using UnitConversionAPI.Interfaces;

namespace UnitConversionAPI.Strategies
{
    public class TemperatureConversionStrategy
     : IConversionStrategy
    {
        private readonly string[] _units =
        {
        "celsius",
        "fahrenheit",
        "kelvin"
    };

        public bool CanHandle(
            string from,
            string to)
        {
            return _units.Contains(from)
                && _units.Contains(to);
        }

        public double Convert(
            double value,
            string from,
            string to)
        {
            double celsius = from switch
            {
                "celsius" => value,
                "fahrenheit" => (value - 32) * 5 / 9,
                "kelvin" => value - 273.15,
                _ => throw new InvalidOperationException()
            };

            return to switch
            {
                "celsius" => celsius,
                "fahrenheit" => celsius * 9 / 5 + 32,
                "kelvin" => celsius + 273.15,
                _ => throw new InvalidOperationException()
            };
        }
    }
}
