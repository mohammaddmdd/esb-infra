using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.InquiryInternalCheque.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public Result ResultData { get; set; }
        public static string Set(bool isSuccess, string message, int rsCode, ResponseModel responseModel = null)
        {
            return new ResultModel
            {
                IsSuccess = isSuccess,
                Message = message,
                RsCode = rsCode,
                ResultData = responseModel == null ? null : Result.Set(responseModel)
            }.ToJson();
        }
        public class Result
        {
            public string ChequeSeri { get; set; }
            public string ChequeSerial { get; set; }
            public List<Signer> Signers { get; set; }
            public static Result Set(ResponseModel responseModel)
            {
                return new Result
                {
                    ChequeSeri = responseModel.Seri,
                    ChequeSerial = responseModel.Serial,
                    Signers = responseModel.ChequeOwnerCustomerVOList?.ChequeOwnerCustomerVO?.Select(x => new Signer
                    {
                        FirstName = x.Name,
                        LastName = x.LastName,
                        NationalCode = x.IdentificationCode,
                        Shahab = x.ShahabCode,
                        CustomerType = x.IdType
                    }).ToList(),
                };
            }
        }
        public class Signer
        {
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public string CustomerType { get; set; }
            public string NationalCode { get; set; }
            public string Shahab { get; set; }
        }
    }
}

