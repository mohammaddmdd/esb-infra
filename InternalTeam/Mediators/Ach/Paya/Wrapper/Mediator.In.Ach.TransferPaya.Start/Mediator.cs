using Mediator.In.Ach.TransferPaya.Start.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using Mediator.In.Ach.TransferPaya.Start.Helper;
using System.Threading.Tasks;
using System.Linq;

namespace Mediator.In.Ach.TransferPaya.Start
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<NewPayaInputRequestModel>();

                var customernumber = dispatcherMessage.GetExtraValue<string>("CUSTOMERNUMBER");

                CommonHelper.ValidateInput(inputRequest, dispatcherMessage);
                dispatcherMessage.SecondaryBodyBytes = OutputRequestModel.CreateSearchCustomerByNumber(customernumber).ToSafeJson().ConvertToBytes();

                var SamsoniteIsEnable = CommonHelper.GetConfig(dispatcherMessage, "Esb-In-EnableSamsoniteSearchCustomer");

                if (SamsoniteIsEnable.ToSafeBool() == true)
                {
                    dispatcherMessage.EndPointModel.EndPointUri = "http://localhost:12000/InternalServices/SearchCustomer";
                    logger.LogInformation("InternalServices/SearchCustomer called");
                }
                else
                {
                    dispatcherMessage.EndPointModel.EndPointUri = "http://localhost:12000/api/SearchCustomerByNumber";
                    logger.LogInformation("Api/SearchCustomerByNumber called");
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
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<NewPayaInputRequestModel>();
                var isAccountNumber = dispatcherMessage.GetExtraValue<bool>("ISACCOUNTNUMBER");

                dispatcherMessage.ApiOptions.TryGetValue("Esb-In-EnableSamsoniteSearchCustomer", out var SamsoniteIsEnable);
                if (SamsoniteIsEnable.ToSafeBool() == true)
                {
                    var responseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModelSearchCustomer>();
                    if (responseModel != null && responseModel.IsSuccess && responseModel.ResultData != null)
                    {
                        inputRequest.AddIfNotNull(responseModel, dispatcherMessage, isAccountNumber);
                    }
                    else
                    {
                        logger.LogInformation("SearchCustomer is unSuccess");
                        dispatcherMessage.FlowState = false;
                    }
                }
                else
                {
                    var responseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModelSearchCustomerByNumber>();
                    if (responseModel != null && responseModel.IsSuccess && responseModel.ResultData != null)
                    {
                        inputRequest.AddIfNotNull(responseModel, dispatcherMessage, isAccountNumber);
                    }
                    else
                    {
                        logger.LogInformation("SearchCustomerByNumber is unSuccess");
                        dispatcherMessage.FlowState = false;
                    }
                }
                dispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.IN.ACH.TRANSFERPAYA", inputRequest.ToSafeJson());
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
