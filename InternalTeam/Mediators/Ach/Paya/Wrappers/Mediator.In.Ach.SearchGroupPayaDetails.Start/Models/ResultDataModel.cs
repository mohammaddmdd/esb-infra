using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Ach.SearchGroupPayaDetails.Start.Models
{
    public class ResultDataModel
    {
        public List<ResultSearchGroupPaya> SearchGroupPaya { get; set; }

        public static ResultDataModel Create(ResponseModel responseModel)
        {
            if (responseModel == null || responseModel.ResultData == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                SearchGroupPaya = responseModel.ResultData
                .Select(item => new ResultSearchGroupPaya
                {
                    EndNew = item.RefrenceNumber,
                    Amount = item.Amount,
                    DestinationIban = item.DestinationIban,
                    TransactionId = item.TransactionNumber,
                    NewFormatState = item.NewFormatState,
                    IsSuccess = responseModel.IsSuccess.ToString(),
                    SrcTMBillNumber = item.SrcTMBillNumber,
                }).ToList(),
            };
        }
    }

    public class ResultSearchGroupPaya
    {
        public string EndNew { get; set; }
        public string Amount { get; set; }
        public string DestinationIban { get; set; }
        public string TransactionId { get; set; }
        public string NewFormatState { get; set; }
        public string IsSuccess { get; set; }
        public string SrcTMBillNumber { get; set; }
    }
}