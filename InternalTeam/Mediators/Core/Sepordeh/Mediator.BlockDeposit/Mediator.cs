using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using Polly;
using System;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.BlockDeposit
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestString = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);
                var requestItem = requestString.JsonDeserialize<BlockDepositRequest>();
                var mediatorOptions = dispatcherMessage.ApiOptions;
                string username = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
                string password = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
                string ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
                string currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];

                dispatcherMessage.X_Www_Form_Urlencoded_Content =
                    $@"<list version=""2"">
            <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
            <usecase name=""deposit-block"">
            <parameter key=""depositNumber"" value=""{requestItem.DepositNumber}"" type=""constant""/>
            <parameter key=""receiptDate"" value=""{requestItem.ReceiptDate}"" type=""constant""/>
            <parameter key=""date"" value=""{requestItem.Date}"" type=""constant""/>
            <parameter key=""deadline"" value=""{requestItem.Deadline}"" type=""constant""/>
            <parameter key=""title"" value=""{requestItem.Title}"" type=""constant""/>
            <parameter key=""context"" value=""{requestItem.Context}"" type=""constant""/>
            <parameter key=""blockOrUnblockPassword"" value=""{requestItem.BlockOrUnblockPassword}"" type=""constant""/>
            <parameter key=""number"" value=""{requestItem.Number}"" type=""constant""/>
            <parameter key=""causeCode"" value=""{requestItem.CauseCode}"" type=""constant""/>
            <parameter key=""contextImage"" value=""{requestItem.ContextImage}"" type=""constant""/>
            <parameter key=""swiftCode"" value=""{requestItem.SwiftCode}"" type=""constant""/>
            </usecase>
            </usecases>
            </list>";
                dispatcherMessage.EndPointModel.EndPointUri = mediatorOptions["CoreHttpUsecaseRunnerUrl"];
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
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
            try
            {
                var input = dispatcherMessage.EndPointResponse;
                GeneralVO serializedResult = null;

                await Policy<GeneralVO>
                   .Handle<InvalidOperationException>()
                   .FallbackAsync(async (cancellationToken) => serializedResult = await input.XmlDeserialize<GeneralVO>())
                   .ExecuteAsync(async () => serializedResult = await input.XmlDeserialize<BlockOrUnBlockVO>());

                var message = await requestManager.GetThirdPartyResultMessages("Core", serializedResult.rsCode);
                switch (serializedResult)
                {
                    case BlockOrUnBlockVO result:
                        switch (result.rsCode)
                        {
                            case "DE_01":
                                dispatcherMessage.EndPointResponse = new
                                {
                                    IsSuccess = true,
                                    BlockOrUnBlockLetterId = result.blockOrUnBlockLetterId.ToString(),
                                    TransactionDate = result.responseDateTime.ToGregorianDateTimeStringWithFormat("yyyy/MM/dd-HH:mm.ss.fff", "yyyy/MM/dd HH:mm:ss"),
                                    message.RsCode,
                                    Message = message.FaMessage
                                }.ToJson();
                                break;
                            default:

                                dispatcherMessage.EndPointResponse = new
                                {
                                    IsSuccess = false,
                                    BlockOrUnBlockLetterId = "",
                                    TransactionDate = result.responseDateTime.ToGregorianDateTimeStringWithFormat("yyyy/MM/dd-HH:mm.ss.fff", "yyyy/MM/dd HH:mm:ss"),
                                    message.RsCode,
                                    Message = string.IsNullOrWhiteSpace(result.errorMessage) ? message.FaMessage : result.errorMessage
                                }.ToJson();
                                break;
                        }
                        break;
                    case GeneralVO generalResult:
                        var blockDepLetterId = serializedResult.otherValues.GetValue("blockOrUnBlockLetterId");
                        dispatcherMessage.EndPointResponse = new
                        {
                            IsSuccess = message.RsCode == 1,
                            BlockOrUnBlockLetterId = blockDepLetterId.ToSafeString(),
                            TransactionDate = generalResult.responseDateTime.ToGregorianDateTimeStringWithFormat("yyyy/MM/dd-HH:mm.ss.fff", "yyyy/MM/dd HH:mm:ss"),
                            message.RsCode,
                            Message = string.IsNullOrWhiteSpace(generalResult.errorMessage) ? message.FaMessage : generalResult.errorMessage
                        }.ToJson();
                        break;
                }

                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch("OutflowCatchException", exception);
                throw new MediatorException("OutflowCatchException", 0);
            }
        }
    }
}
