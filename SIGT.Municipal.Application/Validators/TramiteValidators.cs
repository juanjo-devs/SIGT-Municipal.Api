using FluentValidation;
using SIGT.Municipal.Application.Dtos.Tramite;
using SIGT.Municipal.Core.Enums;

namespace SIGT.Municipal.Application.Validators;

public class TramiteCreateValidator : AbstractValidator<TramiteCreateDto>
{
    public TramiteCreateValidator()
    {
        RuleFor(x => x.CiudadanoId)
            .GreaterThan(0).WithMessage("El ciudadano es obligatorio.");

        RuleFor(x => x.Tipo)
            .Must(t => Enum.IsDefined(typeof(TipoTramite), t))
            .WithMessage("Tipo de trámite inválido.");

        RuleFor(x => x.Descripcion)
            .NotEmpty().WithMessage("La descripción es obligatoria.")
            .MaximumLength(2000).WithMessage("La descripción no puede superar los 2000 caracteres.")
            .MinimumLength(10).WithMessage("La descripción debe tener al menos 10 caracteres.");

        RuleFor(x => x.Prioridad)
            .Must(p => Enum.IsDefined(typeof(PrioridadTramite), p))
            .WithMessage("Prioridad inválida (1=Baja, 2=Media, 3=Alta).");

        RuleFor(x => x.Direccion)
            .MaximumLength(300).WithMessage("La dirección no puede superar los 300 caracteres.")
            .When(x => !string.IsNullOrEmpty(x.Direccion));

        RuleFor(x => x.TelefonoContacto)
            .MaximumLength(30).WithMessage("El teléfono no puede superar los 30 caracteres.")
            .Matches(@"^[0-9+\-\s()]+$").WithMessage("El teléfono solo admite dígitos y los caracteres + - ( ).")
            .When(x => !string.IsNullOrEmpty(x.TelefonoContacto));
    }
}

public class TramiteUpdateValidator : AbstractValidator<TramiteUpdateDto>
{
    public TramiteUpdateValidator()
    {
        RuleFor(x => x.Tipo)
            .Must(t => Enum.IsDefined(typeof(TipoTramite), t))
            .WithMessage("Tipo de trámite inválido.");

        RuleFor(x => x.Descripcion)
            .NotEmpty().WithMessage("La descripción es obligatoria.")
            .MaximumLength(2000)
            .MinimumLength(10);

        RuleFor(x => x.Prioridad)
            .Must(p => Enum.IsDefined(typeof(PrioridadTramite), p))
            .WithMessage("Prioridad inválida.");

        RuleFor(x => x.Direccion).MaximumLength(300).When(x => !string.IsNullOrEmpty(x.Direccion));
        RuleFor(x => x.TelefonoContacto).MaximumLength(30)
            .Matches(@"^[0-9+\-\s()]+$").When(x => !string.IsNullOrEmpty(x.TelefonoContacto));
    }
}

public class TramiteChangeStatusValidator : AbstractValidator<TramiteChangeStatusDto>
{
    public TramiteChangeStatusValidator()
    {
        RuleFor(x => x.NuevoEstado)
            .Must(e => Enum.IsDefined(typeof(EstadoTramite), e))
            .WithMessage("Estado inválido.");

        RuleFor(x => x.Comentario)
            .MaximumLength(1000)
            .When(x => !string.IsNullOrEmpty(x.Comentario));
    }
}

public class TramiteAssignValidator : AbstractValidator<TramiteAssignDto>
{
    public TramiteAssignValidator()
    {
        RuleFor(x => x.FuncionarioId)
            .GreaterThan(0).WithMessage("Debe seleccionar un funcionario válido.");
    }
}
