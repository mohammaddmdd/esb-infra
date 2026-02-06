namespace Mediator.Ex.Sahand.RequestActivationCode.Shares
{
    public enum Status
    {
        Success = 0,
        Business = 400,
        Authentication = 401,
        Authorization = 403,
        Timeout = 408,
        InternalServerError = 500
    }
}
