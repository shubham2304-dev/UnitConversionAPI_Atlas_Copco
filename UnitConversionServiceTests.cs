using UnitConversionAPI.DTOs;
using UnitConversionAPI.Interfaces;
using UnitConversionAPI.Services;
using UnitConversionAPI.Strategies;
using Xunit;

namespace UnitConversionAPI
{
    public class UnitConversionServiceTests
    {
        private readonly UnitConversionService _service;

        public UnitConversionServiceTests()
        {
            var strategies =
                new List<IConversionStrategy>
                {
                new LengthConversionStrategy(),
                new WeightConversionStrategy(),
                new TemperatureConversionStrategy()
                };

            _service =
                new UnitConversionService(
                    strategies);
        }

        [Fact]
        public void MeterToFoot()
        {
            var result =
                _service.Convert(
                    new ConversionRequest
                    {
                        Value = 1,
                        FromUnit = "meter",
                        ToUnit = "foot"
                    });

            Assert.Equal(
                3.28084,
                result.ConvertedValue,
                4);
        }

        [Fact]
        public void CelsiusToFahrenheit()
        {
            var result =
                _service.Convert(
                    new ConversionRequest
                    {
                        Value = 100,
                        FromUnit = "celsius",
                        ToUnit = "fahrenheit"
                    });

            Assert.Equal(
                212,
                result.ConvertedValue);
        }
    }
}
