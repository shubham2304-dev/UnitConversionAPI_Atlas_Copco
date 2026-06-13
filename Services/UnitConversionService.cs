using UnitConversionAPI.DTOs;
using UnitConversionAPI.Interfaces;

namespace UnitConversionAPI.Services
{
    public class UnitConversionService : IUnitConversionService
    {
        private readonly IEnumerable<IConversionStrategy>  _strategies;

        public UnitConversionService( IEnumerable<IConversionStrategy> strategies)
        {
            _strategies = strategies;
        }

        public ConversionResponse Convert( ConversionRequest request)
        {
            var strategy =
                _strategies.FirstOrDefault(
                    s => s.CanHandle(
                        request.FromUnit.ToLower(),
                        request.ToUnit.ToLower()));

            if (strategy is null)
            {
                throw new InvalidOperationException(
                    "Conversion not supported.");
            }

            double result =
                strategy.Convert(
                    request.Value,
                    request.FromUnit.ToLower(),
                    request.ToUnit.ToLower());

            return new ConversionResponse
            {
                OriginalValue = request.Value,
                FromUnit = request.FromUnit,
                ToUnit = request.ToUnit,
                ConvertedValue = result
            };
        }
    }
}
