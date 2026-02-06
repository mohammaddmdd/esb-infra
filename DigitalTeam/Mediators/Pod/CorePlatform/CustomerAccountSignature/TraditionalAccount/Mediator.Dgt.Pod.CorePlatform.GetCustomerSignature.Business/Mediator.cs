using Mediator.Dgt.Pod.CorePlatform.GetCustomerSignature.Business.Models;
using Mediator.Dgt.Pod.CorePlatform.GetCustomerSignature.Business.Shared;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Dgt.Pod.CorePlatform.GetCustomerSignature.Business
{
    /// <summary>
    /// ESBDGT-937
    ///یکپارچکی کورسنتی و دیجیتال به همراه نمایش امضا 
    /// </summary>
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {

                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();


                var responceExtract = dispatcherMessage.GetExtraValue<string>($"{ConstVariables.PrefixResponse}-{ConstVariables.GetCustomerSignatureMediator}");
                if (responceExtract == null)
                    throw new MediatorException("GetCustomerSignatureOutPutIsNull", (int)RsCodeTypes.UnknownError);

                var output = responceExtract;
                dispatcherMessage.SecondaryBodyBytes = output.ConvertToBytes();
                dispatcherMessage.ContentType = ConstVariables.ContentTypeApplicationJson;
                dispatcherMessage.HttpMethod = HttpMethodType.Post;

                
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch($"Unhandled - {ex.Message}", ex);
                throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();
                if (response == null)
                    throw new MediatorException(ConstVariables.MediatorExceptionMessage, (int)RsCodeTypes.UnknownError);


                var extractData = JsonConvert.DeserializeObject<Result>(dispatcherMessage.GetExtraValue<string>($"{ConstVariables.PrefixResponse}-{ConstVariables.AccountIntegrityWithSignResultMediator}"));

                if (extractData == null)
                    throw new MediatorException("GetDepositInfoBusinessDataIsNull", (int)RsCodeTypes.UnknownError);


                if (response.IsSuccess)
                {

                    extractData.ResultData.Sign = new List<string>();
                    for (int i = 0; i < response.ResultData.Count(); i++)
                    {

                        if (response.ResultData[i] != null && response.ResultData[i].IsSuccess)
                                extractData.ResultData.Sign.AddRange(response.ResultData[i].ResultData?.Select(x => x.Image));
                        else
                            throw new MediatorException(ConstVariables.MediatorExceptionMessage , response.ResultData[i].RsCode);
                    }


                    dispatcherMessage.EndPointResponse = extractData.ToSafeJson();
                    dispatcherMessage.ContentType = ConstVariables.ContentTypeApplicationJson;
                    dispatcherMessage.SetExtraValue($"{ConstVariables.PrefixResponse}-{ConstVariables.AccountIntegrityWithSignResultMediator}", dispatcherMessage.EndPointResponse.ToSafeString());

                }
                else
                {
                    var result = Result.Create(response);
                    dispatcherMessage.EndPointResponse = result.ToSafeJson();
                    dispatcherMessage.ContentType = ConstVariables.ContentTypeApplicationJson;
                    dispatcherMessage.SetExtraValue($"{ConstVariables.PrefixResponse}-{ConstVariables.AccountIntegrityWithSignResultMediator}", dispatcherMessage.EndPointResponse.ToSafeString());

                }


            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {

                logger.MediatorOutFlowCatch($"Unhandled - {ex.Message}", ex);
                throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
            }
        }
    }
}
