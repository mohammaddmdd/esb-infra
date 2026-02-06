using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Linq;
using Microsoft.Extensions.Logging;

namespace Mediator.In.InquiryOtherBankIbanInfo.Start.Models
{
    public class OutputRequestModel
    {
        public string Iban { get; set; }
        public string PaymentCode { get; set; }
        public string ApplicantBicCode { get; set; }
        public string OriginalKey { get; set; }
        public string SecurityTicket { get; set; }
        public string Amount { get; set; }


        public static void SetEndPointAndCreateBodyByte(DispatcherMessage dispatcherMessage, InputRequestModel inputRequestModel, ILogger logger)
        {
            var shebaBankId = inputRequestModel.Iban.Substring(4, 3);
            dispatcherMessage.ApiOptions.TryGetValue("EdghamBankCodes", out var edghamBankCodes);
            dispatcherMessage.ApiOptions.TryGetValue("BankId", out var bankId);
            var requestorBankId = !string.IsNullOrEmpty(bankId) ? bankId : edghamBankCodes;
            if (shebaBankId == requestorBankId)
            {
                logger.LogInformation("DepositIbanInquiryReceive Service called");
                dispatcherMessage.SecondaryBodyBytes = new { Iban = inputRequestModel.Iban, PaymentCode = inputRequestModel.PaymentId }.ToJson().ConvertToBytes();

                dispatcherMessage.EndPointModel.EndPointUri += "Api/DepositIbanInquiryReceive";
                dispatcherMessage.SetExtraValue("ServiceCallName", "DepositIbanInquiryReceive");

            }
            else
            {
                logger.LogInformation("AcquirerInquiryIban Service called");

                var applicantBicCode = dispatcherMessage.ApiOptions["ApplicantBicCodes"].Split(",")
               .Select(map => map.SplitString(":"))
           .ToDictionary(d => d[0], d => int.Parse(d[1])).First(x => x.Value == requestorBankId.ToSafeInt()).Key;

                dispatcherMessage.SecondaryBodyBytes = new OutputRequestModel
                {
                    Iban = inputRequestModel.Iban,
                    PaymentCode = inputRequestModel.PaymentId,
                    ApplicantBicCode = !string.IsNullOrEmpty(inputRequestModel.ApplicantBicCode) ? inputRequestModel.ApplicantBicCode : applicantBicCode,
                    OriginalKey = inputRequestModel.OriginalKey,
                    SecurityTicket = inputRequestModel.SecurityTicket,
                    Amount = inputRequestModel.Amount
                }.ToJson().ConvertToBytes();

                dispatcherMessage.EndPointModel.EndPointUri += "CbiRest/AcquirerInquiryIban";
                dispatcherMessage.SetExtraValue("ServiceCallName", "AcquirerInquiryIban");

            }
        }
    }
}
