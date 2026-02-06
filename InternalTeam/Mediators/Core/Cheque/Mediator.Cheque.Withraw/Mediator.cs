using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System.Linq;
using System.Globalization;
using System.Net;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.MediatorResults;

namespace Mediator.Cheque.Withraw
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            RequestModel requestModel = null;
            try
            {
                requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                if (IsBadRequest(requestModel))
                {
                    requestModel = null;
                    throw new Exception();
                }
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowData(ex.Message + " -- input data is wrong");
                dispatcherMessage.StatusCode = HttpStatusCode.BadRequest;
                CreateFailedResponse(dispatcherMessage, await requestManager.GetResultMessageByRsCode(1038));
            }
            if (requestModel != null)
            {
                var getTran = await dispatcherMessage.GetTransactionId();
                if (!getTran.IsSuccess && string.IsNullOrEmpty(getTran.Response.Body))
                {
                    logger.MediatorInFlowData("Failed to Generate TransactionId");
                    var message = await requestManager.GetResultMessageByRsCode(getTran.RsCode);
                    dispatcherMessage.StatusCode = HttpStatusCode.InternalServerError;
                    CreateFailedResponse(dispatcherMessage, message);
                }
                else if (!string.IsNullOrEmpty(getTran.Response.Body))
                {
                    try
                    {
                        var message = await requestManager.GetResultMessageByRsCode(getTran.RsCode);
                        var body = getTran.Response.Body.JsonDeserialize<ResultModel>();
                        var endResult = new EsbOldResultModel<ResultModel> { IsSuccess = true, Message = message.FaMessage, RsCode = message.RsCode, OldResultData = body };
                        dispatcherMessage.EndPointResponse = endResult.ToJson();
                    }
                    catch (Exception ex)
                    {
                        logger.MediatorInFlowCatch(ex.Message, ex);
                        dispatcherMessage.StatusCode = HttpStatusCode.InternalServerError;
                        CreateFailedResponse(dispatcherMessage, await requestManager.GetResultMessageByRsCode(0));
                        return;
                    }
                }
                else
                {
                    requestModel.UID = getTran.RequestTransactionId;

                    string username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
                    string password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
                    string ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
                    string currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

                    dispatcherMessage.X_Www_Form_Urlencoded_Content = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                              <list version=""2"">
                                <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                    <usecase name=""settle-cheque-for-sepah-merge"" transactionId=""{getTran.RequestTransactionId}"">
                                        <parameter key=""seri"" value=""{requestModel.Seri}"" type=""constant""/>
                                        <parameter key=""serial"" value=""{requestModel.Serial}"" type=""constant""/>
                                        <parameter key=""sayadNumber"" value=""{requestModel.SayadNumber}"" type=""constant""/>
                                        <parameter key=""committedDepositNumber"" value=""{requestModel.CommittedDepositNumber}"" type=""constant""/>
                                        <parameter key=""creditorDepositNumber"" value=""{requestModel.CreditorDepositNumber}"" type=""constant""/>
                                        <parameter key=""amount"" value=""{requestModel.Amount}"" type=""constant""/>
                                        <parameter key=""date"" value=""{requestModel.Date}"" type=""constant""/>
                                        <parameter key=""carrierName"" value=""{requestModel.CarrierName}"" type=""constant""/>
                                        <parameter key=""carrierLastName"" value=""{requestModel.CarrierLastName}"" type=""constant""/>
                                        <parameter key=""carrierNationalCode"" value=""{requestModel.CarrierNationalCode}"" type=""constant""/>
                                        <parameter key=""carrierNationalityIsoCode"" value=""{requestModel.CarrierNationalityIsoCode}"" type=""constant""/>
                                        <parameter key=""carrierPostalCode"" value=""{requestModel.CarrierPostalCode}"" type=""constant""/>
                                        <parameter key=""currencySwiftCode"" value="""" type=""constant""/>
                                        <parameter key=""documentComment"" value=""{requestModel.DocumentComment}"" type=""constant""/>
                                        <parameter key=""typeOfCreditorCustomer"" value=""{requestModel.TypeOfCreditorCustomer}"" type=""constant""/>
                                        <parameter key=""creditorNationalCode"" value=""{requestModel.CreditorNationalCode}"" type=""constant""/>
                                        <parameter key=""creditorMobileNumber"" value=""{requestModel.CreditorMobileNumber}"" type=""constant""/>
                                        <parameter key=""creditorPostalCode"" value=""{requestModel.CreditorPostalCode}"" type=""constant""/>
                                        <parameter key=""carrierAddress"" value=""{requestModel.CarrierAddress}"" type=""constant""/>
                                        <parameter key=""carrierMobileNumber"" value=""{requestModel.CarrierMobileNumber}"" type=""constant""/>
                                    </usecase>
                                </usecases>
                                </list>";

                    var transactionObj = new ChequeWithrawTransaction
                    {
                        TransactionId = getTran.TransactionId,
                        Seri = requestModel.Seri,
                        Serial = requestModel.Serial,
                        SayadNumber = requestModel.SayadNumber,
                        Date = requestModel.Date,
                        Amount = requestModel.Amount,
                        CarrierName = requestModel.CarrierName,
                        CarrierLastName = requestModel.CarrierLastName,
                        CarrierPostalCode = requestModel.CarrierPostalCode,
                        CurrencySwiftCode = requestModel.CurrencySwiftCode,
                        CarrierNationalCode = requestModel.CarrierNationalCode,
                        CreditorDepositNumber = requestModel.CreditorDepositNumber,
                        CommittedDepositNumber = requestModel.CommittedDepositNumber,
                        CarrierNationalityIsoCode = requestModel.CarrierNationalityIsoCode,
                        DocumentComment = requestModel.DocumentComment,
                        TypeOfCreditorCustomer = requestModel.TypeOfCreditorCustomer,
                        CreditorNationalCode = requestModel.CreditorNationalCode,
                        CreditorMobileNumber = requestModel.CreditorMobileNumber,
                        CreditorPostalCode = requestModel.CreditorPostalCode,
                        CarrierAddress = requestModel.CarrierAddress,
                        CarrierMobileNumber = requestModel.CarrierMobileNumber
                    };

                    var transaction = new Transaction<ChequeWithrawTransaction>(getTran.TransactionId, dispatcherMessage.ClientId, transactionObj, TransactionKind.ChequeWithraw);
                    dispatcherMessage.Transactions.Add(transaction);
                    dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
                }
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            if (string.IsNullOrEmpty(dispatcherMessage.EndPointResponse))
            {
                if (HttpStatusCode.RequestTimeout == dispatcherMessage.StatusCode)
                {
                    logger.MediatorOutFlowData($"HttpResponse Message is Time Out inside MediateOutFlow.");
                    CreateFailedResponse(dispatcherMessage, await requestManager.GetResultMessageByRsCode(804));
                }
                else
                {
                    logger.MediatorOutFlowData($"HttpResponse Message is Not Success inside MediateOutFlow.");
                    CreateFailedResponse(dispatcherMessage, await requestManager.GetResultMessageByRsCode(805));
                }
            }
            else
            {
                string result;
                try
                {
                    var model = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>();
                    var rsCode = model.rsCode.ToSafeInt(-1);
                    var isSuccessRsCode = rsCode >= 0 && rsCode <= 30;

                    if (isSuccessRsCode)
                    {
                        rsCode = rsCode == 0 ? 1 : (rsCode == 1 || rsCode == 30) ? 0 : rsCode;
                        model.errorMessage = rsCode == 1 ? (await requestManager.GetResultMessageByRsCode(1)).FaMessage : model.errorMessage;
                        var lastTran = dispatcherMessage.Transactions.Last();
                        var tranObj = (ChequeWithrawTransaction)lastTran.TransactionObject;
                        tranObj.IsSuccess = rsCode == 1;
                        tranObj.ErrorCode = model.rsCode;
                        tranObj.TransactionCode = model.transactionCode;
                        tranObj.ErrorMessage = model.errorMessage;
                        lastTran.RsCode = rsCode == 1 ? 1 : 0;
                        result = ResultModel.Set(rsCode, lastTran.TransactionId, model).ToJson();
                        dispatcherMessage.EndPointResponse = result;
                        dispatcherMessage.ContentType = "application/json";
                    }
                    else
                        CreateFailedResponse(dispatcherMessage, await requestManager.GetResultMessageByRsCode(0));
                }
                catch (Exception ex)
                {
                    logger.MediatorOutFlowCatch(ex.Message, ex);
                    dispatcherMessage.StatusCode = HttpStatusCode.InternalServerError;
                    CreateFailedResponse(dispatcherMessage, await requestManager.GetResultMessageByRsCode(0));
                }
            }
        }

        private bool IsBadRequest(RequestModel model)
        {
            bool flag = false;

            if (string.IsNullOrWhiteSpace(model.SayadNumber))
                flag = string.IsNullOrWhiteSpace(model.Seri) || string.IsNullOrWhiteSpace(model.Serial) || string.IsNullOrWhiteSpace(model.CommittedDepositNumber);
            if (string.IsNullOrWhiteSpace(model.Seri) && string.IsNullOrWhiteSpace(model.Serial) && !flag)
                flag = string.IsNullOrWhiteSpace(model.SayadNumber);
            if (model.Amount <= 0 && !flag)
                flag = true;
            if (!DateTime.TryParseExact(model.Date, "yyyy/MM/dd", new CultureInfo("fa-IR"), DateTimeStyles.None, out var sendDate) && !flag)
                flag = true;
            string gregorianDateTime = GetGegorianDate(model.Date);

            if (DateTime.Parse(gregorianDateTime) > DateTime.Parse(DateTime.Now.ToString("yyyy/MM/dd")) && !flag)
                flag = true;
            if (!string.IsNullOrEmpty(model.CarrierPostalCode) && model.CarrierPostalCode.Length >30)
                flag = true;
            if (!string.IsNullOrEmpty(model.CreditorPostalCode) && model.CreditorPostalCode.Length >30)
                flag = true;

            return flag;
        }

        private static string GetGegorianDate(string persianDate)
        {
            PersianCalendar pc = new PersianCalendar();
            var date = persianDate.Split('/');
            DateTime dt = new DateTime(date[0].ToSafeInt(), date[1].ToSafeInt(), date[2].ToSafeInt(), pc);
            var gregorianDateTime = dt.ToString("yyyy/MM/dd");
            return gregorianDateTime;
        }

        private void CreateFailedResponse(DispatcherMessage dispatcherMessage, Message message)
        {
            dispatcherMessage.EndPointResponse = new
            {
                IsSuccess = false,
                Message = message.FaMessage,
                RsCode = 0,
            }.ToJson();
            dispatcherMessage.IsSuccessStatusCode = false;
            dispatcherMessage.FlowState = false;
            dispatcherMessage.ContentType = "application/json";
        }
    }
}
