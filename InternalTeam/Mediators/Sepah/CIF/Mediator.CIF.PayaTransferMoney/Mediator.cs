using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.IO;
using System.Threading.Tasks;
using System.Xml.Linq;
using System.Linq;
using System.Collections.Generic;
using System.Text;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;

namespace Mediator.CIF.PayaTransferMoney
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requeststr = dispatcherMessage.GetExtraValue<string>("MainRequest");
                var requestContent = string.IsNullOrWhiteSpace(requeststr) ? Encoding.UTF8.GetString(dispatcherMessage.BodyBytes) : requeststr;

                var stream = new MemoryStream(Encoding.UTF8.GetBytes(requestContent));
                var element = XElement.Load(stream);
                var date = DateTime.Now.GetShamsiDateString();
                var time = DateTime.Now.Hour.ToSafeString() + "" + DateTime.Now.Minute.ToSafeString();//.ToShortTimeString().Substring(11)?.Replace(":", "")?.Replace(".", "");
                if (IsBadRequest(element))
                {
                    var message = await requestManager.GetResultMessageByRsCode(1038);
                    dispatcherMessage.EndPointResponse = GetFailedXml(date, time, message.FaMessage);
                    return;
                }

                var getTran = await dispatcherMessage.GetTransactionId();
                if (!getTran.IsSuccess)
                {
                    var message = await requestManager.GetResultMessageByRsCode(getTran.RsCode);
                    dispatcherMessage.EndPointResponse = GetFailedXml(date, time, message.FaMessage);
                    return;
                }

                var refNumber = await requestManager.GetRefNumber();
                var insertMappingResult = await requestManager.InsertTransactionMapping(getTran.TransactionId, string.Empty, dispatcherMessage.ClientId, DateTime.Now.GetShamsiDateString().Replace("/", ""), refNumber, refNumber);
                if (!insertMappingResult)
                {
                    var message = await requestManager.GetResultMessageByRsCode(0);
                    dispatcherMessage.EndPointResponse = GetFailedXml(date, time, message.FaMessage);
                    return;
                }

                dispatcherMessage.SetExtraValue("refNumber", refNumber.ToString());

                var cifPayaRequest = new RequestObject
                {
                    SessionId = element.GetXmlPropValue("arg0"),
                    ConfirmPassword = element.GetXmlPropValue("arg1"),
                    AccountType = element.GetXmlPropValue("arg2"),
                    SourceAccount = element.GetXmlPropValue("arg3"),
                    DestAccount = element.GetXmlPropValue("arg4"),
                    Fname = element.GetXmlPropValue("arg5"),
                    Lname = element.GetXmlPropValue("arg6"),
                    Addres = element.GetXmlPropValue("arg7"),
                    Tel = element.GetXmlPropValue("arg8"),//long
                    PostalCode = element.GetXmlPropValue("arg9"),
                    NationalCode = element.GetXmlPropValue("arg10")?.PadLeft(10, '0'),//long
                    BranchCode = element.GetXmlPropValue("arg11"),  //int
                    ActDate = element.GetXmlPropValue("arg12"),//int
                    ActTime = element.GetXmlPropValue("arg13"),//int
                    Amount = element.GetXmlPropValue("arg14"),//long
                    OptionalDescription = element.GetXmlPropValue("arg15"),
                    SpecialNumber = element.GetXmlPropValue("arg16"),
                    TransactionId = getTran.RequestTransactionId,
                    NickName = dispatcherMessage.Client.CIFNickname
                };

                dispatcherMessage.X_Www_Form_Urlencoded_Content = GetXmlString(dispatcherMessage.ApiOptions, cifPayaRequest);
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";


                var payaDetail = new PayaTransaction
                {
                    TransactionId = getTran.TransactionId,
                    CustomerNumber = dispatcherMessage.Client.CIFNickname,
                    SpecialNumber = cifPayaRequest.SpecialNumber,
                    SourceDepositNumber = cifPayaRequest.SourceAccount,
                    Amount = cifPayaRequest.Amount,
                    AccountType = cifPayaRequest.AccountType,
                    NationalCode = cifPayaRequest.NationalCode,
                    FullName = cifPayaRequest.Fname + "," + cifPayaRequest.Lname,
                    DestAccount = cifPayaRequest.DestAccount,
                    IsAutoVerify = true,
                    DataKind = (int)TransactionKind.Paya
                };

                dispatcherMessage.Transactions.Add(new Transaction<PayaTransaction>(getTran.TransactionId, dispatcherMessage.ClientId, payaDetail, TransactionKind.Paya));
            }
            catch (MediatorException mex)
            {
                throw mex;
            }

            catch (Exception ex)
            {

                logger.MediatorInFlowCatch("UnhanledInflowException", ex);
                var message = await requestManager.GetResultMessageByRsCode(0);
                message.EnMessage = "UNSUCCESSFUL";
                dispatcherMessage.EndPointResponse = GetFailedXml(null,null,message.EnMessage);
                dispatcherMessage.ContentType = "application/xml";
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var input = dispatcherMessage.EndPointResponse;
                dynamic result = null;
                await Policy<dynamic>
                  .Handle<InvalidOperationException>()
                  .FallbackAsync(async cancellationToken => result = await input.XmlDeserialize<GeneralVO>())
                  .ExecuteAsync(async () => result = await input.XmlDeserialize<ACHCreditTransferRegistrationVO>());

                var transaction = dispatcherMessage.Transactions.Last();
                var transactionDetail = (PayaTransaction)transaction.TransactionObject;

                if (result is ACHCreditTransferRegistrationVO castModel)
                {
                    var message = await requestManager.GetThirdPartyResultMessages("Core", castModel.RsCode);
                    if (message.RsCode == 1)
                    {
                        var coreDateTime = castModel?.ResponseDateTime?.Split('-');
                        var coreDate = string.Empty;
                        var coreTime = string.Empty;
                        if (coreDateTime?.Length >= 2)
                        {
                            coreDate = coreDateTime[0].Replace("/", "").Substring(0, 8);
                            coreTime = coreDateTime[1].Replace(":", "").Replace(".", "").Substring(0, 6);
                        }
                        transactionDetail.Id = castModel.Cts?.CTRequestReturnResult?.Id;
                        transactionDetail.TransferMoneyBillNumber = castModel.Cts?.CTRequestReturnResult?.TransferMoneyBillNumber;
                        transactionDetail.EndToEndId = castModel.Cts?.CTRequestReturnResult?.EndToEndId;
                        transactionDetail.CustomerNumber = castModel.Cts?.CTRequestReturnResult?.CustomerNumber;
                        transactionDetail.DestinationIBAN = castModel.Cts?.CTRequestReturnResult?.DestinationIBAN;
                        transactionDetail.NationalCode = castModel.Cts?.CTRequestReturnResult?.NationalCode;
                        transactionDetail.Amount = castModel.Cts?.CTRequestReturnResult?.Amount;
                        transactionDetail.SourceDepositNumber = castModel.Cts?.CTRequestReturnResult?.SourceDepositNumber;
                        transactionDetail.DepositIBAN = castModel.Cts?.CTRequestReturnResult?.DepositIBAN;
                        var refNumber = dispatcherMessage.GetExtraValue<string>("refNumber");
                        dispatcherMessage.EndPointResponse = $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                         <S:Header>
                            <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAAM+ABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwOTIwLjYyMwAdd2VibG9naWMuYXBwLkhvc3RzQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDQxNy41MjIAJndlYmxvZ2ljLmFwcC5BY2NvdW50TWFuYWdlckFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODA4MjkuOTgzACV3ZWJsb2dpYy5hcHAuUGF5YVNhdG5hSG9zdEFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAALMTM5NzA3MjEuNjgAGndlYmxvZ2ljLmFwcC5HTEFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAALMTM5NzEyMTguODcALHdlYmxvZ2ljLmFwcC5XZWJTZXJ2aWNlQnJhbmNoR2F0ZUFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODEwMDIuMzI5ABt3ZWJsb2dpYy5hcHAuQ0lGQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDgxMy41ODkAIndlYmxvZ2ljLmFwcC5Mb2dTZXJ2aWNlQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAsxMzk3MTAwMi43NwAnd2VibG9naWMuYXBwLlRyYW5zZmVyTWFuYWdlckFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODAyMTAuNDgzAAA=</WorkContext>
                         </S:Header>
                         <S:Body>
                            <ns0:transferByPayaResponse xmlns:ns0=""http://ws.sepah.com/"">
                               <return>
                                  <actualAmount>0</actualAmount>
                                  <availableAmount>0</availableAmount>
                                  <coreDate>{coreDate}</coreDate>
                                  <coreTime>{coreTime}</coreTime>
                                  <payaSatnaTraceNumber>{castModel.Cts?.CTRequestReturnResult?.EndToEndId}</payaSatnaTraceNumber>
                                  <traceNumber>{refNumber}</traceNumber>
                               </return>
                            </ns0:transferByPayaResponse>
                         </S:Body>
                      </S:Envelope>";
                    }
                    else
                    {
                        var coreDate = castModel.ResponseDateTime?.Replace("/", "").Substring(0, 8);
                        var coreTime = castModel.ResponseDateTime?.Substring(11).Replace(":", "").Replace(".", "");
                        dispatcherMessage.EndPointResponse = GetFailedXml(coreDate, coreTime, castModel.ErrorMessage);
                        dispatcherMessage.FlowState = false;
                    }
                    transaction.RsCode = message.RsCode;
                    transactionDetail.IsSuccess = message.RsCode == 1;
                    transactionDetail.ErrorCode = castModel.RsCode;
                    transactionDetail.Message = castModel.ErrorMessage;
                    transactionDetail.TransactionCode = castModel.TransactionCode;
                }
                else
                {
                    var generalVo = result as GeneralVO;
                    var message = await requestManager.GetThirdPartyResultMessages("Core", generalVo.rsCode);
                    var coreDate = generalVo.responseDateTime?.Replace("/", "").Substring(0, 8);
                    var coreTime = generalVo.responseDateTime?.Substring(11).Replace(":", "").Replace(".", "");
                    dispatcherMessage.EndPointResponse = GetFailedXml(coreDate, coreTime, generalVo.errorMessage);
                    dispatcherMessage.FlowState = false;
                    transaction.RsCode = message.RsCode;
                    transactionDetail.IsSuccess = message.RsCode == 1;
                    transactionDetail.ErrorCode = generalVo.rsCode;
                    transactionDetail.Message = generalVo.errorMessage;
                    transactionDetail.TransactionCode = generalVo.transactionCode;
                }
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
                dispatcherMessage.EndPointResponse = GetFailedXml(null,null,message.EnMessage);
                dispatcherMessage.FlowState = false;
            }
        }

        private string GetXmlString(Dictionary<string, string> mediatorOptions, RequestObject requestItem)
        {
            var comment = $"انتقال وجه پایا از {requestItem.SourceAccount} به {requestItem.DestAccount} به مبلغ {requestItem.Amount}";

            string username = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
            string password = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
            string ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
            string currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];
            var transactiondate = requestItem.ActDate.Insert(4, "/").Insert(7, "/");
            string xmlReq = $@"<list version=""2"">
                                <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                    <usecase name=""register-ct-request"" transactionId=""{requestItem.TransactionId}"">
                                        <parameter key=""senderReturnDepositNumber"" value="""" type=""constant""/>
                                        <parameter key=""sourceDepositNumber"" value=""{requestItem.SourceAccount}"" type=""constant""/>
                                        <parameter key=""customerNumber"" value=""{requestItem.NickName}"" type=""constant""/>
                                        <parameter key=""melliCode"" value=""{requestItem.NationalCode}"" type=""constant""/>
                                        <parameter key=""receiverName"" value=""{requestItem.Fname} {requestItem.Lname}"" type=""constant""/>
                                        <parameter key=""destBankCode"" value="""" type=""constant""/>
                                        <parameter key=""destIBAN"" value=""{requestItem.DestAccount}"" type=""constant""/>
                                        <parameter key=""dueDate"" value=""{transactiondate}"" type=""constant""/>
                                        <parameter key=""sourceTMBillNumber"" value="""" type=""constant""/>
                                        <parameter key=""amount"" value=""{requestItem.Amount}"" type=""constant""/>
                                        <parameter key=""transactionChannelType"" value=""INTERNET"" type=""constant""/>
                                        <parameter key=""autoConfirmRequest"" value=""false"" type=""constant""/>
                                        <parameter key=""comment"" value=""انتقال وجه پایا"" type=""constant""/>
                                        <parameter key=""srcComment"" value=""{comment}"" type=""constant""/>
                                        <parameter key=""destComment"" value=""{comment}"" type=""constant""/>
                                        <parameter key=""address"" value=""{requestItem.Addres}"" type=""constant""/>
                                        <parameter key=""phoneNumber"" value=""{requestItem.Tel}"" type=""constant""/>
                                        <parameter key=""mobileNumber"" value="""" type=""constant""/>
                                        <parameter key=""transactionBillNumber"" value=""{requestItem.SpecialNumber}"" type=""constant""/>
                                        <parameter key=""detailType""  value=""19"" type=""constant""/>
                                    </usecase>
                                </usecases>
                            </list>";
            return xmlReq;
        }

        private bool IsBadRequest(XElement model)
        {
            return
                //string.IsNullOrWhiteSpace(model.GetXmlPropValue("arg0")) ||
                //string.IsNullOrWhiteSpace(model.GetXmlPropValue("arg1")) ||
                string.IsNullOrWhiteSpace(model.GetXmlPropValue("arg2")) ||
                !Enum.IsDefined(typeof(AccountTypeEnum), model.GetXmlPropValue("arg2")) ||
                string.IsNullOrWhiteSpace(model.GetXmlPropValue("arg3")) ||
                string.IsNullOrWhiteSpace(model.GetXmlPropValue("arg4")) ||
                string.IsNullOrWhiteSpace(model.GetXmlPropValue("arg5")) ||
                string.IsNullOrWhiteSpace(model.GetXmlPropValue("arg6")) ||
                //string.IsNullOrWhiteSpace(model.GetXmlPropValue("arg7")) ||
                //string.IsNullOrWhiteSpace(model.GetXmlPropValue("arg8")) ||
                //string.IsNullOrWhiteSpace(model.GetXmlPropValue("arg9")) ||
                //string.IsNullOrWhiteSpace(model.GetXmlPropValue("arg10")) ||
                //string.IsNullOrWhiteSpace(model.GetXmlPropValue("arg11")) ||
                string.IsNullOrWhiteSpace(model.GetXmlPropValue("arg12")) ||
                //string.IsNullOrWhiteSpace(model.GetXmlPropValue("arg13")) ||
                string.IsNullOrWhiteSpace(model.GetXmlPropValue("arg14")) ||
                string.IsNullOrWhiteSpace(model.GetXmlPropValue("arg15"));
            //string.IsNullOrWhiteSpace(model.GetXmlPropValue("arg16"));
        }

        private string GetFailedXml(string date, string time, string errorrMsg)
        {
            var result = $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                            <S:Header>
                            <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAALWABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwOTIwLjYyMwAdd2VibG9naWMuYXBwLkhvc3RzQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDQxNy41MjIAJXdlYmxvZ2ljLmFwcC5QYXlhU2F0bmFIb3N0QXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAsxMzk3MDcyMS42OAAad2VibG9naWMuYXBwLkdMQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAsxMzk3MTIxOC44NwAbd2VibG9naWMuYXBwLkNJRkFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODA4MTMuNTg5ACJ3ZWJsb2dpYy5hcHAuTG9nU2VydmljZUFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAALMTM5NzEwMDIuNzcAJ3dlYmxvZ2ljLmFwcC5UcmFuc2Zlck1hbmFnZXJBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwMjEwLjQ4MwAjd2VibG9naWMuYXBwLk1lcmNoYW50V2ViU2VydmljZV9lYXIAAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AA5WMTM5ODEwMTguMzAwMAAA</WorkContext>
                            </S:Header>
                            <S:Body>
                            <ns0:transferByPayaResponse xmlns:ns0=""http://ws.sepah.com/"">
                            <return>
                            <errorMessageList>
                            <description>{errorrMsg}</description>
                            <errorCode>UNSUCCESSFUL</errorCode>
                            </errorMessageList>
                            </return>
                            </ns0:transferByPayaResponse>
                            </S:Body>
                            </S:Envelope>";
            return result;
        }
    }
}

