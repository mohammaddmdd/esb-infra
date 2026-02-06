using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Mediator.Ex.TopUpGeneral.Inquiry.Models;
using Mediator.Ex.TopUpGeneral.Inquiry.Shares;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

//ESBEX-3280
namespace Mediator.Ex.TopUpGeneral.Inquiry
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

                var endpoints = dispatcherMessage.ApiOptions[MediatorConst.EndPoints].SplitString(",").ToList();
                var endpointUrl = string.Empty;
                var outputRequest = string.Empty;

                if (inputRequest.Ebtekar != null && inputRequest.Company == (int)CompanyName.Ebtekar)
                {
                    endpointUrl = endpoints.Find(x => x.ToLower().Contains(MediatorConst.Ebtekar)).SplitString(":").LastOrDefault();
                    var ebtekarOutputRequest = EbtekarOutputRequest.Create(inputRequest);
                    outputRequest = ebtekarOutputRequest.ToSafeJson();
                }
                else if(inputRequest.TopupParsian != null && inputRequest.Company == (int)CompanyName.TopupParsian)
                {
                    endpointUrl = endpoints.Find(x => x.ToLower().Contains(MediatorConst.Parsian)).SplitString(":").LastOrDefault();
                    var parsianOutputRequest = ParsianOutputRequest.Create(inputRequest);
                    outputRequest = parsianOutputRequest.ToSafeJson();
                }
                else
                    throw new MediatorException("DataOfCompanyNotImplemeted!!", (int)RsCodeType.IsNotPossibleToCallTheSelectedOrganization);

                dispatcherMessage.SetEndPoint(endpointUrl, true);
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
                dispatcherMessage.SecondaryBodyBytes = outputRequest.ConvertToBytes();
                dispatcherMessage.SetExtraValue(MediatorConst.CurrentCompany, inputRequest.Company);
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
                var inputCompany = dispatcherMessage.GetExtraValue<int>(MediatorConst.CurrentCompany);
                BaseResult result = null;

                if (inputCompany == (int)CompanyName.Ebtekar)
                {
                    var response = (dispatcherMessage.EndPointResponse?.JsonDeserialize<EbtekarResponse>()) ?? throw new MediatorException("EbtekarResponseIsNull", (int)RsCodeType.UnknownError);
                                            
                    result = EbtekarResult.Create(response, inputCompany);
                }
                else if (inputCompany == (int)CompanyName.TopupParsian)
                {
                    var response = (dispatcherMessage.EndPointResponse?.JsonDeserialize<ParsianResponse>()) ?? throw new MediatorException("TopupParsianResponseIsNull", (int)RsCodeType.UnknownError);

                    result = ParsianResult.Create(response, inputCompany);
                }
                else
                    throw new MediatorException("CompanyHasNotBeenImplemented", (int)RsCodeType.IsNotPossibleToCallTheSelectedOrganization);

                dispatcherMessage.EndPointResponse = result.ToSafeJson();
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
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
    }
}
