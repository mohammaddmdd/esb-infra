using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Ex.Core.GetBankCertInfo.SabteAsnad.Order.Shared
{
    public enum RespCodeType
    {
        OK = 0,
        NotExist = 1,
        InvalidCertID = 2,
        InvalidCredential = 3,
        Exception = 4
    }
}
