using UnitConversionAPI.Interfaces;

namespace UnitConversionAPI.Strategies
{
    public class LengthConversionStrategy  : IConversionStrategy
    {
        private readonly Dictionary<string, double> _units =
            new()
            {
                ["meter"] = 1,
                ["kilometer"] = 1000,
                ["foot"] = 0.3048,
                ["inch"] = 0.0254
            };

        public bool CanHandle(  string from,  string to)
        {
            return _units.ContainsKey(from)  && _units.ContainsKey(to);
        }

        public double Convert( double value, string from, string to)
        {
            double baseValue =  value * _units[from];

            return baseValue /  _units[to];
        }
    }
}
