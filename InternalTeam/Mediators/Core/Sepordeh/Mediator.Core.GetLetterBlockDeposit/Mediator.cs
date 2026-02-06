using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;

namespace Mediator.Core.GetLetterBlockDeposit
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestContent = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);
                var requestModel = requestContent.JsonDeserialize<RequestModel>();

                var mediatorOptions = dispatcherMessage.ApiOptions;
                var username = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
                var password = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
                var currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];
                var ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];

                dispatcherMessage.X_Www_Form_Urlencoded_Content = $@"<list version=""2"">
  <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
<usecase name=""search-letter"" pattern=""/pattern/search-letter.txt"">
      <parameter key=""depositNumber"" value=""{requestModel.DepositNumber}"" type=""constant""/>
</usecase>
</usecases>
</list>";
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
            dynamic responseModel = null;
            await Policy<dynamic>
              .Handle<InvalidOperationException>()
              .FallbackAsync(async (cancellationToken) => responseModel = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
              .ExecuteAsync(async () => responseModel = await dispatcherMessage.EndPointResponse.XmlDeserialize<BlockLetterReturnVO>());

            if (responseModel is BlockLetterReturnVO castModel)
            {
                if (castModel.RsCode.ToLower() == "de_01")
                {
                    var message = await requestManager.GetResultMessageByRsCode(1);
                    dispatcherMessage.EndPointResponse = new
                    {
                        IsSuccess = true,
                        message.RsCode,
                        Message = message.FaMessage,
                        ResultData = castModel.BlockLetters.BlockLetterVO.Select(x => new
                        {
                            x.LetterIdentifier,
                            x.ReceiptDate,
                            x.Title,
                            x.Context,
                            x.Number,
                            x.Date,
                            x.CauseCode,
                            x.CauseValue,
                            BlockPassword = x.BlockOrUnblockPassword,
                            x.SwiftCode
                        })
                    }.ToJson();
                }
                else
                {
                    var message = await requestManager.GetThirdPartyResultMessages("Core", castModel.RsCode);

                    dispatcherMessage.EndPointResponse = new
                    {
                        IsSuccess = false,
                        message.RsCode,
                        Message = castModel.ErrorMessage
                    }.ToJson();
                }
            }
            else
            {
                var generalModel = (responseModel as GeneralVO);
                var message = await requestManager.GetThirdPartyResultMessages("Core", generalModel.rsCode);
                dispatcherMessage.EndPointResponse = new
                {
                    IsSuccess = false,
                    message.RsCode,
                    Message = generalModel.errorMessage
                }.ToJson();
            }

            dispatcherMessage.ContentType = "application/json";
        }
    }
}
