using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System;
using System.Linq;
using System.Threading.Tasks;
using Polly;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System.IO;
using System.Xml.Linq;
using System.Globalization;

namespace Mediator.CI.TransferSatnaReq
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var xmlElement = XElement.Load(new MemoryStream(dispatcherMessage.BodyBytes));
            var requestItem = new satnaRequest(xmlElement);
            if (!requestItem.IsValid())
            {
                dispatcherMessage.EndPointResponse = ErrorMessage("مقادیر وارد شده نامعتبر است");
                dispatcherMessage.FlowState = false;
                return;
            }

            var sequenceNumber = xmlElement.GetXmlPropValue("sequence");
            var transactionDate = xmlElement.GetXmlPropValue("transactionDate");

            var tidResponse = await requestManager.GenerateTransactionIdBySpecialNumber(dispatcherMessage.Client, sequenceNumber + "/" + transactionDate);
            if (!tidResponse.IsSuccess)
            {
                var message = await requestManager.GetResultMessageByRsCode(0);
                dispatcherMessage.EndPointResponse = ErrorMessage(message.FaMessage);
                dispatcherMessage.FlowState = false;
                return;
            }

            var getTran = await dispatcherMessage.GetTransactionIdVer02(tidResponse.TrxId);
            if (!getTran.IsSuccess)
            {
                var message = await requestManager.GetResultMessageByRsCode(getTran.RsCode);
                dispatcherMessage.EndPointResponse = ErrorMessage(message.FaMessage);
                dispatcherMessage.FlowState = false;
                return;
            }

            dispatcherMessage.SetExtraValue("sequenceNumber", sequenceNumber);

            var mediatorOptions = dispatcherMessage.ApiOptions;
            var username = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
            var password = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];
            var coreHttpUsecaseRunnerUrl = mediatorOptions["CoreHttpUsecaseRunnerUrl"];
            var originBankCodes = mediatorOptions["OriginBankCodes"].Split(',');

            requestItem.TransactionId = getTran.RequestTransactionId;
            var transactiondate = requestItem.transactionDate.Insert(4, "/").Insert(7, "/");
            var isSourceBankCustomer = IsSourceBankCustomer(originBankCodes, requestItem.sourceIBAN);
            dispatcherMessage.X_Www_Form_Urlencoded_Content =
                $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                <list version=""2"">
                    <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                        <usecase name=""register-c2c-message"" transactionId=""{requestItem.TransactionId}"">
                            <parameter type=""constant"" value="""" key=""senderReturnDepositNumber""/>
                            <parameter type=""constant"" value="""" key=""senderCustomerNumber""/>
                            <parameter type=""constant"" value=""{requestItem.transactionAmount}"" key=""cost""/>
                            <parameter type=""constant"" value=""IRR"" key=""currencyId""/>
                            <parameter type=""constant"" value=""{requestItem.destinationLastName}"" key=""recieverFamilyNameOrCompanyName""/>
                            <parameter type=""constant"" value=""{requestItem.destinationFirstName}"" key=""recieverNameOrCompanyType""/>
                            <parameter type=""constant"" value=""{requestItem.destinationIBAN.Substring(5, 2)}"" key=""destBankCode""/>
                            <parameter type=""constant"" value=""{requestItem.destinationIBAN}"" key=""destDepositNumber""/>
                            <parameter type=""constant"" value=""{requestItem.specialNumber}"" key=""instructionId""/>
                            <parameter type=""constant"" value=""123"" key=""detail""/>
                            <parameter type=""constant"" value=""{isSourceBankCustomer}"" key=""isMember""/>
                            <parameter type=""constant"" value=""save-document"" key=""dispatchArgument""/>
                            <parameter type=""constant"" value=""{transactiondate}"" key=""dueDate""/>
                            <parameter type=""constant"" value=""{requestItem.sourceIBAN}"" key=""senderDepositNumber""/>
                            <parameter type=""constant"" value=""19"" key=""detailType""/>
                        </usecase>
                    </usecases>
                </list>";

            dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
            dispatcherMessage.EndPointModel.EndPointUri = coreHttpUsecaseRunnerUrl;
            dispatcherMessage.SetExtraValue("TransactionObject", requestItem);

            var satnaDetail = new SatnaTransaction
            {
                TransactionId = getTran.TransactionId,
                Branch = currentBranch,
                SpecialNumber = requestItem.specialNumber,
                SourceDepositNumber = requestItem.sourceIBAN,
                Amount = requestItem.transactionAmount.ToString(),
                NationalCode = requestItem.destinationNationalCode?.PadLeft(10,'0'),
                FullName = requestItem.destinationFirstName + "," + requestItem.destinationLastName,
                DestAccount = requestItem.destinationIBAN,
                Date = transactiondate,
                DepositIBAN = requestItem.sourceIBAN,
                DestinationIBAN= requestItem.destinationIBAN,
                IsAutoVerify = true
            };

            dispatcherMessage.Transactions.Add(new Transaction<SatnaTransaction>(getTran.TransactionId, dispatcherMessage.ClientId, satnaDetail, TransactionKind.Satna));
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            GeneralVO result = null;
            await Policy<GeneralVO>
              .Handle<InvalidOperationException>()
              .FallbackAsync(async (cancellationToken) => result = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
              .ExecuteAsync(async () => result = await dispatcherMessage.EndPointResponse.XmlDeserialize<C2CReturnVO>());
            var message = await requestManager.GetThirdPartyResultMessages("Core", result.rsCode);
            var transaction = dispatcherMessage.Transactions.Last();
            var transactionObject = (SatnaTransaction)transaction.TransactionObject;

            if (message.RsCode == 1)
            {
                var coreDate = result?.responseDateTime?.Replace("/", "")?.Substring(0, 8);
                var coreTime = result?.responseDateTime?.Substring(11)?.Replace(":", "")?.Replace(".", "");
                var sequenceNumber = dispatcherMessage.GetExtraValue<string>("sequenceNumber");

                dispatcherMessage.EndPointResponse = $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                           <S:Header>
                              <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAAM+ABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwOTIwLjYyMwAdd2VibG9naWMuYXBwLkhvc3RzQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDQxNy41MjIAJndlYmxvZ2ljLmFwcC5BY2NvdW50TWFuYWdlckFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODA4MjkuOTgzACV3ZWJsb2dpYy5hcHAuUGF5YVNhdG5hSG9zdEFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAALMTM5NzA3MjEuNjgAGndlYmxvZ2ljLmFwcC5HTEFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAALMTM5NzEyMTguODcALHdlYmxvZ2ljLmFwcC5XZWJTZXJ2aWNlQnJhbmNoR2F0ZUFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODEwMDIuMzI5ABt3ZWJsb2dpYy5hcHAuQ0lGQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDgxMy41ODkAIndlYmxvZ2ljLmFwcC5Mb2dTZXJ2aWNlQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAsxMzk3MTAwMi43NwAnd2VibG9naWMuYXBwLlRyYW5zZmVyTWFuYWdlckFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODAyMTAuNDgzAAA=</WorkContext>
                           </S:Header>
                           <S:Body>
                              <ns0:transferBySatnaResponse xmlns:ns0=""http://ws/"">
                                 <return>
                                    <actualAmount>0</actualAmount>
                                    <availableAmount>0</availableAmount>
                                    <coreDate>{coreDate}</coreDate>
                                    <coreTime>{coreTime}</coreTime>
                                    <payaSatnaTraceNumber>{sequenceNumber}</payaSatnaTraceNumber>
                                    <traceNumber>{sequenceNumber}</traceNumber>
                                 </return>
                              </ns0:transferBySatnaResponse>
                           </S:Body>
                        </S:Envelope>";
                
                var satnaResult = (C2CReturnVO)result;
                transactionObject.TransactionCode = satnaResult.transactionCode;
                transactionObject.UserReferenceNumber = satnaResult.userReferenceNumber.ToString();
                transactionObject.Date = result.responseDateTime;           
            }
            else
            {
                dispatcherMessage.EndPointResponse = ErrorMessage(result.errorMessage);
                dispatcherMessage.FlowState = false;
            }
            transactionObject.IsSuccess = message.RsCode == 1;
            transactionObject.ErrorCode = result.rsCode;
            transactionObject.Message = result.errorMessage;
            transaction.RsCode = message.RsCode;
            dispatcherMessage.ContentType = "text/xml; charset=utf-8";
        }

        private static bool IsSourceBankCustomer(string[] bankCodes, string ibanString)
        {
            return bankCodes.Contains(ibanString.Substring(4, 3));
        }

        private string ErrorMessage(string errorMessage)
        {
            var datetime = DateTime.Now;
            var pc = new PersianCalendar();
            var coreDate = $"{pc.GetYear(datetime)}{pc.GetMonth(datetime).ToString().PadLeft(2, '0')}{pc.GetDayOfMonth(datetime).ToString().PadLeft(2, '0')}";
            var coreTime = $"{pc.GetHour(datetime).ToString().PadLeft(2, '0')}{pc.GetMinute(datetime).ToString().PadLeft(2, '0')}{pc.GetSecond(datetime).ToString().PadLeft(2, '0')}";
            return $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                <S:Header>
                <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXdpACx3ZWJsb2dpYy5hcHAuV2ViU2VydmljZUJyYW5jaEdhdGVBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgxMDAyLjMyOQAA</WorkContext>
                </S:Header>
                <S:Body>
                    <ns0:Fault xmlns:ns1=""http://www.w3.org/2003/05/soap-envelope"" xmlns:ns0=""http://schemas.xmlsoap.org/soap/envelope/"">
                             <faultcode>ns0:Server</faultcode>
                             <faultstring>entities.GateException</faultstring>
                             <detail>
                                <ns0:GateException xmlns:ns0=""http://ws/"">
                                   <description/>
                                   <errorCode>12012</errorCode>
                                   <errorMessage>{errorMessage}</errorMessage>
                                   <exceptionDate>{coreDate}</exceptionDate>
                                   <exceptionTime>{coreTime}</exceptionTime>
                                   <refId/>
                                </ns0:GateException>
                             </detail>
                          </ns0:Fault>
                   </S:Body>
                </S:Envelope>";
        }
    }
}
