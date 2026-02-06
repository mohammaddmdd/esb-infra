using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Globalization;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Options;
using Polly;
using ServiceBus.ApiGateway.Core.Business.CoreModels;
using System.Linq;
using System.IO;
using System.Xml.Linq;
using System.Text;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.CIF.IsValidAccountNumber
{
    public class Meditor : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestContent = dispatcherMessage.GetExtraValue<string>("MainRequest");
                MemoryStream stream;
                if (string.IsNullOrWhiteSpace(requestContent))
                {
                    requestContent = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);
                    dispatcherMessage.SetExtraValue("MainRequest", requestContent);
                    stream = new MemoryStream(dispatcherMessage.BodyBytes);
                }
                else
                    stream = new MemoryStream(Encoding.UTF8.GetBytes(requestContent));

                var element = XElement.Load(stream);

                var customerNumber = dispatcherMessage.Client.CIFNickname;
                string accountArg = "arg3", sourceAccNum = string.Empty;
                var mainMediator = dispatcherMessage.MediatorNamespaces.FirstOrDefault(x => x != "Mediator.CIF.IsValidAuthenticate" && x != "Mediator.CIF.IsValidAccountNumber");

                //It is better to use dispatcherMessage.MediatorNamespace for all but not sure
                //if (dispatcherMessage.MediatorNamespace == "Mediator.CMSCif.GetCardBalance")
                //    mainMediator = dispatcherMessage.MediatorNamespace;

                if (!string.IsNullOrEmpty(mainMediator))
                {
                    switch (mainMediator)
                    {
                        case "Mediator.CIF.TransferAccToCard.Start":
                            accountArg = "arg3";
                            break;
                        case "Mediator.CIF.BillPaymentWithSepahCard.Start":
                            sourceAccNum = dispatcherMessage.GetExtraValue<string>("AccountNumber");
                            break;
                        case "Mediator.CIF.BillPaymentWithSepahAccount.Start":
                            accountArg = "arg3";
                            break;
                        case "Mediator.CIF.CheckDupplicateTransaction":
                            accountArg = "arg4";
                            break;
                        case "Mediator.CIF.TransferSepahAccount":
                            accountArg = "arg3";
                            break;
                        case "Mediator.CIF.PayaTransferMoney":
                            accountArg = "arg3";
                            break;
                        case "Mediator.CIF.SatnaTransferWithDubing":
                            accountArg = "arg4";
                            break;
                        case "Mediator.CIF.TransferByPayaWithDubbing":
                            accountArg = "arg4";
                            break;
                        case "Mediator.CIF.TransferInternalSepahAccountsWithDubbing":
                            accountArg = "arg4";
                            break;
                        case "Mediator.In.CIF.TransferInternalSepahAccountsWithDubbing.Start":
                            accountArg = "arg4";
                            break;
                        case "Mediator.CIF.TransferSatna":
                            accountArg = "arg3";
                            break;
                        case "Mediator.CIF.GetAccountInfo":
                            accountArg = "arg1";
                            break;
                        case "Mediator.CIF.GetTransactionBySpecialNumber":
                            accountArg = "arg2";
                            break;
                        case "Mediator.CoreCif.GetStatementByDate":
                            accountArg = "arg2";
                            break;
                        case "Mediator.SepahWebServiceGate.GetAccountTransactionByCount":
                            accountArg = "arg2";
                            break;
                        case "Mediator.CIF.GetAccountBalance":
                            accountArg = "arg2";
                            break;
                        default:
                            accountArg = "arg3";
                            break;
                    }
                }

                if (string.IsNullOrEmpty(sourceAccNum))
                    sourceAccNum = element.Descendants().Single(n => n.Name == accountArg).Value;

                dispatcherMessage.SetExtraValue("AccountNumber", sourceAccNum);

                var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
                var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
                var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
                var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

                dispatcherMessage.X_Www_Form_Urlencoded_Content = $@"<list>
                                <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" addressmode=""relative"" basedir=""/resources/service_patterns"" currentBranch=""{currentBranch}"">
                                <usecase usePattern=""true"" pattern=""get-customer-deposits-info-light-summary.txt"" subsystem=""deposit"" name=""get-customer-deposits-info-light"">
                                <request no=""1"">
                                <parameter key=""customerNumber"" value=""{customerNumber}"" type=""constant""/>
                                </request>
                                </usecase>
                                </usecases>
                                </list>";

                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                dispatcherMessage.FlowState = false;
                var message = await requestManager.GetResultMessageByRsCode(0);
                dispatcherMessage.EndPointResponse = CreateException(message.FaMessage);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                bool result = false;
                string endPointResponse = dispatcherMessage.EndPointResponse;
                var accountNumber = dispatcherMessage.GetExtraValue<string>("AccountNumber");

                dynamic serializedResult = null;
                await Policy<dynamic>
                    .Handle<InvalidOperationException>()
                    .FallbackAsync(async (cancellationToken) => serializedResult = await endPointResponse.XmlDeserialize<GeneralVO>())
                    .ExecuteAsync(async () => serializedResult = await endPointResponse.XmlDeserialize<CustomerDepositsInfoVO>());

                if (serializedResult is CustomerDepositsInfoVO castModel)
                {
                    if (castModel.RsCode.ToLower() == "de_01")
                        result = castModel.DepositInfoVOs.DepositInfoLightVO.Any(x => x.DepositNumber == accountNumber || x.DepositIban?.ToUpper() == accountNumber.ToUpper());
                }

                if (!result)
                {
                    var message = await requestManager.GetResultMessageByRsCode(1038);
                    dispatcherMessage.EndPointResponse = CreateException(message.FaMessage);
                    dispatcherMessage.FlowState = false;
                    return;
                }

                dispatcherMessage.SetExtraValue("IsValidAccountNumber", "true");
            }
            catch (MediatorException mex)
            {
                throw mex;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("UnhanledOutFlowException", ex);
                var message = await requestManager.GetResultMessageByRsCode(0);
                message.EnMessage = "UNSUCCESSFUL";
                dispatcherMessage.EndPointResponse = CreateException(message.EnMessage);
                dispatcherMessage.FlowState = false;
            }
        }

        private string CreateException(string message)
        {
            return $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
             <S:Header>
                <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXdiACN3ZWJsb2dpYy5hcHAuTWVyY2hhbnRXZWJTZXJ2aWNlX2VhcgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADlYxMzk4MTAxOC4zMDAwAAA=</WorkContext>
             </S:Header>
             <S:Body>
                <ns0:Fault xmlns:ns1=""http://www.w3.org/2003/05/soap-envelope"" xmlns:ns0=""http://schemas.xmlsoap.org/soap/envelope/"">
                   <faultcode>ns0:Server</faultcode>
                   <faultstring>com.sepah.entities.model.GateException</faultstring>
                   <detail>
                      <ns0:GateException xmlns:ns0=""http://ws.sepah.com/"">
                         <description>{message}</description>
                         <errorCode>UNSUCCESSFUL</errorCode>
                      </ns0:GateException>
                   </detail>
                </ns0:Fault>
             </S:Body>
            </S:Envelope>";
        }
    }
}
