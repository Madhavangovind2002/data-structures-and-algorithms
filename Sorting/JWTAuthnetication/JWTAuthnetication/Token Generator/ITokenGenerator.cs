namespace JWTAuthentication
{
    public interface ITokenGenerator
    {
        string CreateJWTToken(string userName, string role);
    }
}
