using Accounting.Application.Dtos;
using FluentValidation;

namespace Accounting.Application.Validators.Validations
{
    public class StringValidation : AbstractValidator<string>
    {
        public StringValidation()
        {
            RuleFor(x => x).NotEmpty().WithMessage("El campo no puede estar vacío.");
            RuleFor(x => x).MinimumLength(3).WithMessage("El campo debe tener al menos 3 caracteres.");
            RuleFor(x => x).MaximumLength(100).WithMessage("El campo no puede tener más de 100 caracteres.");
            //    RuleFor(x => x).Matches(@"^[a-zA-Z0-9\s]+$").WithMessage("El campo solo puede contener letras, números y espacios.");
        }
    }

    public class AddUserDtoValidation : AbstractValidator<AddUserDto>
    {
        public AddUserDtoValidation()
        {
            RuleFor(x => x.UserName).NotEmpty().WithMessage("El nombre de usuario no puede estar vacío.")
                .MinimumLength(3).WithMessage("El nombre de usuario debe tener al menos 3 caracteres.")
                .MaximumLength(50).WithMessage("El nombre de usuario no puede tener más de 50 caracteres.");
            //RuleFor(x => x.Email).NotEmpty().WithMessage("El correo electrónico no puede estar vacío.")
            //    .EmailAddress().WithMessage("El correo electrónico no es válido.");
        }
    }

    public class UserDtoValidation : AbstractValidator<UserDto>
    {
        public UserDtoValidation()
        {
            RuleFor(x => x.UserName).NotEmpty().WithMessage("El nombre de usuario no puede estar vacío.")
                .MinimumLength(3).WithMessage("El nombre de usuario debe tener al menos 3 caracteres.")
                .MaximumLength(50).WithMessage("El nombre de usuario no puede tener más de 50 caracteres.");
            //RuleFor(x => x.Email).NotEmpty().WithMessage("El correo electrónico no puede estar vacío.")
            //    .EmailAddress().WithMessage("El correo electrónico no es válido.");
            RuleFor(x => x.branches).NotNull().WithMessage("La lista de sucursales no puede ser nula.");
        }
    }
    public class UserRoleDtoValidation : AbstractValidator<UserRoleDto>
    {
        public UserRoleDtoValidation()
        {
            RuleFor(x => x.role).NotEmpty().WithMessage("El nombre del rol no puede estar vacío.")
                .MinimumLength(3).WithMessage("El nombre del rol debe tener al menos 3 caracteres.")
                .MaximumLength(50).WithMessage("El nombre del rol no puede tener más de 50 caracteres.");
            RuleFor(x => x.description).NotEmpty().WithMessage("La descripción del rol no puede estar vacía.")
                .MinimumLength(3).WithMessage("La descripción del rol debe tener al menos 3 caracteres.")
                .MaximumLength(200).WithMessage("La descripción del rol no puede tener más de 200 caracteres.");
        }
    }
}

