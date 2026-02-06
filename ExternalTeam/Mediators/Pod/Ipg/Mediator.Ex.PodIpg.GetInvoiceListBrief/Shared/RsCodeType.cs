using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Ex.PodIpg.GetInvoiceListBrief.Shared
{
    public enum RsCodeType
    {
        UnknownError = 0,
        SuccessResult = 1,
        WrongInputParameters = 1038,
        OperationFailedProblem = 1651,
        RequiredFieldsAreNotEnough = 2947,
        FieldHasNoValue = 3097
    }
}
