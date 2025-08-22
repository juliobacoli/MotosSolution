using FluentValidation;
using Mottu.Api.Contracts;

namespace Mottu.Api.Validators;

public class CourierCreateValidator : AbstractValidator<CourierCreateRequest>
{
    public CourierCreateValidator()
    {
        RuleFor(x => x.Identifier).NotEmpty();
        RuleFor(x => x.Name).NotEmpty();
        RuleFor(x => x.Cnpj).NotEmpty().Length(11, 14); 
        RuleFor(x => x.BirthDate).NotEmpty();
        RuleFor(x => x.CnhNumber).NotEmpty();
        RuleFor(x => x.CnhType).NotEmpty().Must(t => t is "A" or "B" or "A+B");
    }
}