using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Core.MatchingShebawithNationalCode
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            string iban = string.Empty;
            string referenceNumber = string.Empty;
            try
            {
                var request = await dispatcherMessage.BodyBytes.ConvertToString().XmlDeserialize<Envelope>();
                iban = request.Body.DepositIbanInquiryReceive.Message02.IBAN;
                referenceNumber = request.Body.DepositIbanInquiryReceive.Message02.RefrenceNumber;
                (bool isBadReq, int reqRsCode) = ValidateRequestModel(request);
                if (isBadReq)
                {
                    //there are different rsCode based on error :)) 
                    //var message = await requestManager.GetResultMessageByRsCode(reqRsCode);
                    dispatcherMessage.EndPointResponse = SetFailedResponse(iban, referenceNumber);
                    return;
                }

                var requestToCore = new
                {
                    Iban = request.Body.DepositIbanInquiryReceive.Message02.IBAN,
                    request.Body.DepositIbanInquiryReceive.Message02.PaymentCode,
                    request.Body.DepositIbanInquiryReceive.Message02.CodeType,
                    request.Body.DepositIbanInquiryReceive.Message02.InquiryList
                }.ToJson();
                dispatcherMessage.SetExtraValue("ReferenceNumber", request.Body.DepositIbanInquiryReceive.Message02.RefrenceNumber);
                dispatcherMessage.SetExtraValue("RequestedIBAN", request.Body.DepositIbanInquiryReceive.Message02.IBAN);
                dispatcherMessage.SetExtraValue("InquiryIbanRequest", requestToCore);
                dispatcherMessage.IsPreMediationStep = true;
            }
            catch (MediatorException ex)
            {
                logger.LogWarning( ex, "MediatorInflowExc");
                dispatcherMessage.EndPointResponse = SetFailedResponse(iban, referenceNumber);
                return;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                dispatcherMessage.EndPointResponse = SetFailedResponse(iban, referenceNumber);
                return;
            }
        }

        private (bool isBadReq, int rsCode) ValidateRequestModel(Envelope model)
        {
            if (string.IsNullOrWhiteSpace(model.Body.DepositIbanInquiryReceive.Message02.ApplicantBicCode) ||
                   string.IsNullOrWhiteSpace(model.Body.DepositIbanInquiryReceive.Message02.IBAN) ||
                   string.IsNullOrWhiteSpace(model.Body.DepositIbanInquiryReceive.Message02.RefrenceNumber) ||
                   string.IsNullOrWhiteSpace(model.Body.DepositIbanInquiryReceive.Message02.AccountType) ||
                   string.IsNullOrWhiteSpace(model.Body.DepositIbanInquiryReceive.Message02.CodeType) ||
                   (model.Body.DepositIbanInquiryReceive.Message02.InquiryList == null || model.Body.DepositIbanInquiryReceive.Message02.InquiryList?.Count == 0) ||
                   !(model.Body.DepositIbanInquiryReceive.Message02.AccountType == "01" || model.Body.DepositIbanInquiryReceive.Message02.AccountType == "02") ||
                  !(model.Body.DepositIbanInquiryReceive.Message02.CodeType == "01" || model.Body.DepositIbanInquiryReceive.Message02.CodeType == "02" || model.Body.DepositIbanInquiryReceive.Message02.CodeType == "03" || model.Body.DepositIbanInquiryReceive.Message02.CodeType == "04"))
            {
                return (true, 1038);
            }
            else if (model.Body.DepositIbanInquiryReceive.Message02.PaymentCode?.Length > 30 || model.Body.DepositIbanInquiryReceive.Message02.RefrenceNumber?.Length != 20 || model.Body.DepositIbanInquiryReceive.Message02.IBAN.Length != 26 || !model.Body.DepositIbanInquiryReceive.Message02.IBAN.Remove(0, 2).All(char.IsDigit) || !model.Body.DepositIbanInquiryReceive.Message02.IBAN.ToLower().StartsWith("ir"))
            {
                return (true, 1114);
            }
            else if ((model.Body.DepositIbanInquiryReceive.Message02.AccountType == "01" && model.Body.DepositIbanInquiryReceive.Message02.CodeType == "04") || (model.Body.DepositIbanInquiryReceive.Message02.AccountType == "02" && model.Body.DepositIbanInquiryReceive.Message02.CodeType == "01"))
            {
                return (true, 1752);
            };
            return (false, int.MinValue);
        }

        private string SetFailedResponse(string iban, string referenceNum)
        {
            return $@"<soap:Envelope xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"" xmlns:soap12=""http://www.w3.org/2003/05/soap-envelope"">
    <soap:Body>
        <DepositIbanInquiryReceiveResponse xmlns=""https://ibank.bankpasargad.com"">
            <DepositIbanInquiryReceiveResult>  
                <Message03>  
                    {(string.IsNullOrWhiteSpace(iban) ? "<RequestedIBan/>" : $"<RequestedIBan>{iban}</RequestedIBan>")}
                    {(string.IsNullOrWhiteSpace(referenceNum) ? "<ReferenceNumber/>" : $"<ReferenceNumber>{referenceNum}</ReferenceNumber>")}
                    <AccountNumber/> 
                    <AccountStatus/>
                    <PaymentCode/>
                    <PaymentCodeValid/> 
                    <AccountComment/>   
                    <AccountType/>    
                    <CodeType/>   
                    <inquiryValid/>
                    <InquiryList>
                        <AccountOwner>   
                            <FirstName/>
                            <LastName/>
                            <InquiryCode/>
                            <isValid/>
                        </AccountOwner>
                    </InquiryList>
                </Message03>               
            </DepositIbanInquiryReceiveResult>               
        </DepositIbanInquiryReceiveResponse>
    </soap:Body>
</soap:Envelope>";
        }
        private MappingMessage MappingEsbRsCodeToMatchingService(int rsCode)
        {
            switch (rsCode)
            {
                case 1038:
                case 1114:
                case 1752:
                    return new MappingMessage() { Code = "02", Message = "Invalid Request" };
                //case :
                //    return new MappingMessage() { Code = "01", Message = "Invalid IBAN" };
                //case :
                //    return new MappingMessage() { Code = "02", Message = "Invalid Request" };
                //case :
                //    return new MappingMessage() { Code = "03", Message = "Message Authentication Failed" };
                //case :
                //    return new MappingMessage() { Code = "04", Message = "Invalid Bank Bic Code" };
                //case :
                //    return new MappingMessage() { Code = "05", Message = "Destination Time Out" };
                //case :
                //    return new MappingMessage() { Code = "06", Message = "Destination Not Found" };
                //case :
                //    return new MappingMessage() { Code = "07", Message = "Invalid Destination Bank Bic Code" };
                //case :
                //    return new MappingMessage() { Code = "08", Message = "Invalid National Code" };
                //case :
                //    return new MappingMessage() { Code = "09", Message = "Invalid Shahab Code" };
                //case :
                //    return new MappingMessage() { Code = "10", Message = "Invalid Foreign Code" };
                //case :
                //    return new MappingMessage() { Code = "11", Message = "National code with wrong account type" };
                //case :
                //    return new MappingMessage() { Code = "12", Message = "National Id with wrong account type" };
                default:
                    return new MappingMessage() { Code = "02", Message = "Invalid Request" };
            }
        }
        private struct MappingMessage
        {
            public string Code { get; set; }
            public string Message { get; set; }
        }
    }
}
