namespace Mediator.Ex.Sahand.DeliverActivationCode.Shares
{
    public enum SahandStatus
    {
        Success = 0,
        Business = 400,
        Authentication = 401,
        Authorization = 403,
        Timeout = 408,
        InternalServerError = 500
    }
}
