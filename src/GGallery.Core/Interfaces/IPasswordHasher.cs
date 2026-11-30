namespace GGallery.Core.Interfaces;

public interface IPasswordHasher
{
    // Genera el hash de una contrasena
    string Hash(string password);

    // Indica si la contrasena coincide con el hash
    bool Verify(string password, string passwordHash);
}
