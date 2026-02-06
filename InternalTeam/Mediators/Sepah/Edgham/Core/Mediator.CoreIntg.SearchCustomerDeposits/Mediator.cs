using System;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Linq;
using Polly;
using System.Net;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.CoreIntg.SearchCustomerDeposits
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            RequestModel requestItem = null;
            try
            {
                requestItem = await dispatcherMessage.DeserializeBody<RequestModel>();
                if (!new[] {0, 1, 2}.Contains(requestItem.CustomerType))
                    throw new Exception();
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

                dispatcherMessage.X_Www_Form_Urlencoded_Content = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                        <list version=""2"">
                        <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                            <usecase name=""search-customer-deposits"">
                                <parameter key=""UID"" value=""{requestItem.UID}"" type=""constant""/>
                                <parameter key=""nationalCode"" value=""{requestItem.NationalCode}"" type=""constant""/>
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
                   .ExecuteAsync(async () => serializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<SearchCustomerDepositVO>());

                int rsCode = await requestManager.MapRSCodeCoreToEdgham(serializedResult?.rsCode);

                switch (serializedResult)
                {
                    case SearchCustomerDepositVO search:
                        {
                            var result = new List<SearchCustomerDepositsResult>();
                            foreach (CustomerDepositInfos customerDepositInfo in search.customerDepositInfos)
                            {
                                result.Add(new SearchCustomerDepositsResult
                                {
                                    DepositOwnerInfos = customerDepositInfo?.depositOwnerInfos.Select(d => new DepositOwnerInfo
                                    {
                                        FirstName = d.firstName,
                                        LastName = d.lastName,
                                        FatherName = d.fatherName,
                                        NationalCode = d.nationalCode,
                                        MobileNumber = d.mobileNumber,
                                        PhoneNumber = d.phoneNumber
                                    }).ToList(),
                                    WithdrawConditions = customerDepositInfo.withdrawConditions,
                                    DepositStatus = customerDepositInfo.depositStatus.ToSafeLong(-1),
                                    DepositTypeTitle = customerDepositInfo.depositTypeTitle,
                                    DepositBalance = customerDepositInfo.depositBalance.ToSafeLong(-1),
                                    DepositAvailableBalance = customerDepositInfo.depositAvailableBalance.ToSafeLong(-1),
                                    BlockedAmount = 0,
                                    DepositNumber = customerDepositInfo.depositNumber,
                                    DueDate = string.Empty,
                                    IbanNumber = customerDepositInfo.depositIBAN,
                                    RsCode = rsCode
                                });
                            }
                            dispatcherMessage.EndPointResponse = new
                            {                               
                                RsCode = rsCode,
                                Message = rsCode == 1 ? (await requestManager.GetResultMessageByRsCode(1)).FaMessage : search.errorMessage,
                                IsSuccess = rsCode == 1,
                                UID = uid,
                                ResultData = result
                            }.ToJson();
                            break;
                        }
                    case GeneralVO generalVO:
                        {                            
                            dispatcherMessage.EndPointResponse = new
                            {
                                RsCode = rsCode,
                                Message = rsCode == 1 ? (await requestManager.GetResultMessageByRsCode(1)).FaMessage : generalVO.errorMessage,
                                IsSuccess = rsCode == 1,
                                UID = uid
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
                RsCode = 0,
            }.ToJson();
            dispatcherMessage.IsSuccessStatusCode = false;
            dispatcherMessage.FlowState = false;
            dispatcherMessage.ContentType = "application/json";
        }
    }
}
