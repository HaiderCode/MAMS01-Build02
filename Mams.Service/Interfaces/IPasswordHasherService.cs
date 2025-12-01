// IPasswordHasherService.cs
namespace Mams.Service.Interfaces;

/// <summary>
/// Contract for password hashing and verification.
/// </summary>
public interface IPasswordHasherService
{
    string HashPassword(string password);
    bool VerifyHashedPassword(string password, string storedHash);
}
