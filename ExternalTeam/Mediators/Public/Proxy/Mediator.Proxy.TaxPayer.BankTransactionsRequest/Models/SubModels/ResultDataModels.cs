using Mediator.Proxy.TaxPayer.BankTransactionsRequest.Shared;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;

namespace Mediator.Proxy.TaxPayer.BankTransactionsRequest.Models.SubModels
{
    public class ResultData
    {

        public long Id { get; set; }

        public string FromDate { get; set; }

        public string ToDate { get; set; }

        public string NationalId { get; set; }

        public string NameFamily { get; set; }

        public string PersonType { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public bool IsSuccess { get; set; }

        public object Data { get; set; }

        public List<DescriptionResult> DescriptionResults { get; set; }

        public static ResultData Set(DataInputRequest dataInputRequest, Message message, ResponseDetail responseDetail = null)
        {
            if (message is null)
                return null;

            return new ResultData
            {
                NameFamily = dataInputRequest.Nf,
                Id = dataInputRequest.Id.Value,
                ToDate = dataInputRequest.To,
                FromDate = dataInputRequest.Fr,
                PersonType = dataInputRequest.Pt,
                NationalId = dataInputRequest.Nid,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = message.RsCode == (int)RsCodeType.Success || message.RsCode == (int)RsCodeType.RecordNotFoundGeneral,
                Data = responseDetail.ResultData != null ? responseDetail.ResultData : null,
            };
        }

        public static ResultData Set(ResultDetails resultDetails, Message message)
        {
            if (message is null)
                return null;

            return new ResultData
            {
                NameFamily = string.Empty,
                Id = resultDetails.Id.Value,
                ToDate = resultDetails.To,
                FromDate = resultDetails.Fr,
                PersonType = string.Empty,
                NationalId = resultDetails.Nid,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = message.RsCode == (int)RsCodeType.Success || message.RsCode == (int)RsCodeType.RecordNotFoundGeneral,
                Data = null,
                DescriptionResults = resultDetails.Dsc
            };
        }
    }
}
