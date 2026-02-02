using ArqBase.Domain.Dto;
using FluentValidation;

namespace ArqBase.Application.Validators
{
    public class EstudianteValidator : AbstractValidator<EstudianteRequestDto>
    {
        public EstudianteValidator()
        {
            RuleFor(e => e.Nombre)                
                .NotEmpty().WithMessage("El nombre del estudiante es obligatorio.")
                .Length(3, 50).WithMessage("El nombre del estudiante debe tener entre 3 y 50 caracteres.");

            RuleFor(e => e.Apellido)
                .NotEmpty().WithMessage("El apellido del estudiante es obligatorio.")
                .Length(3, 50).WithMessage("El apellido del estudiante debe tener entre 3 y 50 caracteres.");

            RuleFor(e => e.Cedula)
               .NotEmpty().WithMessage("El número de documento es obligatorio.")
               .MaximumLength(10).WithMessage("El número de documento no puede tener mas de 10 caracteres.");

            RuleFor(e => e.Correo)
                .NotEmpty().WithMessage("El correo es obligatorio.")
                .EmailAddress().WithMessage("El correo no es válido.");

            RuleFor(e => e.Password)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("El password es obligatorio.")
                .MinimumLength(6).WithMessage("El password debe tener al menos 8 caracteres.")
                .Matches("[A-Z]").WithMessage("El password debe contener al menos una letra mayúscula.")
                .Matches("[a-z]").WithMessage("El password debe contener al menos una letra minúscula.")
                .Matches("[0-9]").WithMessage("El password debe contener al menos un número.")
                .Matches("[^a-zA-Z0-9]").WithMessage("El password debe contener al menos un carácter especial.")
                .When(e => !string.IsNullOrWhiteSpace(e.Password));

            RuleFor(e => e.Telefono)
                .NotEmpty().WithMessage("El número teléfonico es obligatorio.")
                .Length(10).WithMessage("El número teléfonico debe tener 10 caracteres.");

            RuleFor(e => e.Direccion)
               .MaximumLength(200).WithMessage("La dirección no puede superar 200 caracteres.");
        }
    }
}
