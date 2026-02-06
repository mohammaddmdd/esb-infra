using System;
using Newtonsoft.Json;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.In.Core.IssueDocument.Result.Shared;
using Mediator.Ex.In.Core.IssueDocument.Result.Models.SubModels;

namespace Mediator.Ex.In.Core.IssueDocument.Result.Models
{
    public class EsbResult
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public EsbResultData ResultData { get; set; }

        public static EsbResult Create(Message message, InstallmentInquiryInputRequest inquiryResponse, InputRequest inputRequest, IssueDocumentInputRequest issueDocument, string bankCode)
        {
            if (message is null)
                return null;

            return new EsbResult
            {
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = EsbResultData.Create(inquiryResponse, inputRequest, issueDocument, bankCode)
            };
        }
    }
}
