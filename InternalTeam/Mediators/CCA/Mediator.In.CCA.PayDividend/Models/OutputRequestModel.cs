using Mediator.In.CCA.PayDividend.Helpers;
using Mediator.In.CCA.PayDividend.Models.OutputRequestModels;
using Mediator.In.CCA.PayDividend.Shared;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.CCA.PayDividend.Models
{
    public class OutputRequest
    {
        [JsonProperty("requestTitle")]
        public string RequestTitle { get; set; }

        [JsonProperty("cRPContractNumber")]
        public long CRPContractNumber { get; set; }

        [JsonProperty("customerNumber")]
        public long CustomerNumber { get; set; }

        [JsonProperty("validityDate")]
        public string ValidateDate { get; set; }

        [JsonProperty("paymentPeriod")]
        public string PaymentPeriod { get; set; }

        [JsonProperty("requestDetails")]
        public List<OutputRequestDetail> RequestDetails { get; set; }

        public static OutputRequest Create(InputRequest data, ILogger logger)
        {
            if (data == null)
                return null;

            return new OutputRequest
            {
                RequestTitle = data.RequestTitle,
                CRPContractNumber = data.CRPContractNumber,
                CustomerNumber = data.CustomerNumber,
                PaymentPeriod = data.PaymentPeriod,
                ValidateDate = data.ValidateDate.ConvertPersianToGregorianDate(ConstVariables.InputDateFormat, ConstVariables.OutputDateFormat, logger),
                RequestDetails = data.RequestDetails?.Select(OutputRequestDetail.Create).ToList()
            };
        }
    }
}