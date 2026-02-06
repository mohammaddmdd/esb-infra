using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System.Net;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.CoreIntg.SearchDeposit
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            SearchDepositRequest requestItem = null;
            try
            {
                requestItem = await dispatcherMessage.DeserializeBody<SearchDepositRequest>();
            }
            catch (Exception)
            {
                logger.MediatorInFlowData("input data is wrong");
                dispatcherMessage.StatusCode = HttpStatusCode.BadRequest;
                var message = await requestManager.GetResultMessageByRsCode(1038);
                    CreateFailedResponse(dispatcherMessage,message.FaMessage,message.RsCode );
            }
            if (requestItem != null) {
                var mediatorOptions = dispatcherMessage.ApiOptions;
                string username = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
                string password = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
                string ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
                string currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];

                dispatcherMessage.X_Www_Form_Urlencoded_Content = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                                <list version=""2"">
                                <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                    <usecase name=""search-deposit"">
                                        <parameter key=""UID"" value=""{requestItem.UID}"" type=""constant""/>
                                        <parameter key=""depositNumber"" value=""{requestItem.DepositNumber}"" type=""constant""/>
                                    </usecase>
                                </usecases>
                                </list>";
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
                dispatcherMessage.SetExtraValue("UID", requestItem.UID);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            if (string.IsNullOrEmpty(dispatcherMessage.EndPointResponse))
            {
                if (HttpStatusCode.RequestTimeout == dispatcherMessage.StatusCode)
                {
                    logger.MediatorOutFlowData($"HttpResponse Message is Time Out inside MediateOutFlow.");
                    var message = await requestManager.GetResultMessageByRsCode(804);
                    CreateFailedResponse(dispatcherMessage, message.FaMessage, message.RsCode);
                }
                else
                {
                    logger.MediatorOutFlowData($"HttpResponse Message is Not Success inside MediateOutFlow.");
                    var message = await requestManager.GetResultMessageByRsCode(805);
                    CreateFailedResponse(dispatcherMessage, message.FaMessage, message.RsCode);
                }
            }
            else
            {
                var uid = dispatcherMessage.GetExtraValue<string>("UID");

                GeneralVO serializedResult = null;
                await Policy<GeneralVO>
                    .Handle<InvalidOperationException>()
                    .FallbackAsync(async (cancellationToken) => serializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                    .ExecuteAsync(async () => serializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<SearchDepositVO>());

                int rsCode = await requestManager.MapRSCodeCoreToEdgham(serializedResult?.rsCode);

                switch (serializedResult)
                {
                    case SearchDepositVO sr:
                        {
                            var customerDeposite = sr.customerDepositInfos.FirstOrDefault();

                            if (customerDeposite != null)
                            {
                                var result = new SearchDepositResult
                                {
                                    DepositOwnerInfos = customerDeposite.depositOwnerInfos?.Select(d => new DepositOwnerInfo
                                    {
                                        FirstName = d.firstName,
                                        LastName = d.lastName,
                                        FatherName = d.fatherName,
                                        NationalCode = d.nationalCode,
                                        MobileNumber = d.mobileNumber,
                                        PhoneNumber = d.phoneNumber
                                    }).ToList(),
                                    WithdrawConditions = customerDeposite.withdrawConditions,
                                    DepositStatus = customerDeposite.depositStatus.ToSafeLong(-1),
                                    DepositTypeTitle = customerDeposite.depositTypeTitle,
                                    DepositBalance = customerDeposite.depositBalance.ToSafeLong(-1),
                                    DepositAvailableBalance = customerDeposite.depositAvailableBalance.ToSafeLong(-1),
                                    DepositNumber = customerDeposite.depositNumber,
                                    DepositIBAN = customerDeposite.depositIBAN,
                                    RsCode = rsCode
                                };

                                dispatcherMessage.EndPointResponse = new
                                {
                                    RsCode = rsCode,
                                    Message = rsCode == 1 ? (await requestManager.GetResultMessageByRsCode(1)).FaMessage : sr.errorMessage,
                                    IsSuccess = rsCode == 1,
                                    UID = uid,
                                    ResultData = result
                                }.ToJson();
                            }
                            else if ((serializedResult?.rsCode).ToSafeString().ToLower() == "de_01")
                                dispatcherMessage.EndPointResponse = new
                                {
                                    RsCode = 0,
                                    Message = "عدم وجود اطلاعات",
                                    IsSuccess = false,
                                    UID = uid,
                                }.ToJson();
                            else
                                await CreateFailedMessage(dispatcherMessage, requestManager, serializedResult, rsCode);
                            break;
                        }
                    case GeneralVO go:
                        {
                            dispatcherMessage.EndPointResponse = new
                            {
                                RsCode = rsCode,
                                Message = rsCode == 1 ? (await requestManager.GetResultMessageByRsCode(1)).FaMessage : go.errorMessage,
                                IsSuccess = rsCode == 1,
                                UID = uid
                            }.ToJson();
                            break;
                        }
                    default:
                        {
                            await CreateFailedMessage(dispatcherMessage, requestManager, serializedResult, rsCode);
                            break;
                        }
                }
                dispatcherMessage.ContentType = "application/json";
            }
        }

        private async Task CreateFailedMessage(DispatcherMessage dispatcherMessage, IRequestManager requestManager,
            GeneralVO serializedResult,int rsCode)
        {
            string faMessage;

            if (string.IsNullOrWhiteSpace(serializedResult.errorMessage))
            {
                Message message = await requestManager.GetResultMessageByRsCode(0);
                faMessage = message.FaMessage;
            }
            else
                faMessage = serializedResult.errorMessage;

            CreateFailedResponse(dispatcherMessage, faMessage, rsCode);
        }

        private void CreateFailedResponse(DispatcherMessage dispatcherMessage, string message, int rsCode)
        {
            dispatcherMessage.EndPointResponse = new
            {
                IsSuccess = false,
                Message = message,
                RsCode = rsCode,
            }.ToJson();
            dispatcherMessage.IsSuccessStatusCode = false;
            dispatcherMessage.FlowState = false;
            dispatcherMessage.ContentType = "application/json";
        }
    }
}