using Mediator.Dgt.Assurance.SearchAssuranceByUniqueCode.Models;
using Mediator.Dgt.Assurance.SearchAssuranceByUniqueCode.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Linq;
using System.Threading.Tasks;
using HeaderHelper = Mediator.Dgt.Assurance.SearchAssuranceByUniqueCode.Helpers.HeaderHelper;

namespace Mediator.Dgt.Assurance.SearchAssuranceByUniqueCode
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {    
                var inpureRequest = dispatcherMessage.GetExtraValue<string>($"{ConstVariables.PrefixRequest}-{dispatcherMessage.GetMediatorName()}");
                var inputRequest = string.IsNullOrWhiteSpace(inpureRequest) ?
                        dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>() :
                        inpureRequest.JsonDeserialize<InputRequest>();

                CalculateHeaderRequest(dispatcherMessage);
                var outputRequest = OutputRequest.Create(inputRequest, dispatcherMessage.ApiOptions[ConstVariables.UsernameKey], dispatcherMessage.ApiOptions[ConstVariables.PasswordKey]);
                dispatcherMessage.SecondaryBodyBytes = outputRequest.ConvertToBytes();
                dispatcherMessage.ContentType = "text/xml";
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
            }
            catch (MediatorException ex)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknwonError);
            }
        }
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
      
        {
            try
            {
                var response = await dispatcherMessage.EndPointResponse.XmlDeserialize<Envelope>();
                if (response == null)
                    throw new MediatorException("AssuranceResponseNull", (int)RsCodeType.UnknwonError);

                var policyData = response?.Body?.CIIWSPolicyUniqeCodeResponse?.CIIWSPolicyUniqeCodeResult?.Policy?.Policy;
                var errorCode = response?.Body?.CIIWSPolicyUniqeCodeResponse?.CIIWSPolicyUniqeCodeResult?.Error?.KeyValueOfstringstring?.Key;
                var errorMessage= response?.Body?.CIIWSPolicyUniqeCodeResponse?.CIIWSPolicyUniqeCodeResult?.Error?.KeyValueOfstringstring?.Value;

                var message = (policyData.Any())
                ? await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult)
                : await requestManager.GetThirdPartyResultMessages(ConstVariables.AssuranceSourceName, errorCode);

                if (message.RsCode == (int)RsCodeType.UnknwonError && !string.IsNullOrWhiteSpace(errorCode))
                    message.FaMessage = errorMessage;
                
                dispatcherMessage.EndPointResponse = Result.Set(message, response).ToJson();
                dispatcherMessage.SetExtraValue($"{ConstVariables.PrefixResponse}-{dispatcherMessage.GetMediatorName()}", dispatcherMessage.EndPointResponse);
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknwonError);
            }
        }
        #region PrivateMethods

        private void CalculateHeaderRequest(DispatcherMessage dispatcherMessage)
        {
            HeaderHelper.AddSoapHeader(dispatcherMessage);
        }

        #endregion

    }
}

