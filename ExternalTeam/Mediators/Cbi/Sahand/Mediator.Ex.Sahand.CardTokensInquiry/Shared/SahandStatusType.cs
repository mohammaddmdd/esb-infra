namespace Mediator.Ex.Sahand.CardTokensInquiry.Shared
{
    public enum SahandStatusType
    {
        Success = 0,
        BusinessException = 400,
        AuthenticationException = 401,
        AuthorizationException = 403,
        Timeout = 408,
        InternalServerError = 500
    }
}
