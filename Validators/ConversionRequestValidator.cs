using FluentValidation;
using UnitConversionAPI.DTOs;

namespace UnitConversionAPI.Validators
{
    public class ConversionRequestValidator
      : AbstractValidator<ConversionRequest>
    {
        public ConversionRequestValidator()
        {
            RuleFor(x => x.Value);

            RuleFor(x => x.FromUnit)
                .NotEmpty();

            RuleFor(x => x.ToUnit)
                .NotEmpty();
        }
    }
}
