using Mams.Service.Services; // Namespace where PasswordHasherService lives

class Program
{
    static void Main()
    {
        var hasher = new PasswordHasherService();
        string password = "DefaultAdmin!123";
        string hash = hasher.HashPassword(password);

        Console.WriteLine("Precomputed hash:");
        Console.WriteLine(hash);
    }
}
