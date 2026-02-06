using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.IPG.ThidPartyPayment.Shared
{
    public enum ResultCodeTypes
    {
        UnknownError = 0,
        SuccessResult = 1,
        WrongInputParameters = 1038,
        RequiredParameterIsNotEntered = 3064,
        OperationFailedProblem = 1651,
        Cvv2IsEmpty = 1110,
        ExpMonthIsInvalid=1111,
        ExpYearIsInvalid=1112,
        InvalidTerminalType = 2113
    }
}
