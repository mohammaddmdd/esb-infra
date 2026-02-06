using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Xml.Linq;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System.Text;

namespace Mediator.CIF.TransferSatna
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestStr = dispatcherMessage.GetExtraValue<string>("MainRequest");
                var requestContent = string.IsNullOrWhiteSpace(requestStr) ? Encoding.UTF8.GetString(dispatcherMessage.BodyBytes) : requestStr;

                var xmlElement = XElement.Load(new MemoryStream(Encoding.UTF8.GetBytes(requestContent)));
                var accountType = xmlElement.GetXmlPropValue("arg2");
                var accountNumber = xmlElement.GetXmlPropValue("arg3");
                var iban = xmlElement.GetXmlPropValue("arg4");
                var firstName = xmlElement.GetXmlPropValue("arg5");
                var lastName = xmlElement.GetXmlPropValue("arg6");
                var nationalCode = xmlElement.GetXmlPropValue("arg10");
                var date = xmlElement.GetXmlPropValue("arg12").AddSlashToDateString();
                var amount = xmlElement.GetXmlPropValue("arg14");
                var specialNumber = xmlElement.GetXmlPropValue("arg16");

                if (IsBadRequest(xmlElement))
                {
                    var message = await requestManager.GetResultMessageByRsCode(1038);
                    message.EnMessage = "UNSUCCESSFUL";
                    dispatcherMessage.EndPointResponse = FillFailedTemplateResult(message.FaMessage);
                    dispatcherMessage.ContentType = "text/xml";
                }
                else
                {
                    var getTran = await dispatcherMessage.GetTransactionId();
                    if (!getTran.IsSuccess)
                    {
                        var message = await requestManager.GetResultMessageByRsCode(getTran.RsCode);
                        dispatcherMessage.EndPointResponse = FillFailedTemplateResult(message.FaMessage);
                        dispatcherMessage.ContentType = "text/xml";
                        return;
                    }

                    var refNumber = await requestManager.GetRefNumber();
                    var insertMappingResult = await requestManager.InsertTransactionMapping(getTran.TransactionId, string.Empty, dispatcherMessage.ClientId, DateTime.Now.GetShamsiDateString().Replace("/", ""), refNumber, refNumber);
                    if (!insertMappingResult)
                    {
                        var message = await requestManager.GetResultMessageByRsCode(0);
                        dispatcherMessage.EndPointResponse = FillFailedTemplateResult(message.FaMessage);
                        dispatcherMessage.ContentType = "text/xml";
                        return;
                    }

                    dispatcherMessage.SetExtraValue("refNumber", refNumber.ToString());

                    var mediatorOptions = dispatcherMessage.ApiOptions;
                    var username = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
                    var password = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
                    var ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
                    var currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];


                    dispatcherMessage.X_Www_Form_Urlencoded_Content = $@"<?xml version=""1.0"" encoding=""UTF-8""?>                      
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
                            <parameter type=""constant"" value=""{xmlElement.GetXmlPropValue("arg15")}"" key=""detail""/>
                            <parameter type=""constant"" value=""{date}"" key=""dueDate""/>
                            <parameter type=""constant"" value=""{accountNumber}"" key=""senderDepositNumber""/>
                            <parameter type=""constant"" value=""19"" key=""detailType""/>
                        </usecase>
                    </usecases>
                </list>";

                    dispatcherMessage.ContentType = "application/x-www-form-urlencoded";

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
                        DataKind = (int)TransactionKind.Satna,
                        DestinationIBAN = iban
                    };

                    dispatcherMessage.Transactions.Add(new Transaction<SatnaTransaction>(getTran.TransactionId, dispatcherMessage.ClientId, satnaDetail,TransactionKind.Satna));
                }
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                dispatcherMessage.EndPointResponse = FillFailedTemplateResult(ex.Message);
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
                  .FallbackAsync(async (cancellationToken) => result = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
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
                        transactionDetail.IsSuccess = true;
                    }
                    else
                    {
                        dispatcherMessage.EndPointResponse = FillFailedTemplateResult(castModel);
                        dispatcherMessage.FlowState = false;
                    }
                    transaction.RsCode = message.RsCode;
                    transactionDetail.Message = castModel.ErrorMessage;
                    transactionDetail.ErrorCode = castModel.RsCode;
                    transactionDetail.TransactionCode = castModel.TransactionCode;
                }
                else
                {
                    var generalVo = result as GeneralVO;
                    var message = await requestManager.GetThirdPartyResultMessages("Core", generalVo.rsCode);
                    dispatcherMessage.EndPointResponse = FillFailedTemplateResult(generalVo);
                    dispatcherMessage.FlowState = false;
                    transaction.RsCode = message.RsCode;
                    transactionDetail.Message = generalVo.errorMessage;
                    transactionDetail.ErrorCode = generalVo.rsCode;
                    transactionDetail.TransactionCode = generalVo.transactionCode;
                }
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                var message = await requestManager.GetResultMessageByRsCode(0);
                dispatcherMessage.EndPointResponse = FillFailedTemplateResult(message.FaMessage);
            }
            dispatcherMessage.ContentType = "text/xml; charset=utf-8";
        }

        private bool IsBadRequest(XElement model)
        {
            return string.IsNullOrWhiteSpace(model.GetXmlPropValue("arg2")) ||
             !Enum.IsDefined(typeof(AccountTypeEnum), model.GetXmlPropValue("arg2"));
        }

        private string FillFailedTemplateResult(object model)
        {
            string result;
            if (model is C2CReturnVO castModel)
                result = castModel.ErrorMessage;
            else
                result = (model as GeneralVO)?.errorMessage;

            return $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                       <S:Header>
                          <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAALWABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwOTIwLjYyMwAdd2VibG9naWMuYXBwLkhvc3RzQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDQxNy41MjIAJXdlYmxvZ2ljLmFwcC5QYXlhU2F0bmFIb3N0QXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAsxMzk3MDcyMS42OAAad2VibG9naWMuYXBwLkdMQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAsxMzk3MTIxOC44NwAbd2VibG9naWMuYXBwLkNJRkFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODA4MTMuNTg5ACJ3ZWJsb2dpYy5hcHAuTG9nU2VydmljZUFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAALMTM5NzEwMDIuNzcAJ3dlYmxvZ2ljLmFwcC5UcmFuc2Zlck1hbmFnZXJBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwMjEwLjQ4MwAjd2VibG9naWMuYXBwLk1lcmNoYW50V2ViU2VydmljZV9lYXIAAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AA5WMTM5ODEwMTguMzAwMAAA</WorkContext>
                       </S:Header>
                       <S:Body>
                          <ns0:transferBySatnaResponse xmlns:ns0=""http://ws.sepah.com/"">
                             <return>
                                <errorMessageList>
                                   <description>{result}</description>
                                   <errorCode>UNSUCCESSFUL</errorCode>
                                </errorMessageList>
                             </return>
                          </ns0:transferBySatnaResponse>
                       </S:Body>
                    </S:Envelope>";
        }

        private string FillFailedTemplateResult(string message)
        {
            return $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                       <S:Header>
                          <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAALWABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwOTIwLjYyMwAdd2VibG9naWMuYXBwLkhvc3RzQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDQxNy41MjIAJXdlYmxvZ2ljLmFwcC5QYXlhU2F0bmFIb3N0QXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAsxMzk3MDcyMS42OAAad2VibG9naWMuYXBwLkdMQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAsxMzk3MTIxOC44NwAbd2VibG9naWMuYXBwLkNJRkFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODA4MTMuNTg5ACJ3ZWJsb2dpYy5hcHAuTG9nU2VydmljZUFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAALMTM5NzEwMDIuNzcAJ3dlYmxvZ2ljLmFwcC5UcmFuc2Zlck1hbmFnZXJBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwMjEwLjQ4MwAjd2VibG9naWMuYXBwLk1lcmNoYW50V2ViU2VydmljZV9lYXIAAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AA5WMTM5ODEwMTguMzAwMAAA</WorkContext>
                       </S:Header>
                       <S:Body>
                          <ns0:transferBySatnaResponse xmlns:ns0=""http://ws.sepah.com/"">
                             <return>
                                <errorMessageList>
                                   <description>{message}</description>
                                   <errorCode>UNSUCCESSFUL</errorCode>
                                </errorMessageList>
                             </return>
                          </ns0:transferBySatnaResponse>
                       </S:Body>
                    </S:Envelope>";
        }

        private string FillSuccessTemplateResult(C2CReturnVO result, string refNumber)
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
                           <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXdiACN3ZWJsb2dpYy5hcHAuTWVyY2hhbnRXZWJTZXJ2aWNlX2VhcgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADlYxMzk4MTAxOC4zMDAwAAA=</WorkContext>
                        </S:Header>
                        <S:Body>
                        <ns0:transferBySatnaResponse xmlns:ns0=""http://ws.sepah.com/"">
                     	 <return>
                                 <actualAmount>0</actualAmount>
                                 <availableAmount>0</availableAmount>
                                 <coreDate>{coreDate}</coreDate>
                                 <coreTime>{coreTime}</coreTime>
                                 <payaSatnaTraceNumber>{result?.UserReferenceNumber}</payaSatnaTraceNumber>
                                 <traceNumber>{refNumber}</traceNumber>
                     	 </return>
                        </ns0:transferBySatnaResponse>
                        </S:Body>
                     </S:Envelope>";
        }
    }
}