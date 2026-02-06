using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Mediator.Ex.TopUpGeneral.Confirmation.Shares;
using Mediator.Ex.TopUpGeneral.Confirmation.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace Mediator.Ex.TopUpGeneral.Confirmation
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                var validCompany = dispatcherMessage.ApiOptions[MediatorConst.ValidCompany].SplitString(",").Select(int.Parse).ToList();
                inputRequest.Validate(validCompany);

                var endPoints = dispatcherMessage.ApiOptions[MediatorConst.ConfirmationEndPoints].SplitString(",").ToList();

                var outputRequest = string.Empty;
                if (inputRequest.Company == (int)CompanyType.Ebtekar)
                {
                    var ebtekarData = EbtekarDataOutputRequest.Set(inputRequest);
                    outputRequest = ebtekarData.ToSafeJson();

                    var endPoint = endPoints.Find(a => a.ToLower().StartsWith("ebtekar:")).SplitString(":").LastOrDefault().ToLower();
                    dispatcherMessage.SetEndPoint(endPoint, true);
                }
                else
                    throw new MediatorException("CompanyHasNotBeenImplemented", (int)RsCodeType.TheVerificationServiceIsNotAvailableForTheSelectedOrganization);

                dispatcherMessage.SecondaryBodyBytes = outputRequest.ConvertToBytes();
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (string.IsNullOrEmpty(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("EndPointResponseIsNull", (int)RsCodeType.UnknownError);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>();
                if (response == null)
                    throw new MediatorException("ResponseIsNull", (int)RsCodeType.UnknownError);

                BaseResult result = null;
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                if (inputRequest.Company == (int)CompanyType.Ebtekar)
                    result = EbtekarResult.Create(response);
                else
                    throw new MediatorException("CompanyHasNotBeenImplemented", (int)RsCodeType.TheVerificationServiceIsNotAvailableForTheSelectedOrganization);

                dispatcherMessage.EndPointResponse = result.ToSafeJson();
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }
    }
}