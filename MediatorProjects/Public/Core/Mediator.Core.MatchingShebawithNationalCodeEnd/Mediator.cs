using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Xml.Linq;

namespace Mediator.Core.MatchingShebawithNationalCodeEnd
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var responseBody = dispatcherMessage.GetExtraValue<string>("InquiryIbanResponse");
                if (string.IsNullOrEmpty(responseBody))
                {
                    dispatcherMessage.EndPointResponse = SetFailedResponse(dispatcherMessage);
                    return;
                }
                var response = responseBody.JsonDeserialize<ResponseModel>();
                var referenceNumber = dispatcherMessage.GetExtraValue<string>("ReferenceNumber");
                if (response.RsCode == 1 && response.ResultData != null)
                {
                    StringBuilder builder = new StringBuilder();
                    foreach (var item in response.ResultData.InquiryList)
                    {
                        builder.Append($@"
                        <AccountOwner>   
                            <FirstName>{item.FirstName}</FirstName>
                            <LastName>{item.LastName}</LastName>
                            <InquiryCode>{item.InquiryCode}</InquiryCode>
                            <isValid>{item.IsValid}</isValid>
                        </AccountOwner>");
                    }
                    dispatcherMessage.EndPointResponse = $@"<soap:Envelope xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"" xmlns:soap12=""http://www.w3.org/2003/05/soap-envelope"">
    <soap:Body>
        <DepositIbanInquiryReceiveResponse xmlns=""https://ibank.bankpasargad.com"">
            <DepositIbanInquiryReceiveResult>  
                <Message03>  
                    <RequestedIBan>{response.ResultData.Iban}</RequestedIBan>  
                    <ReferenceNumber>{referenceNumber}</ReferenceNumber>  
                    <AccountNumber>{response.ResultData.DepositNumber}</AccountNumber>  
                    <AccountStatus>{response.ResultData.AccountStatus}</AccountStatus>  
                    <PaymentCode>{response.ResultData.PaymentCode}</PaymentCode>  
                    <PaymentCodeValid>{(response.ResultData.PaymentCodeValid ? 1 : 0)}</PaymentCodeValid>  
                    <AccountComment>{response.ResultData.AccountComment}</AccountComment>     
                    <AccountType>{response.ResultData.AccountType}</AccountType>     
                    <CodeType>{response.ResultData.CodeType}</CodeType>     
                    <inquiryValid>{response.ResultData.InquiryValid}</inquiryValid>
                    <InquiryList>{builder}
                    </InquiryList>
                </Message03>               
            </DepositIbanInquiryReceiveResult>               
        </DepositIbanInquiryReceiveResponse>
    </soap:Body>
</soap:Envelope>";
                }
                else
                {
                    dispatcherMessage.EndPointResponse = SetFailedResponse(dispatcherMessage);
                }
            }
            catch (MediatorException ex)
            {
                logger.LogWarning(ex,"MediatorInflowExc");
                dispatcherMessage.EndPointResponse = SetFailedResponse(dispatcherMessage);
                return;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                dispatcherMessage.EndPointResponse = SetFailedResponse(dispatcherMessage);
                return;
            }
        }
        private string SetFailedResponse(DispatcherMessage dispatcherMessage)
        {
            var IBAN = dispatcherMessage.GetExtraValue<string>("RequestedIBAN");
            var referenceNumber = dispatcherMessage.GetExtraValue<string>("ReferenceNumber");
            return $@"<soap:Envelope xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"" xmlns:soap12=""http://www.w3.org/2003/05/soap-envelope"">
    <soap:Body>
        <DepositIbanInquiryReceiveResponse xmlns=""https://ibank.bankpasargad.com"">
            <DepositIbanInquiryReceiveResult>  
                <Message03>  
                    {(string.IsNullOrWhiteSpace(IBAN) ? "<RequestedIBan/>" : $"<RequestedIBan>{IBAN}</RequestedIBan>")}
                    {(string.IsNullOrWhiteSpace(referenceNumber) ? "<ReferenceNumber/>" : $"<ReferenceNumber>{referenceNumber}</ReferenceNumber>")}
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
                case 1:
                    return new MappingMessage() { Code = "00", Message = "بدون خطا" };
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
