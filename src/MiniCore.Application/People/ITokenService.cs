namespace MiniCore.Application.People;
public interface ITokenService
{
    string GenerateToken(int personId); 
}