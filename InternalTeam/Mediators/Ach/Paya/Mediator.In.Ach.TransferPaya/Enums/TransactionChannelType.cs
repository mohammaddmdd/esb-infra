using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.In.Ach.TransferPaya.Enums
{
    public enum TransactionChannelType
    {
        //شعبه
        TELLER = 01,
        //اینترنت بانک
        INTERNET = 02,
        //همراه بانک
        MOBILE = 03,
        //تلفن بانک
        TELEPHONE = 04,
        //هم بانک
        Hambank = 05,
        //خودپرداز
        ATM = 06,
    }
}
