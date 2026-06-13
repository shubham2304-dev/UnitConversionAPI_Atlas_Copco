using UnitConversionAPI.Interfaces;

namespace UnitConversionAPI.Strategies
{
    public class WeightConversionStrategy
    : IConversionStrategy
    {
        private readonly Dictionary<string, double> _units =
            new()
            {
                ["kilogram"] = 1,
                ["gram"] = 0.001,
                ["pound"] = 0.45359237
            };

        public bool CanHandle(
            string from,
            string to)
        {
            return _units.ContainsKey(from)
                && _units.ContainsKey(to);
        }

        public double Convert(
            double value,
            string from,
            string to)
        {
            double baseValue =
                value * _units[from];

            return baseValue /
                   _units[to];
        }
    }
}
