using FluentValidation;
using SIDIENE.Application.DTOs;

namespace SIDIENE.Application.Validators;

public class CrearPersonalValidator : AbstractValidator<CrearPersonalDto>
{
    private static readonly string[] RolesValidos =
        { "DIRECTIVO", "PREFECTO", "DOCENTE", "TRABAJADOR_SOCIAL" };

    public CrearPersonalValidator()
    {
        RuleFor(x => x.Curp)
            .NotEmpty().WithMessage("La CURP es obligatoria")
            .Length(18).WithMessage("La CURP debe tener 18 caracteres")
            .Matches(@"^[A-Z]{4}\d{6}[A-Z]{6}[\dA-Z]{2}$")
                .WithMessage("Formato de CURP inválido");

        RuleFor(x => x.Nombres)
            .NotEmpty().WithMessage("Los nombres son obligatorios")
            .MaximumLength(100);

        RuleFor(x => x.ApellidoPaterno)
            .NotEmpty().WithMessage("El apellido paterno es obligatorio")
            .MaximumLength(100);

        RuleFor(x => x.ApellidoMaterno)
            .MaximumLength(100).When(x => !string.IsNullOrEmpty(x.ApellidoMaterno));

        RuleFor(x => x.Telefono)
            .NotEmpty().WithMessage("El teléfono es obligatorio")
            .Matches(@"^\d{10}$").WithMessage("El teléfono debe tener 10 dígitos");

        RuleFor(x => x.Correo)
            .NotEmpty().WithMessage("El correo es obligatorio")
            .EmailAddress().WithMessage("Formato de correo inválido")
            .MaximumLength(150);

        RuleFor(x => x.Rol)
            .NotEmpty().WithMessage("El rol es obligatorio")
            .Must(r => RolesValidos.Contains(r))
                .WithMessage($"El rol debe ser uno de: {string.Join(", ", RolesValidos)}");
    }
}