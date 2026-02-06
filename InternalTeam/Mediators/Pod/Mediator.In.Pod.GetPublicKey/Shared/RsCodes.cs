using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.In.Pod.GetPublicKey.Shared
{
    public enum RsCodes
    {
        UnknownError = 0,

        SuccessResult = 1,

        ServiceUnavailable = 805,

        RequiredParameterIsNotEntered = 3064,

        WrongInputParameters = 1038
    }
}
