using DriverApi.Interface;

namespace DriverApi.Services
{
    public class PasswordHasher : IPasswordHasher
    {
        public string Hash(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        public bool Verify(string InputPassword, string HashedPassword)
        {
            return BCrypt.Net.BCrypt.Verify(InputPassword, HashedPassword);
        }
    }
}
