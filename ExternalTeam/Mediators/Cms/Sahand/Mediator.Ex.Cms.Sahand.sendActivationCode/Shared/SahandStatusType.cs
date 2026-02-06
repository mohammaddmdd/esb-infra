
namespace Mediator.Ex.Cms.Sahand.SendActivationCode.Shared
{
    public enum SahandStatusType
    {
        Success = 0,
        BusinessException = 400,
        ApplicationError = 401,
        AuthorizationError = 403,
        Timeout = 408,
        InternalServerError = 500
    }
}
