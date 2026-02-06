namespace Mediator.Pichak.IssueCheque.Shared
{
    internal enum ResultCodeType : int
    {
        UnknownError = 0,
        SuccessResult = 1,
        EmptyField= 1313,
        WrongInputParam = 1038,
        InvalidStringLength = 1114,
        InvalidValue= 1194,
        NoCustomerRegisteredInAccount =2322,
        IdentificationNumberIsNotTheOwnerOfTheCheque = 2045,
        SignersIdentificationNumberNotMatchAccountHolders = 2090,
        RealSignerNotFoundInListOfCustomersDepositBehindCheck = 2135,
    }
}
