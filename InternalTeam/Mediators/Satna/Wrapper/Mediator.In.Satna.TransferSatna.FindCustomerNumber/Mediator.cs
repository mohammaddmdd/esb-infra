using Mediator.In.Satna.TransferSatna.FindCustomerNumber.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.In.Satna.TransferSatna.FindCustomerNumber
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                //اگر تمام اطلاعات مشتری وارد شده باشد
                if (!string.IsNullOrEmpty(inputRequest.SenderNameOrCompanyType)
                       && !string.IsNullOrEmpty(inputRequest.SenderFamilyNameOrCompanyName)
                       && !string.IsNullOrEmpty(inputRequest.SenderNationalCode)
                       && !string.IsNullOrEmpty(inputRequest.SenderPostalCode)
                       && !string.IsNullOrEmpty(inputRequest.SenderShahabCode)
                       && (string.IsNullOrEmpty(inputRequest.SourceDepNum) || inputRequest.SourceDepNum.ToUpper().StartsWith("IR"))
                    )
                {
                    logger.LogInformation("Mediator.In.Satna.TransferSatna called");
                    var index = dispatcherMessage.RequestResponse.Module.RequestModuleApi.ModuleApiSteps.FirstOrDefault(s => s.NameSpace == "Mediator.In.Satna.TransferSatna.FindCustomerInfos");
                    index.IsActive = false;
                    dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.In.Satna.TransferSatna.GetSamCodeWithBranch");
                    dispatcherMessage.SetExtraValue("DEPOSITIBAN", inputRequest.SourceDepNum);
                    dispatcherMessage.IsPreMediationStep = true;
                }
                //اگر اطلاعات مشتری و نداده باشه و شماره مشتری رو نده 
                else if (string.IsNullOrEmpty(inputRequest.SenderCustomerNumber) || (!string.IsNullOrEmpty(inputRequest.SourceDepNum) && !inputRequest.SourceDepNum.ToUpper().StartsWith("IR")))
                {
                    dispatcherMessage.SecondaryBodyBytes = OutputRequestModel.CreateGetCustomerDepositInfoLight(inputRequest).ToSafeJson().ConvertToBytes();
                    logger.LogInformation("CoreApi/GetCustomerDepositInfoLight called");
                }
                else
                {
                    dispatcherMessage.IsPreMediationStep = true;
                    dispatcherMessage.SetExtraValue("CUSTOMERNUMBER", inputRequest.SenderCustomerNumber);
                    dispatcherMessage.SetExtraValue("DEPOSITIBAN", inputRequest.SourceDepNum);
                    return;
                }
                dispatcherMessage.RequestHeaders.TryAdd("UseCache", new string[] { "1" });
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "InflowUnHandledExc");
                throw new MediatorException("InflowUnHandledExc", 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var responseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModelGetCustomerDepositInfoLight>();
                if (responseModel != null && responseModel.IsSuccess && responseModel.ResultData != null)
                {
                    dispatcherMessage.SetExtraValue("CUSTOMERNUMBER", responseModel.ResultData.MainCustomerNumber);
                    dispatcherMessage.SetExtraValue("DEPOSITIBAN", responseModel.ResultData.DepositIban);
                }
                else
                {
                    logger.LogInformation("GetCustomerDepositInfoLight is unSuccess");
                    dispatcherMessage.FlowState = false;
                }
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "OutflowUnHandledExc");
                throw new MediatorException("OutflowUnHandledExc", 0);
            }
        }
    }
}
