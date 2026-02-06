using Mediator.In.Core.GetDeadRealCustomer.Helpers;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.GetDeadRealCustomer.Models
{
    public class InputRequest
    {
        /// <summary>
        /// شماره مشتری
        /// </summary>
        [JsonConverter(typeof(ESBJsonConverter), "NumericString=>1194")]
        public string CustomerNumber { get; set; }

        /// <summary>
        /// کد ملی
        /// </summary>
        [JsonConverter(typeof(ESBJsonConverter), "NumericString=>1194")]
        public string NationalCode { get; set; }

        private int CountPropsWithValue()
        {
            int propWithValueCount = 0;
            CommonHelper.CheckPropHasValue(CustomerNumber, ref propWithValueCount);
            CommonHelper.CheckPropHasValue(NationalCode, ref propWithValueCount);
            return propWithValueCount;
        }

        internal bool BothPropsHasValue() => CountPropsWithValue() == 2;

        internal bool NoPropHasValue() => CountPropsWithValue() == 0;
    }
}
