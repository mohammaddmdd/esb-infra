using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Ex.SamaCheque.DeleteCustomer.Shared
{
    public enum ResultCodeType
    {
        UnknownError = 0,
        SuccessResult = 1,
        WrongInputParameters = 1038,
        RequiredParameterIsNotEntered = 3064,
        OperationFailedProblem = 1651
    }
}
