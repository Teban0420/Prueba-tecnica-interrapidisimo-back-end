using FluentValidation;

namespace ArqBase.Application.Validators
{
    public class PaginacionValidator
    {
        private const int MAXIMO = 50;
        public void validarPaginacion(int pagina, int total)
        {
            if (pagina <= 0) throw new ArgumentException("La página debe ser mayor a 0.");

            if (total <= 0) throw new ArgumentException("El total de registros solicitados debe ser mayor a 0.");

            if (total > MAXIMO) throw new ArgumentException($"El total de registros solicitados no puede ser mayor a {MAXIMO}.");
        }
    }
}
