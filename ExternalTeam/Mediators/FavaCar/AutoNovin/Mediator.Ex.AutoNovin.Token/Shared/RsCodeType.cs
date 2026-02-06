// RsCodeType.cs
namespace Mediator.Ex.AutoNovin.Token.Shared
{
    public enum RsCodeType
    {
        Success = 1,
        GeneralError = 0,
        Unauthorized = 401,
        BadRequest = 400,
        InternalServerError = 500
    }
}
