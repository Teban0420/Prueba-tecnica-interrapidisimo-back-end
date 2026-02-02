using ArqBase.Application.Interfaces;
using ArqBase.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace ArqBase.Application.Services
{
    public class PasswordService : IPasswordService
    {
        private readonly PasswordHasher<Estudiante> _hasher = new();

        public string HashPassword(Estudiante estudiante, string password)
        {
            return _hasher.HashPassword(estudiante, password);
        }

        public bool VerifyPassword(Estudiante estudiante, string password, string hash)
        {
            return _hasher.VerifyHashedPassword(estudiante, hash, password)
                   == PasswordVerificationResult.Success;
        }
    }
}
