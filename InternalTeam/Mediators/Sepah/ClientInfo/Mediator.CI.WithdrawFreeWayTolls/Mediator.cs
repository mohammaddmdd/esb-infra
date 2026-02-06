using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;
using System.Xml.Linq;
using System.IO;
using Polly;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System.Linq;

namespace Mediator.CI.WithdrawFreeWayTolls
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var content = dispatcherMessage.GetExtraValue<byte[]>(dispatcherMessage.GetMediatorName());
                content = content ?? dispatcherMessage.BodyBytes;
                var xmlElement = XElement.Load(new MemoryStream(content));

                if (IsBadRequest(xmlElement))
                {
                    var message = await requestManager.GetResultMessageByRsCode(1038);
                    dispatcherMessage.EndPointResponse = GenerateErrorMessage(message.FaMessage);
                    dispatcherMessage.FlowState = false;
                    dispatcherMessage.ContentType = "text/xml; charset=utf-8";
                    return;
                }

                var getTran = await dispatcherMessage.GetTransactionId();
                if (!getTran.IsSuccess)
                {
                    var message = await requestManager.GetResultMessageByRsCode(getTran.RsCode);
                    dispatcherMessage.EndPointResponse = GenerateErrorMessage(message.FaMessage);
                    dispatcherMessage.ContentType = "text/xml;charset=utf-8";
                    dispatcherMessage.FlowState = false;
                    return;
                }

                var request = new WithdrawTollsRequest
                {
                    DestinationIBAN = xmlElement.GetXmlPropValue("destinationIBAN"),
                    OptionalDescription = xmlElement.GetXmlPropValue("optionalDescription"),
                    SourceCardNumber = xmlElement.GetXmlPropValue("sourceCardNumber"),
                    TransactionAmount = xmlElement.GetXmlPropValue("transactionAmount"),
                    TransactionDate = xmlElement.GetXmlPropValue("transactionDate"),
                    TransactionTime = xmlElement.GetXmlPropValue("transactionTime"),
                    TransactionId = getTran.TransactionId,
                    SequenceNumber = xmlElement.GetXmlPropValue("sequence")
                };

                dispatcherMessage.SetExtraValue("SequenceNumber", request.SequenceNumber);

                if (!await requestManager.InsertTransactionMapping(getTran.TransactionId, request.SequenceNumber, dispatcherMessage.ClientId, request.TransactionDate))
                {
                    dispatcherMessage.EndPointResponse = GenerateErrorMessage("اطلاعات تراکنش تکراری است");
                    dispatcherMessage.ContentType = "text/xml; charset=utf-8";
                    dispatcherMessage.FlowState = false;
                    return;
                }

                var cmsResultString = dispatcherMessage.GetExtraValue<string>("getCardInfo".ToUpperInvariant() + dispatcherMessage.GetMediatorName());
                var cmsResult = cmsResultString.JsonDeserialize<CardInfoVO>();

                var ibanInfoContent = dispatcherMessage.GetExtraValue<string>("ibanInfo".ToUpperInvariant() + dispatcherMessage.GetMediatorName());
                var ibanInfo = ibanInfoContent.JsonDeserialize<InquiryReturnVO>();

                var mediatorOptions = dispatcherMessage.ApiOptions;
                var username = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
                var password = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
                var ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
                var currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];
                var transactiondate = request.TransactionDate.Insert(4, "/").Insert(7, "/");

                dispatcherMessage.X_Www_Form_Urlencoded_Content = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                            <list version=""2"">
                                <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                    <usecase name=""register-ct-request"" transactionId=""{getTran.RequestTransactionId}"">
                                        <parameter key=""senderReturnDepositNumber"" value="""" type=""constant""/>
                                        <parameter key=""sourceDepositNumber"" value=""{cmsResult.ResultData.MainAccountNumber}"" type=""constant""/>
                                        <parameter key=""customerNumber"" value="""" type=""constant""/>
                                        <parameter key=""melliCode"" value="""" type=""constant""/>
                                        <parameter key=""receiverName"" value=""{ibanInfo.ResultData?.FirstName} {ibanInfo.ResultData?.LastName}"" type=""constant""/>
                                        <parameter key=""destBankCode"" value="""" type=""constant""/>
                                        <parameter key=""destIBAN"" value=""{request.DestinationIBAN}"" type=""constant""/>
                                        <parameter key=""dueDate"" value=""{transactiondate}"" type=""constant""/>
                                        <parameter key=""sourceTMBillNumber"" value="""" type=""constant""/>
                                        <parameter key=""amount"" value=""{request.TransactionAmount}"" type=""constant""/>
                                        <parameter key=""transactionChannelType"" value=""INTERNET"" type=""constant""/>
                                        <parameter key=""autoConfirmRequest"" value=""false""  type=""constant""/>
                                        <parameter key=""comment"" value=""انتقال وجه پایا"" type=""constant""/>
                                        <parameter key=""srcComment"" value="""" type=""constant""/>
                                        <parameter key=""destComment"" value="""" type=""constant""/>
                                        <parameter key=""address"" value=""address"" type=""constant""/>
                                        <parameter key=""phoneNumber"" value="""" type=""constant""/>
                                        <parameter key=""mobileNumber"" value="""" type=""constant""/>
                                        <parameter key=""transactionBillNumber"" value="""" type=""constant""/>
                                        <parameter key=""detailType""  value=""13"" type=""constant""/>
                                    </usecase>
                                </usecases>
                            </list>";
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                var payaDetail = new PayaTransaction
                {
                    TransactionId = getTran.TransactionId,
                    Branch =currentBranch,
                    SourceDepositNumber = request.SourceCardNumber,
                    Amount = request.TransactionAmount,
                    FullName = ibanInfo.ResultData?.FirstName + " " + ibanInfo.ResultData?.LastName,
                    DestAccount = request.DestinationIBAN,
                    DestinationIBAN = request.DestinationIBAN,
                    IsAutoVerify = true
                };

                dispatcherMessage.Transactions.Add(new Transaction<PayaTransaction>(getTran.TransactionId, dispatcherMessage.ClientId, payaDetail,TransactionKind.Paya));
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message);
                dispatcherMessage.EndPointResponse = GenerateErrorMessage((await requestManager.GetResultMessageByRsCode(0)).FaMessage);
                dispatcherMessage.ContentType = "text/xml; charset=utf-8";
                dispatcherMessage.FlowState = false;
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            GeneralVO result = null;
            await Policy<GeneralVO>
              .Handle<InvalidOperationException>()
              .FallbackAsync(async (cancellationToken) => result = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
              .ExecuteAsync(async () => result = await dispatcherMessage.EndPointResponse.XmlDeserialize<ACHCreditTransferRegistrationVO>());

            var message = await requestManager.GetThirdPartyResultMessages("Core", result.rsCode);
            var transaction = dispatcherMessage.Transactions.Last();
            var transactionObject = (PayaTransaction)transaction.TransactionObject;

            if (message.RsCode == 1)
            {
                var sequenceNumber = dispatcherMessage.GetExtraValue<string>("SequenceNumber");
                var coreDate = result?.responseDateTime?.Replace("/", "").Substring(0, 8).ToZeroDefault();
                var coreTime = result?.responseDateTime?.Substring(11)?.Replace(":", "")?.Replace(".", "").ToZeroDefault();
                dispatcherMessage.EndPointResponse = $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                    <S:Header>
                        <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAALVABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwOTIwLjYyMwAdd2VibG9naWMuYXBwLkhvc3RzQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDQxNy41MjIAGndlYmxvZ2ljLmFwcC5HTEFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAALMTM5NzEyMTguODcALHdlYmxvZ2ljLmFwcC5XZWJTZXJ2aWNlQnJhbmNoR2F0ZUFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODEwMDIuMzI5ABt3ZWJsb2dpYy5hcHAuQ0lGQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDgxMy41ODkAIndlYmxvZ2ljLmFwcC5Mb2dTZXJ2aWNlQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAsxMzk3MTAwMi43NwAnd2VibG9naWMuYXBwLlRyYW5zZmVyTWFuYWdlckFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODAyMTAuNDgzABx3ZWJsb2dpYy5hcHAuQkNNU0FwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5NjEwMTYuMjM4AAA=</WorkContext>
                    </S:Header>
                    <S:Body>
                      <ns0:withdrawFreeWayTollsFromSepahCardResponse xmlns:ns0=""http://ws/"">
                         <return>
                            <actualAmount>0</actualAmount>
                            <availableAmount>0</availableAmount>
                            <coreDate>{coreDate}</coreDate>
                            <coreTime>{coreTime}</coreTime>
                            <traceNumber>{sequenceNumber}</traceNumber>
                         </return>
                      </ns0:withdrawFreeWayTollsFromSepahCardResponse>
                    </S:Body>
                </S:Envelope>";
                ACHCreditTransferRegistrationVO payaResult = (ACHCreditTransferRegistrationVO)result;
                transactionObject.TransactionCode = payaResult.transactionCode;
                transactionObject.EndToEndId = payaResult.cts.CTRequestReturnResult.endToEndId;
            }
            else
            {
                dispatcherMessage.EndPointResponse = GenerateErrorMessage(result.errorMessage);
                dispatcherMessage.FlowState = false;
            }
            transactionObject.IsSuccess = message.RsCode == 1;
            transactionObject.ErrorCode = result.rsCode;
            transactionObject.Message = result.errorMessage;
            transaction.RsCode = message.RsCode;
            dispatcherMessage.ContentType = "text/xml; charset=utf-8";
        }

        private bool IsBadRequest(XElement model)
        {
            return string.IsNullOrWhiteSpace(model.GetXmlPropValue("gateIndex")) ||
                   string.IsNullOrWhiteSpace(model.GetXmlPropValue("gateType")) ||
                   string.IsNullOrWhiteSpace(model.GetXmlPropValue("userName")) ||
                   string.IsNullOrWhiteSpace(model.GetXmlPropValue("userPassword")) ||
                   string.IsNullOrWhiteSpace(model.GetXmlPropValue("sequence")) ||
                   model.GetXmlPropValue("sequence")?.Length > 8 ||
                   string.IsNullOrWhiteSpace(model.GetXmlPropValue("sourceCardNumber")) ||
                   string.IsNullOrWhiteSpace(model.GetXmlPropValue("transactionDate")) ||
                   string.IsNullOrWhiteSpace(model.GetXmlPropValue("transactionTime")) ||
                   string.IsNullOrWhiteSpace(model.GetXmlPropValue("transactionAmount"));
        }

        private string GenerateErrorMessage(string errorMessage)
        {
            return $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                    <S:Header>
                        <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAALVABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwOTIwLjYyMwAdd2VibG9naWMuYXBwLkhvc3RzQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDQxNy41MjIAGndlYmxvZ2ljLmFwcC5HTEFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAALMTM5NzEyMTguODcALHdlYmxvZ2ljLmFwcC5XZWJTZXJ2aWNlQnJhbmNoR2F0ZUFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODEwMDIuMzI5ABt3ZWJsb2dpYy5hcHAuQ0lGQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDgxMy41ODkAIndlYmxvZ2ljLmFwcC5Mb2dTZXJ2aWNlQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAsxMzk3MTAwMi43NwAnd2VibG9naWMuYXBwLlRyYW5zZmVyTWFuYWdlckFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODAyMTAuNDgzABx3ZWJsb2dpYy5hcHAuQkNNU0FwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5NjEwMTYuMjM4AAA=</WorkContext>
                    </S:Header>
                   <S:Body>
                      <ns0:withdrawFreeWayTollsFromSepahCardResponse xmlns:ns0=""http://ws/"">
                         <return>
                            <errorMessageList>
                               <description>{errorMessage}</description>
                               <errorCode>UNSUCCESSFUL</errorCode>
                            </errorMessageList>
                         </return>
                      </ns0:withdrawFreeWayTollsFromSepahCardResponse>
                   </S:Body>
                </S:Envelope>";
        }
    }
}
