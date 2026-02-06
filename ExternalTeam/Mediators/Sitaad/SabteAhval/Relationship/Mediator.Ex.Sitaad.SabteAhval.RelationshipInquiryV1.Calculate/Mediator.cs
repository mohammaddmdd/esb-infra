
using Mediator.Ex.Sitaad.SabteAhval.RelationshipInquiryV1.Calculate.Models.SubModels;
using Mediator.Ex.Sitaad.SabteAhval.RelationshipInquiryV1.Calculate.Helpers;
using Mediator.Ex.Sitaad.SabteAhval.RelationshipInquiryV1.Calculate.Shared;
using Mediator.Ex.Sitaad.SabteAhval.RelationshipInquiryV1.Calculate.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Cache;
using Microsoft.Extensions.Logging;

//ESBEX-3401
namespace Mediator.Ex.Sitaad.SabteAhval.RelationshipInquiryV1.Calculate
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var relationshipInquiryInputRequest = (dispatcherMessage.GetExtraValue<string>($"{MediatorConst.Response}-{MediatorConst.MediatorName}")?.JsonDeserialize<RelationshipInquiryInputRequest>()) ?? throw new MediatorException("RelationshipInquiryIsEmpty", (int)RsCodeType.UnknownError);
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                if (relationshipInquiryInputRequest.IsSuccess && relationshipInquiryInputRequest.ResultData != null && relationshipInquiryInputRequest.ResultData.Payload.AnyNotNull())
                {
                    var relationsResponse = inputRequest.Relations.Select(s => new EsbRelationsResponse
                    {
                        NationalCode = s.NationalCode,
                        Status = relationshipInquiryInputRequest.ResultData.Payload.AnyNotNull() 
                        ? relationshipInquiryInputRequest.ResultData.Payload.Exists(x => x.PersonNin == s.NationalCode.ToSafeLong() && x.RelationType.Equals(s.RelationType.ToSafeString(), StringComparison.OrdinalIgnoreCase)) 
                        : false
                    }).ToList();

                    var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                    var result = Result.Create(message, relationsResponse);

                    dispatcherMessage.EndPointResponse = result.ToSafeJson();
                    dispatcherMessage.ContentType = MediatorConst.JsonContentType;

                    dispatcherMessage.ResponseHeaders = new Dictionary<string, string[]>();

                    var fromCache = dispatcherMessage.GetExtraValue<string>(MediatorConst.FromCache);
                    var cacheDateTime = dispatcherMessage.GetExtraValue<string>(MediatorConst.CacheDateTime);

                    var responseHeaders = new Dictionary<string, string>();
                    if (!string.IsNullOrWhiteSpace(fromCache))
                        responseHeaders.Add(MediatorConst.FromCache, fromCache);
                    if (!string.IsNullOrWhiteSpace(cacheDateTime))
                        responseHeaders.Add(MediatorConst.CacheDateTime, cacheDateTime);

                    if (responseHeaders.Any())
                        CommonHelper.AddResponseHeaders(dispatcherMessage, responseHeaders);
                }
                else
                {
                    dispatcherMessage.EndPointResponse = relationshipInquiryInputRequest.ToSafeJson();
                    dispatcherMessage.ContentType = MediatorConst.JsonContentType;
                }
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
