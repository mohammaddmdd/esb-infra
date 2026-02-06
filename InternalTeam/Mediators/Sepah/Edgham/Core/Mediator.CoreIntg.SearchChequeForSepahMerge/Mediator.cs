using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System.Threading.Tasks;
using System.Net;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.CoreIntg.SearchChequeForSepahMerge
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            Request requestItem = null;
            try
            {
                requestItem = await dispatcherMessage.DeserializeBody<Request>();
            }
            catch (Exception)
            {
                logger.MediatorInFlowData("input data is wrong");
                dispatcherMessage.StatusCode = HttpStatusCode.BadRequest;
                CreateFailedResponse(dispatcherMessage, await requestManager.GetResultMessageByRsCode(1038));
            }
            if (requestItem != null)
            {
                var mediatorOptions = dispatcherMessage.ApiOptions;
                var username = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
                var password = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
                var ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
                var currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];
                string request;
                if (string.IsNullOrWhiteSpace(requestItem.CommittedDepositNumber))
                {
                    dispatcherMessage.EndPointResponse = new
                    {
                        RsCode = 2,
                        IsSuccess = false,
                        Uid = requestItem.UID,
                        Message = "شماره سپرده صحیح نمی باشد.",
                        ResultData = new { }
                    }.ToJson();
                }
                else if (string.IsNullOrWhiteSpace(requestItem.SayadSerialNumber) && string.IsNullOrWhiteSpace(requestItem.Serial) && string.IsNullOrWhiteSpace(requestItem.Seri))
                {
                    var message = await requestManager.GetResultMessageByRsCode(1038);
                    dispatcherMessage.EndPointResponse = new
                    {
                        IsSuccess = false,
                        Message = message.FaMessage,
                        message.RsCode,
                    }.ToJson();
                }
                else if (!string.IsNullOrWhiteSpace(requestItem.SayadSerialNumber)) 
                {
                    if (string.IsNullOrWhiteSpace(requestItem.Serial) ^ string.IsNullOrWhiteSpace(requestItem.Seri))
                    {
                        dispatcherMessage.EndPointResponse = new
                        {
                            RsCode = 6,
                            IsSuccess = false,
                            Uid = requestItem.UID,
                            Message = "شماره سری و سریال چک صحیح نمی باشد.",
                            ResultData = new { }
                        }.ToJson();
                    }
                    else
                    {
                         request = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                                        <list version=""2"">
                                            <usecases username= ""{username}""  password= ""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                                <usecase name=""search-cheque-for-sepah-merge"">
                                                    <parameter key=""committedDepositNumber"" value=""{requestItem.CommittedDepositNumber}"" type=""constant""/>
                                                    <parameter key=""sayadSerialNumber"" value=""{requestItem.SayadSerialNumber}"" type=""constant""/>
                                                    <parameter key=""seri"" value=""{requestItem.Seri}"" type=""constant""/>
                                                    <parameter key=""serial"" value=""{requestItem.Serial}"" type=""constant""/>
                                                </usecase>
                                            </usecases>
                                        </list>";
                        dispatcherMessage.X_Www_Form_Urlencoded_Content = request;
                        dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
                        dispatcherMessage.SetExtraValue("UID", requestItem.UID);


                    }
                }
                else 
                {
                    if (!string.IsNullOrWhiteSpace(requestItem.Seri) && !string.IsNullOrWhiteSpace(requestItem.Serial)) // باید شماره سری و سریال پرشود
                    {
                         request = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                                        <list version=""2"">
                                            <usecases username= ""{username}""  password= ""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                                <usecase name=""search-cheque-for-sepah-merge"">
                                                    <parameter key=""committedDepositNumber"" value=""{requestItem.CommittedDepositNumber}"" type=""constant""/>
                                                    <parameter key=""sayadSerialNumber"" value=""{requestItem.SayadSerialNumber}"" type=""constant""/>
                                                    <parameter key=""seri"" value=""{requestItem.Seri}"" type=""constant""/>
                                                    <parameter key=""serial"" value=""{requestItem.Serial}"" type=""constant""/>
                                                </usecase>
                                            </usecases>
                                        </list>";
                        dispatcherMessage.X_Www_Form_Urlencoded_Content = request;
                        dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
                        dispatcherMessage.SetExtraValue("UID", requestItem.UID);

                    }
                    else
                    {
                        dispatcherMessage.EndPointResponse = new
                        {
                            RsCode = 6,
                            IsSuccess = false,
                            Uid = requestItem.UID,
                            Message = "شماره سری و سریال چک صحیح نمی باشد.",
                            ResultData = new { }
                        }.ToJson();

                    }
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
                var uid = dispatcherMessage.GetExtraValue<string>("UID");

                GeneralVO serializedResult = null;

                await Policy<GeneralVO>
                    .Handle<InvalidOperationException>()
                    .FallbackAsync(async cancellationToken => serializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                    .ExecuteAsync(async () => serializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<ChequeSearchForMergeVO>());

                switch (serializedResult)
                {
                    case ChequeSearchForMergeVO chequeSearch:
                        {
                            var rsCode = serializedResult.rsCode.ToSafeInt(-1);
                            var flag = rsCode >= 0 && rsCode <= 30;

                            if (flag)
                            {
                                rsCode = rsCode == 0 ? 1 : (rsCode == 1 || rsCode == 30) ? 0 : rsCode;
                                if (chequeSearch.ChequeState == 1)
                                {
                                    dispatcherMessage.EndPointResponse = new
                                    {
                                        IsSuccess = rsCode == 1,
                                        Message = rsCode == 1 ? (await requestManager.GetResultMessageByRsCode(1)).FaMessage : chequeSearch.errorMessage,
                                        RsCode = rsCode,
                                        Uid = uid,
                                        ResultData = new
                                        {
                                            chequeSearch.Date,
                                            chequeSearch.ChequeState,
                                            chequeSearch.BounceReason
                                        }
                                    }.ToJson();
                                }
                                else
                                {
                                    dispatcherMessage.EndPointResponse = new
                                    {
                                        IsSuccess = rsCode == 1,
                                        Message = rsCode == 1 ? (await requestManager.GetResultMessageByRsCode(1)).FaMessage : chequeSearch.errorMessage,
                                        RsCode = rsCode,
                                        Uid = uid,
                                        ResultData = new
                                        {
                                            chequeSearch.Date,
                                            chequeSearch.ChequeState,
                                            chequeSearch.BlockReason
                                        }
                                    }.ToJson();
                                }
                            }
                            else
                                CreateFailedResponse(dispatcherMessage, await requestManager.GetResultMessageByRsCode(0));
                            break;
                        }
                    case GeneralVO go:
                        {
                            var rsCode = await requestManager.MapRSCodeCoreToEdgham(serializedResult.rsCode);
                            dispatcherMessage.EndPointResponse = new
                            {
                                IsSuccess = rsCode == 1,
                                Message = rsCode == 1 ? requestManager.GetResultMessageByRsCode(1).Result.FaMessage : go.errorMessage,
                                RsCode = rsCode,
                                Uid = uid,
                                ResultData = new { }
                            }.ToJson();
                            break;
                        }
                    default:
                        {
                            CreateFailedResponse(dispatcherMessage, await requestManager.GetResultMessageByRsCode(0));
                            break;
                        }
                }
                dispatcherMessage.ContentType = "application/json";
            }
        }
        private void CreateFailedResponse(DispatcherMessage dispatcherMessage, Message message)
        {
            dispatcherMessage.EndPointResponse = new
            {
                IsSuccess = false,
                Message = message.FaMessage,
                RsCode = 0
            }.ToJson();
            dispatcherMessage.IsSuccessStatusCode = false;
            dispatcherMessage.FlowState = false;
            dispatcherMessage.ContentType = "application/json";
        }
    }
}
