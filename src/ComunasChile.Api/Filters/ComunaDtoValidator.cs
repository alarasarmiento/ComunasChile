using ComunasChile.Api.Models;
using FluentValidation;

namespace ComunasChile.Api.Filters;

public sealed class ComunaDtoValidator : AbstractValidator<ComunaDto>
{
    public ComunaDtoValidator()
    {
        RuleFor(x => x.Comuna)
            .NotEmpty().WithMessage("El nombre de la comuna es obligatorio.")
            .MaximumLength(150).WithMessage("El nombre de la comuna no puede exceder 150 caracteres.");

        RuleFor(x => x.IdRegion)
            .GreaterThan(0).WithMessage("Debe indicarse una region valida.");

        When(x => x.InformacionAdicional is not null, () =>
        {
            RuleFor(x => x.InformacionAdicional!.Superficie)
                .GreaterThanOrEqualTo(0).When(x => x.InformacionAdicional!.Superficie.HasValue)
                .WithMessage("La superficie debe ser mayor o igual a 0.");

            RuleFor(x => x.InformacionAdicional!.Poblacion)
                .GreaterThanOrEqualTo(0).When(x => x.InformacionAdicional!.Poblacion.HasValue)
                .WithMessage("La poblacion debe ser mayor o igual a 0.");

            RuleFor(x => x.InformacionAdicional!.Densidad)
                .GreaterThanOrEqualTo(0).When(x => x.InformacionAdicional!.Densidad.HasValue)
                .WithMessage("La densidad debe ser mayor o igual a 0.");
        });
    }
}

public sealed class LoginRequestValidator : AbstractValidator<LoginRequest>
{
    public LoginRequestValidator()
    {
        RuleFor(x => x.Usuario).NotEmpty().MaximumLength(80);
        RuleFor(x => x.Password).NotEmpty().MinimumLength(6).MaximumLength(200);
    }
}
