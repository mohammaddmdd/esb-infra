using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.ModernBanking.GetToken.Helper
{
    public class CommonHelper
    {
        public const string tokenKey = "ModernBankingToken";
        public const string lockKey = "ModernBankingLock";
        public const string thirdPartyName = "ModernBanking";
        public const int timeoutRsCode = 804;
        public const int generalErrorRsCode = 0;
        public const int generalSuccessRsCode = 1;
    }
}
