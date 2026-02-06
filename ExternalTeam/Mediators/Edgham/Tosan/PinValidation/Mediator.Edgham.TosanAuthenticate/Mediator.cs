using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Mediator.Edgham.TosanAuthenticate.Models;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using HeaderHelper = Mediator.Edgham.TosanAuthenticate.Helpers.HeaderHelper;

namespace Mediator.Edgham.TosanAuthenticate
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                var bankCodeMappings = dispatcherMessage.ApiOptions["TosanBankCodeAuthenticate"].ToLower()
                                             .SplitString(";").Select(c => c.SplitString(":"))
                                             .ToDictionary(d => d[0], d => d[1]);

                inputRequest.Validate(bankCodeMappings);

                long? channelId = null;

                if (inputRequest.Subsystem != 0)
                {
                    var bankName = bankCodeMappings.Single(s => s.Value == inputRequest.BankCode).Key;

                    var bankChannelMappings = dispatcherMessage.ApiOptions["TosanBankAuthenticateChannelMaps"].ToLower()
                                               .SplitString(";").Select(c => c.SplitString(":"))
                                               .ToDictionary(d => d[0], d => d[1])
                                               .Single(s=>s.Key == bankName).Value;

                    var currnetBank = bankChannelMappings.SplitString(",").Select(s => s.SplitString("=>")).ToDictionary(d => d[0].ToSafeLong(), d => d[1].ToSafeLong());

                    channelId = currnetBank.GetValue(inputRequest.Subsystem);
                }
               
                HeaderHelper.Add(dispatcherMessage, "X-bank-code", inputRequest.BankCode);

                var outputRequest = OutputRequest.Set(inputRequest, channelId);

                dispatcherMessage.SecondaryBodyBytes = outputRequest.ToJson().ConvertToBytes();
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException me)
            {
                throw;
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
                if (dispatcherMessage.IsSuccessStatusCode)
                    dispatcherMessage.EndPointResponse = Result.Set(await requestManager.GetResultMessageByRsCode(1)).ToJson();
                else
                {
                    var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>();
                    dispatcherMessage.EndPointResponse = Result.Set(await requestManager.GetThirdPartyResultMessages("TosanPinValidate", response.Code)).ToJson();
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
