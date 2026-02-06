using System;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Xml;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;

namespace Mediator.BranchGateWebService.GetStatemantInstallmentsContract
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestContent = dispatcherMessage.BodyBytes.ConvertToString();
                var requestObject = requestContent.JsonDeserialize<RequestObject>();

                var mediatorOptions = await requestManager.GetMediatorServiceOptions();
                var sepahUsername = mediatorOptions["SepahUsername"];
                var sepahPassword = mediatorOptions["SepahPassword"];
                var gateIndex = mediatorOptions["SepahGateIndex"];
                var gateType = mediatorOptions["SepahGateType"];
                var sequence = (await cacheService.GetSequenceNumber()).ToString().PadLeft(8, '0');
                var sendingXml =
                $@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:ws=""http://ws/"">
                       <soapenv:Header/>
                          <soapenv:Body>
                             <ws:getStatemantInstallmentsContract>
                                <clientInfo>
                                   <gateIndex>{gateIndex}</gateIndex>
                                   <gateType>{gateType}</gateType>
                                   <sequence>{sequence}</sequence>
                                   <userCredentials>
                                      <userName>{sepahUsername}</userName>
                                      <userPassword>{sepahPassword}</userPassword>
                                   </userCredentials>
                                </clientInfo>
                                <branchCode>{requestObject.BranchCode}</branchCode>
                                <contractNum>{requestObject.ContractNum}</contractNum>
                                <accountNumber>{requestObject.ShebaNumber}</accountNumber>
                             </ws:getStatemantInstallmentsContract>
                          </soapenv:Body>
                    </soapenv:Envelope>";

                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.EndPointModel.MethodName = "";
                dispatcherMessage.SecondaryBodyBytes = Encoding.UTF8.GetBytes(sendingXml);
                dispatcherMessage.ContentType = "text/xml; charset=utf-8";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch(exception.Message, exception);
                throw new MediatorException(exception.Message, 0);
            }

        }
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var result = string.Empty;
            //dispatcherMessage.EndPointResponse=$@"<?xml version=""1.0"" encoding=""UTF-8""?><S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/""><S:Header><WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAAHZABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwOTIwLjYyMwAjd2VibG9naWMuYXBwLkNyZWRpdHNIb3N0QXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDYyMS41MTUALHdlYmxvZ2ljLmFwcC5XZWJTZXJ2aWNlQnJhbmNoR2F0ZUFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODEwMDIuMzI5ACJ3ZWJsb2dpYy5hcHAuTG9nU2VydmljZUFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAALMTM5NzEwMDIuNzcAJndlYmxvZ2ljLmFwcC5DcmVkaXRzTWFuYWdlckFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODA3MTUuMjY4AAA=</WorkContext></S:Header><S:Body><ns0:getStatemantInstallmentsContractResponse xmlns:ns0=""http://ws/""><return><amountOfInstallment>16154351</amountOfInstallment><gateType>BRANCH</gateType><installmentPaymentDate>13960808</installmentPaymentDate><installmentPaymentStatus>SETTLEMENT</installmentPaymentStatus><maturityDate>13960723</maturityDate></return><return><amountOfInstallment>16154351</amountOfInstallment><gateType>BRANCH</gateType><installmentPaymentDate>13960808</installmentPaymentDate><installmentPaymentStatus>SETTLEMENT</installmentPaymentStatus><maturityDate>13960723</maturityDate></return></ns0:getStatemantInstallmentsContractResponse></S:Body></S:Envelope>";
            var endPointResponse = dispatcherMessage.EndPointResponse;
            var mediatorOptions = await requestManager.GetMediatorServiceOptions();

            if (string.IsNullOrWhiteSpace(endPointResponse))
            {
                var message = await requestManager.GetResultMessageByRsCode(1038);
                message.EnMessage = "UNSUCCESSFUL";
                //result = FillFailedTemplateResult(message, null);
            }
            else
            {
                var errorCode = string.Empty;
                var exceptionDate = string.Empty;
                var exceptionTime = string.Empty;
                var doc = new XmlDocument();
                doc.LoadXml(endPointResponse);
                var returns = doc.GetElementsByTagName("return");
                if (doc.GetElementsByTagName("errorCode")[0] != null)
                    errorCode = doc.GetElementsByTagName("errorCode")[0].InnerText;
                if (doc.GetElementsByTagName("exceptionDate")[0] != null)
                    exceptionDate = doc.GetElementsByTagName("exceptionDate")[0].InnerText;
                if (doc.GetElementsByTagName("exceptionTime")[0] != null)
                    exceptionTime = doc.GetElementsByTagName("exceptionTime")[0].InnerText;

                if (string.IsNullOrWhiteSpace(errorCode))
                {
                    var gateIndex = mediatorOptions["SepahGateIndex"];

                    var resultDataFromSepah = new List<EsbResult>();
                    foreach (XmlElement xElem in returns)
                    {
                        var item = new EsbResult
                        {
                            AmountOfInstallment = xElem["amountOfInstallment"].InnerText.ToSafeString(),
                            GateType = xElem["gateType"].InnerText.ToSafeString(),
                            InstallmentPaymentDate = xElem["installmentPaymentDate"].InnerText.ToSafeString(),
                            IstallmentStatus = xElem["installmentPaymentStatus"].InnerText.ToSafeString(),
                            MaturityDate = xElem["maturityDate"].InnerText.ToSafeString(),
                            GateIndex = gateIndex
                        };
                        resultDataFromSepah.Add(item);
                    }

                    var message = await requestManager.GetResultMessageByRsCode(1);
                    result = new
                    {
                        IsSuccess = true,
                        Message = message.FaMessage,
                        RsCode = 1,
                        ResultData = resultDataFromSepah
                    }.ToJson();
                }
                else
                {
                    int rsCode;
                    switch (errorCode.ToSafeInt())
                    {
                        case 13003:
                            {
                                rsCode = 1643;

                                break;
                            }
                        case 12022:
                            {
                                rsCode = 1640;
                                break;
                            }
                        case 9031:
                            {
                                rsCode = 1138;
                                break;
                            }
                        case 9002:
                            {
                                rsCode = 1128;
                                break;
                            }
                        default:
                            {
                                rsCode = 0;
                                break;
                            }

                    }
                    var message = await requestManager.GetResultMessageByRsCode(rsCode);

                    result = new
                    {
                        IsSuccess = false,
                        Message = message.FaMessage,
                        message.RsCode,
                        TransactionDate = exceptionDate.AddSlashToDateString().ToGregorianDate() + " " + exceptionTime.AddColonToTimeString()
                    }.ToJson();
                }
            }
            dispatcherMessage.EndPointResponse = result;
            dispatcherMessage.ContentType = "application/json";
        }
    }
}
