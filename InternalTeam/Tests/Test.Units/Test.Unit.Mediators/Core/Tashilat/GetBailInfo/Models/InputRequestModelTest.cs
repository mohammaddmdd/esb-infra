using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Test.Unit.Mediators.Core.Tashilat.GetBailInfo.Models
{
    public class InputRequestModelTest
    {
        public string NationalCode { get; set; }
        public string GuaranteeNo { get; set; }
        public string CentralBankCode { get; set; }
        public bool IsDefaultCurrency { get; set; } = true;
    }
}
