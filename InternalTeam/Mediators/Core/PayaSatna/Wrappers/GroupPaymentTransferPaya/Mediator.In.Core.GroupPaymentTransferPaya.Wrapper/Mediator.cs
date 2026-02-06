using Mediator.In.Core.GroupPaymentTransferPaya.Wrapper.Helper;
using Mediator.In.Core.GroupPaymentTransferPaya.Wrapper.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.In.Core.GroupPaymentTransferPaya.Wrapper
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();


                if (!dispatcherMessage.RequestHeaders.ContainsKey("Username"))
                    throw new MediatorException("UserNameHeaderEmpty", 1038, new List<ErrorItem> { new ErrorItem { Code = 3064, Desc = "", ParamName = "Username", ParamPath = "Header" } });


                dispatcherMessage.SetExtraValue("CoreUser", dispatcherMessage.RequestHeaders["Username"].FirstOrDefault());


                CommonHelper.ValidateInputs(inputRequestModel);
                inputRequestModel.BranchCode = CommonHelper.GetCoreConfigModel(dispatcherMessage, inputRequestModel, logger);
                if (!string.IsNullOrEmpty(inputRequestModel.BranchCode))
                    dispatcherMessage.SetExtraValue("Branch", inputRequestModel.BranchCode);
                dispatcherMessage.SecondaryBodyBytes = OutputRequestModel.CreateGroupPaymenAccountInfoInquiryRequest(inputRequestModel.SourceDepNum, inputRequestModel.IsoCode, inputRequestModel.BranchCode).ToSafeJson().ConvertToBytes();
                logger.LogInformation("CoreDeposit/GroupPaymenAccountInfoInquiry called");
                dispatcherMessage.RequestHeaders.TryAdd("UseCache", new string[] { "1" });
                var token = dispatcherMessage.GetExtraValue<string>("RESPONSE-MEDIATOR.OAUTH.GETTOKEN").JsonDeserialize<TokenModel>();
                dispatcherMessage.RequestHeaders.Add("accessToken", new string[] { token.ResultData.AccessToken }); 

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
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();

                var responseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModelGroupPaymenAccountInfoInquiry>();
                if (responseModel != null && responseModel.IsSuccess && responseModel.ResultData != null)
                {
                    inputRequest.SourceDepNum = responseModel?.ResultData?.AccountNumber;
                    inputRequest.CommissionDepositNumber = responseModel?.ResultData?.AccountNumber;
                    var documentType = dispatcherMessage.ApiOptions["Esb-In-DocumentType"];
                    dispatcherMessage.SetExtraValue("SOURCEISACCOUNT", true);
                    dispatcherMessage.SetExtraValue("DocumentType", documentType);
                    dispatcherMessage.SetExtraValue("PayaType", "GroupPaymentPaya");
                    dispatcherMessage.SetExtraValue("PayaTransferRequest", inputRequest.ToSafeJson());
                    dispatcherMessage.BodyBytes = inputRequest.ToJson().ConvertToBytes();
                    dispatcherMessage.IsPreMediationStep = true;
                    dispatcherMessage.FlowState = true;
                }
                else
                {
                    logger.LogInformation("GroupPaymenAccountInfoInquiry is unSuccess");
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
