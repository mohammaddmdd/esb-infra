using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Dgt.ModernBanking.VBank.SearchDetails.Shared
{
    internal enum RsCodeTypes
    {
        UnknownError = 0,

        SuccessResult = 1,

        WrongInputParameters = 1038,

        InvalidValue = 1194,

        RecordNotFound = 1122
    }
}
