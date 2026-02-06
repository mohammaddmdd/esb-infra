using Microsoft.Extensions.Logging;
using Mediator.Ex.TopUpGeneral.Purchase.Models;
using Mediator.Ex.TopUpGeneral.Purchase.Shares;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Ex.TopUpGeneral.Purchase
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

                var purchaseEndPoints = dispatcherMessage.ApiOptions[MediatorConst.PurchaseEndPoints].SplitString(",").ToList();

                string endPoint = null;

                switch (inputRequest.Company)
                {
                    case (int)CompanyType.Ebtekar:
                        {
                            EbtekarOutputRequest outputRequest;
                            if (inputRequest.Action == (int)ActionType.Charge)
                            {
                                outputRequest = EbtekarChargeDataOutputRequest.Set(inputRequest);
                                endPoint = purchaseEndPoints.Find(a => a.ToLower().StartsWith("ebtekarreserve:")).SplitString(":").LastOrDefault();
                            }
                            else if (inputRequest.Action == (int)ActionType.InternetPack)
                            {
                                outputRequest = EbtekarInternetPackDataOutputRequest.Set(inputRequest);
                                endPoint = purchaseEndPoints.Find(a => a.ToLower().StartsWith("ebtekarinternetpackreserve:")).SplitString(":").LastOrDefault();
                            }
                            else
                                throw new MediatorException("InvalidOperationType", (int)RsCodeType.InvalidOperationType);

                            dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ConvertToBytes();
                            break;
                        }
                    case (int)CompanyType.ParsianTopup:
                        {
                            ParsianOutputRequest outputRequest;
                            var parsianTopupTerminalNo = SystemSettings.RequestManagerOptions.MediatorOptions["ParsianTopupTerminalNo"];
                            outputRequest = ParsianOutputRequest.Set(inputRequest, parsianTopupTerminalNo);
                            endPoint = purchaseEndPoints.Find(a => a.ToLower().StartsWith("parsiantopup:")).SplitString(":").LastOrDefault();
                            dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ConvertToBytes();
                            break;
                        }
                    default:
                        throw new MediatorException("CompanyHasNotBeenImplemented", (int)RsCodeType.IsNotPossibleToCallTheSelectedOrganization);
                }

                dispatcherMessage.SetEndPoint(endPoint, true);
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

                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                BaseResult result = null;
                EbtekarResponse ebtekarResponse;
                ParsianTopupSaleResponse parsianResponse;

                if (inputRequest.Company == (int)CompanyType.Ebtekar)
                {
                    ebtekarResponse = dispatcherMessage.EndPointResponse.JsonDeserialize<EbtekarResponse>();
                    if (ebtekarResponse == null)
                        throw new MediatorException("EbtekarResponseIsNull", (int)RsCodeType.UnknownError);
                    if (inputRequest.Company == (int)CompanyType.Ebtekar)
                        result = EbtekarResult.Create(inputRequest, ebtekarResponse);
                }
                else if (inputRequest.Company == (int)CompanyType.ParsianTopup)
                {
                    parsianResponse = dispatcherMessage.EndPointResponse.JsonDeserialize<ParsianTopupSaleResponse>();
                    if (parsianResponse == null)
                        throw new MediatorException("ParsianTopupSaleResponseIsNull", (int)RsCodeType.UnknownError);
                    result = ParsianResult.Create(inputRequest, parsianResponse);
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
