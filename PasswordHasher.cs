using System.Security.Cryptography;
namespace LoginApplication;
public class PasswordHasher {
 public string GenerateSalt() => Convert.ToBase64String(RandomNumberGenerator.GetBytes(16));
 public string HashPassword(string password, string salt) => Convert.ToBase64String(Rfc2898DeriveBytes.Pbkdf2(password, Convert.FromBase64String(salt), 600000, HashAlgorithmName.SHA256, 32));
 public bool VerifyPassword(string password, User user) => CryptographicOperations.FixedTimeEquals(Convert.FromBase64String(HashPassword(password, user.PasswordSalt)), Convert.FromBase64String(user.PasswordHash));
}
