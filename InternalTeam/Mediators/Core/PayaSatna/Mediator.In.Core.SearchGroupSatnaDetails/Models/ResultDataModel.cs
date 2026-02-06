using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.SearchGroupSatnaDetails.Models
{
    public class ResultDataModel
    {
        public string Count { get; set; }
        public List<ResultData> SearchGroupSatna { get; set; }

        public static ResultDataModel Create(ResponseModel responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                Count = responseModel.Count,
                SearchGroupSatna = responseModel.SatnaAsyncGroupC2CServiceVO?.SearchAsyncGroupC2CServiceVO?
                .Select(item => new ResultData
                {
                    UserReferenceNumber = item.UserReferenceNumber,
                    Amount = item.Cost,
                    DestinationIban = item.RecieverDepositNumber,
                    TransactionId = item.TransactionId,
                    StatusValue = item.StatusValue,
                    IsSuccess = item.IsSuccess,
                    TransactionCode = item.TransactionCode
                }).ToList()
            };
        }

        public class ResultData
        {
            public string UserReferenceNumber { get; set; }
            public string Amount { get; set; }
            public string DestinationIban { get; set; }
            public string TransactionId { get; set; }
            public string StatusValue { get; set; }
            public bool IsSuccess { get; set; }
            public string TransactionCode { get; set; }
        }
    }
}