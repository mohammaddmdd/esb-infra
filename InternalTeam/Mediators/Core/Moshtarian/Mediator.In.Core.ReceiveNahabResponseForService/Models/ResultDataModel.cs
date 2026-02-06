using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.ReceiveNahabResponseForService.Models
{
    public class ResultDataModel
    {
        public List<ResultData> Result { get; set; }

        public static ResultDataModel Create(ReceivedNahabResponseVO responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                Result = responseModel.ResponseInfoList?.ReceiveNahabResponseInfo?
                .Select(x => new ResultData
                {

                    ShahabCode = x.ShahabCode,
                    CustomerNumber = x.CustomerNumber,
                    RequestStatus = x.RequestStatus,
                    RequestStatusId = x.RequestStatusId,
                    ResponseDate = x.ResponseDate,
                    ResponseTime = x.ResponseTime,
                    ErrorCode = x.ErrorCode,
                    ErrorDescription = x.ErrorDescription
                })
                .ToList()
            };
        }

        public class ResultData
        {
            public string CustomerNumber { get; set; }
            public string ErrorCode { get; set; }
            public string ErrorDescription { get; set; }
            public string RequestStatus { get; set; }
            public string RequestStatusId { get; set; }
            public string ShahabCode { get; set; }
            public string ResponseDate { get; set; }
            public string ResponseTime { get; set; }
        }
    }
}