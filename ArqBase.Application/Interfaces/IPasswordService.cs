
using ArqBase.Domain.Entities;

namespace ArqBase.Application.Interfaces
{
    public interface IPasswordService
    {
        string HashPassword(Estudiante estudiante, string password);
        bool VerifyPassword(Estudiante estudiante, string password, string hash);
    }
}
