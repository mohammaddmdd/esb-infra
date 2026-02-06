using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Ex.SamaCheque.SetRule14LetterInfo.Shared
{
    public enum RsCodeType
    {
        UnknownError = 0,
        SuccessResult = 1,
        WrongInputParameters = 1038,
        RequiredParameterIsNotEntered = 3064,
        OperationFailedProblem = 1651,
        ChequeNotFound = 2934
    }
}
