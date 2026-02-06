using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ard.GetCustomerBatchAccInfo
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                GetCustomerBatchAccInfoRequest requestItem;
                if (dispatcherMessage.MediatorNamespaces.Any(a => a.ToUpper() == "MEDIATOR.ARD.GETTOKEN"))
                {
                    var requestContent = dispatcherMessage.BodyBytes.ConvertToString();
                    var req = requestContent.JsonDeserialize<GetTokenRequest>();
                    req.ValidateRequest();

                    var accountList = new List<string>
                    {
                        req.SrcAccNo
                    };

                    if (req.Version != 2)
                    {
                        accountList.AddRange(req.DestAccList.Select(a => a.AccountNumber));

                        if (!string.IsNullOrWhiteSpace(req.EscrowAccNo))
                            accountList.Add(req.EscrowAccNo);
                    }
                    else
                    {
                        accountList.AddRange(req.DocumentItemList.Select(a => a.DestinationAccountNumber));
                        accountList.AddRange(req.DocumentItemList.Where(a => !string.IsNullOrWhiteSpace(a.EscrowAccountNumber)).Select(a => a.EscrowAccountNumber));
                    }

                    dispatcherMessage.SetExtraValue("AccountList", accountList);
                    requestItem = new GetCustomerBatchAccInfoRequest { AccountNumberList = accountList.Aggregate((a, b) => a + '$' + b) };
                }
                else
                    requestItem = await dispatcherMessage.DeserializeBody<GetCustomerBatchAccInfoRequest>();

                var mediatorOptions = dispatcherMessage.ApiOptions;
                var username = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
                var password = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
                var ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
                var currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];

                dispatcherMessage.X_Www_Form_Urlencoded_Content = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                                            <list version=""2"">
                                                <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                                    <usecase name=""get-customer-list-by-customer-account-list"">
                                                        <parameter key=""accountNumberList"" value=""{requestItem.AccountNumberList}"" type=""constant""/>
                                                    </usecase>
                                                </usecases>
                                            </list>";
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
            }
            catch (MediatorException ex)
            {
                logger.LogWarning(ex,ex.Message);
                var message = await requestManager.GetResultMessageByRsCode(ex.RsCode);
                dispatcherMessage.EndPointResponse = new
                {
                    message.RsCode,
                    IsSuccess = false,
                    Message = message.FaMessage,
                }.ToJson();
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var endPointResponse = dispatcherMessage.EndPointResponse;
                GeneralVO serializedResult = null;

                await Policy<GeneralVO>
                    .Handle<InvalidOperationException>()
                    .FallbackAsync(async cancellationToken => serializedResult = await endPointResponse.XmlDeserialize<GeneralVO>())
                    .ExecuteAsync(async () => serializedResult = await endPointResponse.XmlDeserialize<GetCustomerBatchAccInfoResult>());

                var message = await requestManager.GetThirdPartyResultMessages("Core", serializedResult.rsCode);
                switch (serializedResult)
                {
                    case GetCustomerBatchAccInfoResult info:
                        var result = info.customerInfoList;
                        if (info.rsCode == "DE_01")
                        {
                            dispatcherMessage.EndPointResponse = new
                            {
                                IsSuccess = true,
                                message.RsCode,
                                Message = message.FaMessage,
                                result
                            }.ToJson();

                            if (dispatcherMessage.MediatorNamespaces.Any(a => a.ToUpper() == "MEDIATOR.ARD.GETTOKEN"))
                            {
                                var accountList = dispatcherMessage.GetExtraValue<List<string>>("AccountList");
                                var filledRes = result.Select((a, index) => new
                                {
                                    DepositState = a.depositState,
                                    StateDescription = a.stateDescription,
                                    AccountNumber = accountList[index],
                                });

                                var badAccounts = filledRes.Where(a => a.DepositState != "3" && a.DepositState != "1")
                                    .ToList();

                                if (badAccounts.Any())
                                {
                                    var accounts = badAccounts.Select(a => a.AccountNumber)
                                        .Aggregate((a, b) => a + "," + b);
                                    var descriptions = badAccounts.Select(a => a.StateDescription)
                                        .Aggregate((a, b) => a + "," + b);

                                    string msg;
                                    if (badAccounts.Count > 1)
                                        msg = "وضعیت حسابهای " + accounts + " بترتیب " + descriptions + " میباشد ";
                                    else
                                        msg = "وضعیت حساب " + accounts + " " + descriptions + " میباشد ";

                                    dispatcherMessage.FlowState = false;
                                    dispatcherMessage.EndPointResponse = new
                                    {
                                        IsSuccess = false,
                                        RsCode = 1352,
                                        Message = msg
                                    }.ToJson();
                                }
                            }
                        }
                        else
                        {
                            dispatcherMessage.FlowState = false;
                            dispatcherMessage.EndPointResponse = new
                            {
                                IsSuccess = false,
                                message.RsCode,
                                Message = serializedResult.errorMessage
                            }.ToJson();
                        }

                        break;
                    case GeneralVO _:
                        dispatcherMessage.EndPointResponse = new
                        {
                            IsSuccess = false,
                            message.RsCode,
                            Message = serializedResult.errorMessage
                        }.ToJson();
                        break;
                }

                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
    }
}
