using FluentValidation;
using SIGT.Municipal.Application.Dtos.Auth;
using SIGT.Municipal.Core.Security;

namespace SIGT.Municipal.Application.Validators;

public class LoginValidator : AbstractValidator<LoginRequestDto>
{
    public LoginValidator()
    {
        RuleFor(x => x.Username).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Password).NotEmpty().MinimumLength(4);
    }
}

public class RegisterValidator : AbstractValidator<RegisterRequestDto>
{
    public RegisterValidator()
    {
        RuleFor(x => x.Username).NotEmpty().Length(3, 50).Matches("^[a-zA-Z0-9._-]+$");
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(200);
        RuleFor(x => x.NombreCompleto).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Password)
            .Must(PasswordPolicy.IsValid)
            .WithMessage("La contraseña debe tener al menos 8 caracteres, mayúscula, minúscula, dígito y símbolo.");
    }
}
