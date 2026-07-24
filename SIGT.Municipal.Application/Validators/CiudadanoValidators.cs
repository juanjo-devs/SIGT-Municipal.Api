using FluentValidation;
using SIGT.Municipal.Application.Dtos.Ciudadano;

namespace SIGT.Municipal.Application.Validators;

public class CiudadanoCreateValidator : AbstractValidator<CiudadanoCreateDto>
{
    public CiudadanoCreateValidator()
    {
        RuleFor(x => x.NombreCompleto)
            .NotEmpty().WithMessage("El nombre es obligatorio.")
            .MaximumLength(200);

        RuleFor(x => x.Ci)
            .NotEmpty().WithMessage("El CI es obligatorio.")
            .MaximumLength(20)
            .Matches("^[0-9A-Za-z-]+$").WithMessage("El CI contiene caracteres inválidos.");

        RuleFor(x => x.Email)
            .EmailAddress().WithMessage("Email inválido.")
            .MaximumLength(200)
            .When(x => !string.IsNullOrEmpty(x.Email));

        RuleFor(x => x.Telefono)
            .MaximumLength(30)
            .Matches(@"^[0-9+\-\s()]+$")
            .When(x => !string.IsNullOrEmpty(x.Telefono));

        RuleFor(x => x.Direccion)
            .MaximumLength(300)
            .When(x => !string.IsNullOrEmpty(x.Direccion));
    }
}
