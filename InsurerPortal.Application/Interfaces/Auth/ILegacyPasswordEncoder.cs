namespace InsurerPortal.Application.Interfaces.Auth;

public interface ILegacyPasswordEncoder
{
    string Encode(string password);
}
