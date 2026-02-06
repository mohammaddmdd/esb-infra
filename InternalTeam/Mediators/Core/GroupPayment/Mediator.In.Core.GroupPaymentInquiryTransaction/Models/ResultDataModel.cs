using System;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;

namespace Mediator.In.Core.GroupPaymentInquiryTransaction.Models
{
    public class ResultDataModel
    {
        public string TransactionStatus { get; set; }
        public List<ErrorItem>? RecordErrorsList { get; set; }
        public int? RsCode { get; set; }
        public string ErrorMessage { get; set; }
        public Result Result { get; set; }
        public static ResultDataModel Create(ResponseModel responseModel)
        {
            if (responseModel == null)
                return null;
            else
            {
                List<ProgressState> stateList = new List<ProgressState> { ProgressState.Init, ProgressState.Downloaded, ProgressState.Loaded, ProgressState.InfoInserted };
                string transactionStatus = string.Empty;

                if (responseModel.TransactionStatus == TransactionState.Failed)
                    transactionStatus = Enum.GetName(typeof(TransactionState), responseModel.TransactionStatus);
                else
                {
                    if (stateList.Contains(responseModel.ProgressState))
                        transactionStatus = "Processing";
                    else
                        transactionStatus = Enum.GetName(typeof(ProgressState), responseModel.ProgressState);
                }

                return new ResultDataModel
                {
                    TransactionStatus = transactionStatus,
                    RsCode = responseModel.TransactionStatus == TransactionState.Failed ? (int?)responseModel.RsCode.ToSafeInt() : null,
                    ErrorMessage = responseModel.TransactionStatus == TransactionState.Failed ? responseModel.Message : null,
                    RecordErrorsList = responseModel.RecordErrorsList!=null? responseModel.RecordErrorsList.JsonDeserialize<List<ErrorItem>>():null,
                    Result = null

                };
            }
        }
    }

    public class Result
    {
    }
}
