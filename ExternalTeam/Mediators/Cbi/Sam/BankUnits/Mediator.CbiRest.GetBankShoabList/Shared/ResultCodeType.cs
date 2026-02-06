using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.CbiRest.GetBankShoabList.Shared
{
    public enum ResultCodeType : int
    {
        UnknownError = 0,
        SuccessResult = 1,
        WrongInputParam = 1038,
        OperationFailedProblem = 1651,
    }
}
