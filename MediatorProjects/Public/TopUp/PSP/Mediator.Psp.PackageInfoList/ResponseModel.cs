using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Psp.PackageInfoList
{
    public class ResponseModel
    {
        [JsonProperty("counts")]
        public int Counts { get; set; }

        [JsonProperty("statusCode")]
        public int StatusCode { get; set; }

        [JsonProperty("statusDesc")]
        public string StatusDesc { get; set; }

        [JsonProperty("result")]
        public List<Result> Result { get; set; }

        internal async Task<string> CreateAsync(IRequestManager requestManager)
        {
            var message = await requestManager.GetThirdPartyResultMessages("SHOP", StatusCode.ToString());
            return new
            {
                message.RsCode,
                IsSuccess = message.RsCode == 1,
                Message = message.RsCode == 0 && !string.IsNullOrWhiteSpace(StatusDesc) ? StatusDesc : message.FaMessage,
                ErrorList = (object)null,
                ResultData = Result
            }.ToJson();
        }
    }

    public class Result
    {
        public int? Id { get; set; }

        public string OperatorCode { get; set; }

        public string OperatorName { get; set; }

        public string ProductCode { get; set; }

        public int? PackageTimeCode { get; set; }

        public string PackageTime { get; set; }

        public string Duration { get; set; }

        public string Traffic { get; set; }

        public string NightTraffic { get; set; }

        public string CallNetwork { get; set; }

        public int? Price { get; set; }

        public int? PriceWithTax { get; set; }

        public int? SimType { get; set; }

        public string SimTypeDesc { get; set; }

        public string Description { get; set; }

        public string ResponseDate { get; set; }

        public int? SellRate { get; set; }

        public string OtherParams { get; set; }

        public string GiftTraffic { get; set; }
    }
}

