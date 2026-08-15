namespace DriverApi.Interface
{
    public interface IPasswordHasher
    {
        string Hash(string password);
        bool Verify(string InputPassword, string HashedPassword);
    }
}
