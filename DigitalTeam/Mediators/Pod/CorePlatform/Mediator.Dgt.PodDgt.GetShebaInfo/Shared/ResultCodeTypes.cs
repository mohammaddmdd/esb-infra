
namespace Mediator.Dgt.PodDgt.GetShebaInfo.Shared
{
    public enum ResultCodeTypes
    {
        UnknownError = 0,
        SuccessResult = 1,
        ShebaNotFound = 226,
        InternalError= 999 ,
        WrongInputParameters = 1038,
        RequiredParameterIsNotEntered = 3064,
        TransactionNotFound = 1122,
        RequestTimeOut = 804,
        MaxLimit = 1194
    }
}
