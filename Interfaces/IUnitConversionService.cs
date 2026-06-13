using UnitConversionAPI.DTOs;

namespace UnitConversionAPI.Interfaces
{
    public interface IUnitConversionService
    {
        ConversionResponse Convert(
            ConversionRequest request);
    }
}
