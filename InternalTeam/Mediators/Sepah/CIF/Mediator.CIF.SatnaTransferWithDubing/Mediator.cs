using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Xml.Linq;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System.Text;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;

namespace Mediator.CIF.SatnaTransferWithDubing
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requeststr = dispatcherMessage.GetExtraValue<string>("MainRequest");
                var requestContent = string.IsNullOrWhiteSpace(requeststr) ? Encoding.UTF8.GetString(dispatcherMessage.BodyBytes) : requeststr;

                var xmlElement = XElement.Load(new MemoryStream(Encoding.UTF8.GetBytes(requestContent)));
                var orderId = xmlElement.GetXmlPropValue("arg1");
                var userPassword = xmlElement.GetXmlPropValue("arg2");
                var accountType = xmlElement.GetXmlPropValue("arg3");
                var accountNumber = xmlElement.GetXmlPropValue("arg4");
                var iban = xmlElement.GetXmlPropValue("arg5");
                var firstName = xmlElement.GetXmlPropValue("arg6");
                var lastName = xmlElement.GetXmlPropValue("arg7");
                var nationalCode = xmlElement.GetXmlPropValue("arg11");
                var amount = xmlElement.GetXmlPropValue("arg15");
                var specialNumber = xmlElement.GetXmlPropValue("arg17");
                var date = xmlElement.GetXmlPropValue("arg13").AddSlashToDateString();

                if (IsBadRequest(xmlElement))
                {
                    var message = await requestManager.GetResultMessageByRsCode(1038);
                    dispatcherMessage.EndPointResponse = FillFailedTemplateResult(message);
                    dispatcherMessage.ContentType = "text/xml";
                    return;
                }

                var tidResponse = await requestManager.GenerateTransactionIdBySpecialNumber(dispatcherMessage.Client, orderId);
                if (!tidResponse.IsSuccess)
                {
                    var message = await requestManager.GetResultMessageByRsCode(0);
                    dispatcherMessage.EndPointResponse = FillFailedTemplateResult(message);
                    dispatcherMessage.ContentType = "text/xml";
                    return;
                }

                var getTran = await dispatcherMessage.GetTransactionIdVer02(tidResponse.TrxId);
                if (!getTran.IsSuccess)
                {
                    var message = await requestManager.GetResultMessageByRsCode(getTran.RsCode);
                    dispatcherMessage.EndPointResponse = FillFailedTemplateResult(message);
                    dispatcherMessage.ContentType = "text/xml";
                    return;
                }

                var refNumber = await requestManager.GetRefNumber();
                var insertMappingResult = await requestManager.InsertTransactionMapping(getTran.TransactionId, string.Empty, dispatcherMessage.ClientId, DateTime.Now.GetShamsiDateString().Replace("/", ""), refNumber, refNumber);
                if (!insertMappingResult)
                {
                    var message = await requestManager.GetResultMessageByRsCode(0);
                    dispatcherMessage.EndPointResponse = FillFailedTemplateResult(message);
                    dispatcherMessage.ContentType = "text/xml";
                    return;
                }

                dispatcherMessage.SetExtraValue("refNumber", refNumber.ToString());


                //if (!getTran.IsSuccess)
                //    var (isSuccess, rsCode) = await requestManager.InsertNonEsbTransactionId(dispatcherMessage.ClientId + "-" + orderId);
                //if (!isSuccess)
                //{
                //    var message = await requestManager.GetResultMessageByRsCode(rsCode);
                //    dispatcherMessage.EndPointResponse = FillFailedTemplateResult(message);
                //    dispatcherMessage.ContentType = "text/xml";
                //    return;
                //}

                var mediatorOptions = dispatcherMessage.ApiOptions;
                var username = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
                var password = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
                var ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
                var currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];
                var coreHttpUsecaseRunnerUrl = mediatorOptions["CoreHttpUsecaseRunnerUrl"];

                dispatcherMessage.X_Www_Form_Urlencoded_Content =
                    $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                            <list version=""2"">
                                <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                    <usecase name=""register-c2c-message"" transactionId=""{getTran.RequestTransactionId}"">
                                        <parameter type=""constant"" value="""" key=""senderReturnDepositNumber""/>
                                        <parameter type=""constant"" value="""" key=""senderCustomerNumber""/>
                                        <parameter type=""constant"" value=""{amount}"" key=""cost""/>
                                        <parameter type=""constant"" value="""" key=""currencyId""/>
                                        <parameter type=""constant"" value=""{lastName}"" key=""recieverFamilyNameOrCompanyName""/>
                                        <parameter type=""constant"" value=""{firstName}"" key=""recieverNameOrCompanyType""/>
                                        <parameter type=""constant"" value="""" key=""destBankCode""/>
                                        <parameter type=""constant"" value=""{iban}"" key=""destDepositNumber""/>
                                        <parameter type=""constant"" value=""{specialNumber}"" key=""instructionId""/>
                                        <parameter type=""constant"" value=""{xmlElement.GetXmlPropValue("arg16")}"" key=""detail""/>
                                        <parameter type=""constant"" value=""{date}"" key=""dueDate""/>
                                        <parameter type=""constant"" value=""{accountNumber}"" key=""senderDepositNumber""/>
                                        <parameter type=""constant"" value=""19"" key=""detailType""/>
                                    </usecase>
                                </usecases>
                            </list>";

                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
                dispatcherMessage.EndPointModel.EndPointUri = coreHttpUsecaseRunnerUrl;

                var satnaDetail = new SatnaTransaction
                {
                    TransactionId = getTran.TransactionId,
                    CustomerNumber = dispatcherMessage.Client.CIFNickname,
                    SpecialNumber = specialNumber,
                    SourceDepositNumber = accountNumber,
                    Amount = amount,
                    AccountType = accountType,
                    NationalCode = nationalCode.PadLeft(10, '0'),
                    FullName = firstName + "," + lastName,
                    DestAccount = iban,
                    Date = date,
                    DepositIBAN = iban,
                    IsAutoVerify = true,
                    IsDirectVerify = false,
                    DestinationIBAN = iban,
                    DataKind = (int)TransactionKind.Satna
                };

                dispatcherMessage.Transactions.Add(new Transaction<SatnaTransaction>(getTran.TransactionId, dispatcherMessage.ClientId, satnaDetail, TransactionKind.Satna));
            }
            catch (MediatorException ex)
            {
                logger.LogWarning(ex,ex.Message);
                dispatcherMessage.EndPointResponse = FillFailedTemplateResult(new Message { EnMessage = "DUPLICATE_ORDER_ID_ERROR", FaMessage = ex.Message });
                dispatcherMessage.FlowState = false;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message,ex);
                dispatcherMessage.EndPointResponse = FillFailedTemplateResult(new Message { EnMessage = "UNSUCCESSFUL", FaMessage = ex.Message });
                dispatcherMessage.FlowState = false;
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dynamic result = null;
                await Policy<dynamic>
                  .Handle<InvalidOperationException>()
                  .FallbackAsync(async cancellationToken => result = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                  .ExecuteAsync(async () => result = await dispatcherMessage.EndPointResponse.XmlDeserialize<C2CReturnVO>());

                var transaction = dispatcherMessage.Transactions.Last();
                var transactionDetail = (SatnaTransaction)transaction.TransactionObject;

                if (result is C2CReturnVO castModel)
                {
                    var message = await requestManager.GetThirdPartyResultMessages("Core", castModel.RsCode);

                    if (message.RsCode == 1)
                    {
                        transactionDetail.UserReferenceNumber = castModel.UserReferenceNumber;
                        var refNumber = dispatcherMessage.GetExtraValue<string>("refNumber");
                        dispatcherMessage.EndPointResponse = FillSuccessTemplateResult(castModel, refNumber);
                    }
                    else
                    {
                        dispatcherMessage.EndPointResponse = FillFailedTemplateResult(castModel);
                        dispatcherMessage.FlowState = false;
                    }
                    transaction.RsCode = message.RsCode;
                    transactionDetail.TransactionCode = castModel.TransactionCode;
                    transactionDetail.Message = castModel.ErrorMessage;
                    transactionDetail.ErrorCode = castModel.RsCode;
                    transactionDetail.IsSuccess = message.RsCode == 1;
                }
                else
                {
                    var generalVo = result as GeneralVO;
                    var message = await requestManager.GetThirdPartyResultMessages("Core", generalVo.rsCode);
                    dispatcherMessage.EndPointResponse = FillFailedTemplateResult(generalVo);
                    dispatcherMessage.FlowState = false;
                    transactionDetail.Message = generalVo.errorMessage;
                    transactionDetail.ErrorCode = generalVo.rsCode;
                    transactionDetail.IsSuccess = message.RsCode == 1;
                }
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                dispatcherMessage.EndPointResponse = FillFailedTemplateResult(new Message { EnMessage = "UNSUCCESSFUL", FaMessage = ex.Message });
                dispatcherMessage.FlowState = false;
            }
            dispatcherMessage.ContentType = "text/xml; charset=utf-8";
        }
        private static bool IsBadRequest(XElement model)
        {
            return string.IsNullOrWhiteSpace(model.GetXmlPropValue("arg3")) ||
                   !Enum.IsDefined(typeof(AccountTypeEnum), model.GetXmlPropValue("arg3")) ||
                   string.IsNullOrWhiteSpace(model.GetXmlPropValue("arg1")) ||
                   string.IsNullOrWhiteSpace(model.GetXmlPropValue("arg2"));
        }

        private static string FillFailedTemplateResult(object model)
        {
            string result;

            if (model is C2CReturnVO castModel)
                result = castModel.ErrorMessage;
            else
                result = (model as GeneralVO)?.errorMessage;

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
                                   <description>{result}</description>
                                   <errorCode>UNSUCCESSFUL</errorCode>
                                 </ns0:GateException>
                              </detail>
                            </ns0:Fault>
                          </S:Body>
                        </S:Envelope>";
        }

        private static string FillFailedTemplateResult(Message message)
        {
            var errorCode = message.RsCode == 1735 ?
                "DUPLICATE_ORDER_ID_ERROR" :
                "UNKNOWN_ERROR";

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
                                   <description>{message.FaMessage}</description>
                                   <errorCode>{errorCode}</errorCode>
                                 </ns0:GateException>
                              </detail>
                            </ns0:Fault>
                          </S:Body>
                        </S:Envelope>";
        }

        private static string FillSuccessTemplateResult(C2CReturnVO result, string refNumber)
        {
            var coreDateTime = result?.ResponseDateTime?.Split('-');
            var coreDate = string.Empty;
            var coreTime = string.Empty;
            if (coreDateTime?.Length >= 2)
            {
                coreDate = coreDateTime[0].Replace("/", "").Substring(0, 8);
                coreTime = coreDateTime[1].Replace(":", "").Replace(".", "").Substring(0, 6);
            }

            return $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                         <S:Header>
                            <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAALWABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwOTIwLjYyMwAdd2VibG9naWMuYXBwLkhvc3RzQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDQxNy41MjIAJXdlYmxvZ2ljLmFwcC5QYXlhU2F0bmFIb3N0QXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAsxMzk3MDcyMS42OAAad2VibG9naWMuYXBwLkdMQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAsxMzk3MTIxOC44NwAbd2VibG9naWMuYXBwLkNJRkFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODA4MTMuNTg5ACJ3ZWJsb2dpYy5hcHAuTG9nU2VydmljZUFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAALMTM5NzEwMDIuNzcAJ3dlYmxvZ2ljLmFwcC5UcmFuc2Zlck1hbmFnZXJBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwMjEwLjQ4MwAjd2VibG9naWMuYXBwLk1lcmNoYW50V2ViU2VydmljZV9lYXIAAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AA5WMTM5ODEwMTguMzAwMAAA</WorkContext>
                         </S:Header>
                         <S:Body>
                         <ns0:transferBySatnaWithDubbingResponse xmlns:ns0=""http://ws.sepah.com/"">
                          <return>
                                 <actualAmount>0</actualAmount>
                                 <availableAmount>0</availableAmount>
                                 <coreDate>{coreDate}</coreDate>
                                 <coreTime>{coreTime}</coreTime>
                                 <payaSatnaTraceNumber>{result?.UserReferenceNumber}</payaSatnaTraceNumber>
                                 <traceNumber>{refNumber}</traceNumber>
                     	 </return>
                         </ns0:transferBySatnaWithDubbingResponse>
                        </S:Body>
                     </S:Envelope>";
        }
    }
}
