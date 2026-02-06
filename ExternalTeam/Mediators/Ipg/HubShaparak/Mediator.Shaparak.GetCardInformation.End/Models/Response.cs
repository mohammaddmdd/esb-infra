using Mediator.Shaparak.GetCardInformation.End.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Shaparak.GetCardInformation.End.Models
{
    public class Response
    {
        public string trackingNumber { get; set; }
        public long registrationDate { get; set; }
        public long transactionDate { get; set; }
        public int stan { get; set; }
        public int amount { get; set; }
        public string rrn { get; set; }
        public string additionalResponseData { get; set; }
        public string cardHolderName { get; set; }
        public string approvalCode { get; set; }
        public int status { get; set; }
        public List<Errors> errors { get; set; }
        public static Response Create(string trackingNumber, long registrationDate, int status, List<Errors> errors)
        {
            return new Response
            {
                trackingNumber = trackingNumber,
                registrationDate = registrationDate,
                status = status,
                errors = errors
            };
        }
        public static Response Create(string additionalResponseData, string approvalCode, int amount, string cardHolderName, long registrationDate, string referenceNumber, int stan, int status, string trackNum, long transactionDate)
        {
            return new Response
            {
                additionalResponseData = additionalResponseData,
                approvalCode = approvalCode,
                amount = amount,
                cardHolderName = cardHolderName,
                registrationDate = registrationDate,
                rrn = referenceNumber,
                stan = stan,
                status = status,
                trackingNumber = trackNum,
                transactionDate = transactionDate,
            };
        }
    }
    public class Errors
    {
        public int errorCode { get; set; }
        public string errorDescription { get; set; }
        public string referenceName { get; set; }
        public string originalValue { get; set; }
        public string extraData { get; set; }
        public static Errors Create(int errorCode, string errorDesc, string extraData, string originalValue, string referenceName)
        {
            return new Errors
            {
                errorCode = errorCode,
                errorDescription = errorDesc,
                extraData = extraData,
                originalValue = originalValue,
                referenceName = referenceName
            };
        }
    }
    public class SwitchIpgResponse
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        public SwitchResultData ResultData { get; set; }
    }
}
