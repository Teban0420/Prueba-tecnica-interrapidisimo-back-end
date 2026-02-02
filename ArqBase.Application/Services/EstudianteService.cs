using ArqBase.Application.Interfaces;
using ArqBase.Application.Validators;
using ArqBase.Domain.Dto;
using ArqBase.Domain.Entities;
using ArqBase.Domain.Interfaces;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;


namespace ArqBase.Application.Services
{
    public class EstudianteService : IEstudianteService 
    {
        private readonly IEstudianteRepository _estudianteRepository;
        private readonly IPasswordService _passwordService;
        private readonly EstudianteValidator _estudianteValidator;
        private readonly PaginacionValidator _paginacionValidator;

        public EstudianteService
        (
            EstudianteValidator estudianteValidator,
            IEstudianteRepository estudianteRepository,
            PaginacionValidator paginacionValidator,
            IPasswordService passwordService

        ) 
        {
            _estudianteValidator = estudianteValidator;
            _estudianteRepository = estudianteRepository;
            _paginacionValidator = paginacionValidator;
            _passwordService = passwordService;
        }

        /// <summary>
        /// Inserta un registro en db
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseDto<Estudiante>> RegistrarAsync(EstudianteRequestDto request)
        {
            var validado = _estudianteValidator.Validate(request);
            if (!validado.IsValid) throw new ValidationException(validado.Errors.First().ErrorMessage);

            await this.ValidacionesDb(request.Correo, request.Telefono, request.Cedula);

            Estudiante nuevoRegistro = new()
            {
                Nombre = request.Nombre,
                Apellido = request.Apellido,
                Cedula = request.Cedula,
                Correo = request.Correo,
                Direccion = request.Direccion,
                Telefono = request.Telefono,
                Activo = true,               
                FechaCreacion = DateTime.Now,
            };

            nuevoRegistro.Password = _passwordService.HashPassword(nuevoRegistro, request.Password);
            Estudiante registrado = await _estudianteRepository.Registrar(nuevoRegistro);

            return new ResponseDto<Estudiante>
            {
                Succeeded = true,
                Message = "Estudiante registrado correctamente",                
                Data = registrado
            };
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        /// <exception cref="ValidationException"></exception>        
        public async Task<ResponseDto<EstudianteResponseDto>> ActualizarEstudiante(int id, EstudianteRequestDto request)
        {
            var validado = _estudianteValidator.Validate(request);
            if (!validado.IsValid) throw new ValidationException(validado.Errors.First().ErrorMessage);

            var registrado = await _estudianteRepository.ObtenerPorId(id);
            if (registrado == null) throw new ValidationException("No se encontro el registro a actualizar");

            var existeCorreo = await _estudianteRepository.BuscarPorCorreo(request.Correo);

            if (existeCorreo != null && existeCorreo.Est_Id != id)
                throw new ValidationException("El correo ya se encuentra registrado");

            var existeCedula = await _estudianteRepository.BuscarPorCedula(request.Cedula);

            if (existeCedula != null && existeCedula.Est_Id != id)
                throw new ValidationException("El número de documento ya se encuentra registrado");

            var existeTelefono = await _estudianteRepository.BuscarPorTelefono(request.Telefono);

            if (existeTelefono != null && existeTelefono.Est_Id != id)
                throw new ValidationException("El número de telefono ya se encuentra registrado");

            registrado.Nombre = request.Nombre;
            registrado.Apellido = request.Apellido;            
            registrado.Correo = request.Correo;
            registrado.Direccion = request.Direccion;
            registrado.Telefono = request.Telefono;

            var estudianteActualizado = await _estudianteRepository.ActualizarEstudiante(registrado);
            return new ResponseDto<EstudianteResponseDto>
            {
                Succeeded = true,
                Message = "Registro actualizado correctamente",
                Data = estudianteActualizado
            };
        }
         

        /// <summary>
        /// Metodo para autenticar el usuario en la app
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        /// <exception cref="ValidationException"></exception>
        public async Task<ResponseDto<LoginResponseDto>> Autenticar(LoginRequestDto request)
        {
            var estudiante = await _estudianteRepository.BuscarPorCorreo(request.Correo);
            if (estudiante == null) throw new ArgumentException("Correo o contraseña incorrectos");

            bool passwordCorrecto = _passwordService.VerifyPassword(estudiante, request.Password, estudiante.Password);
            if (!passwordCorrecto) throw new ArgumentException("Correo o contraseña incorrectos");

            if(!estudiante.Activo) throw new ArgumentException("Correo o contraseña incorrectos");

            LoginResponseDto usuarioLogueado = new()
            {
                Est_Id = estudiante.Est_Id,
                Nombre = estudiante.Nombre,
                Apellido = estudiante.Apellido,
                Correo = estudiante.Correo,
                Cedula = estudiante.Cedula,
                Telefono = estudiante.Telefono,
                Direccion = estudiante.Direccion,
                Token = Guid.NewGuid().ToString()
            };

            return new ResponseDto<LoginResponseDto>
            {
                Succeeded = true,
                Message = "Login correcto",
                Data = usuarioLogueado
            };
        }

        /// <summary>
        /// Metodo que obtiene el listado de estudiantes
        /// </summary>
        /// <param name="pagina"></param>
        /// <param name="total"></param>
        /// <returns></returns>
        public async Task<ResponseDto<List<EstudianteResponseDto>>> ObtenerTodosAsync(int pagina = 1, int total = 10)
        {
            _paginacionValidator.validarPaginacion(pagina, total);
            List<EstudianteResponseDto> listado = await _estudianteRepository.ObtenerEstudiantes(pagina, total);

            return new ResponseDto<List<EstudianteResponseDto>>
            {
                Succeeded = true,
                Message = "Registros obtenidos correctamente",
                Data = listado
            };
        }

        /// <summary>
        /// Metoso que elimina el registro
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ResponseDto<string>> EliminarEstudiante(int id)
        {
            bool eliminado = await _estudianteRepository.EliminarEstudiante(id);
            return new ResponseDto<string>
            {
                Succeeded = eliminado,
                Message = eliminado ? "Registro eliminado correctamente" : "Ocurrio un error al eliminar el registro",
                Data = ""
            };
        }

        /// <summary>
        /// Metodo que valida si el correo, la cedula o el numero de telefono ya estan registrados
        /// </summary>
        /// <param name="correo"></param>
        /// <param name="telefono"></param>
        /// <param name="cedula"></param>
        /// <returns></returns>
        private async Task ValidacionesDb(string correo, string telefono, string cedula)
        {
            var validarCorreo = await _estudianteRepository.BuscarPorCorreo(correo);
            var validarCedula = await _estudianteRepository.BuscarPorCedula(cedula);
            var validarTelefono = await _estudianteRepository.BuscarPorTelefono(telefono);

            if (validarCorreo != null) throw new ValidationException("El correo ya está registrado.");

            if (validarCedula != null) throw new ValidationException("La cédula ya está registrada.");

            if (validarTelefono != null) throw new ValidationException("El teléfono ya está registrado.");
        }

    }
}
