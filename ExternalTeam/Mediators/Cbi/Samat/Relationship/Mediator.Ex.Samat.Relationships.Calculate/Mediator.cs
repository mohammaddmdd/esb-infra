using Mediator.Ex.Samat.Relationships.Calculate.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.Samat.Relationships.Calculate.Helpers;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using Mediator.Ex.Samat.Relationships.Calculate.Shared;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Mediator.Ex.Samat.Relationships.Calculate.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Cache;
using Microsoft.Extensions.Logging;

//ESBEX-339//ESBEX-4003
namespace Mediator.Ex.Samat.Relationships.Calculate
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                List<EsbRelationsResponse> relationsResponse;

                var version = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.Version);
                #region Version3
                if (!string.IsNullOrWhiteSpace(version) && version == "3")
                {
                    var relationshipInInputRequestV3 = (dispatcherMessage.GetExtraValue<string>($"{MediatorConst.Response}-{MediatorConst.MediatorNameV3}")?.JsonDeserialize<RelationshipInputRequestV3>()) ?? throw new MediatorException("RelationshipInputRequestV3IsEmpty", (int)RsCodeType.InvalidServerResponse);

                    if (relationshipInInputRequestV3.IsSuccess && relationshipInInputRequestV3.ResultData != null)
                    {
                        relationsResponse = inputRequest.Relations.Select(s => new EsbRelationsResponse
                        {
                            NationalCode = s.NationalCode,
                            Status = relationshipInInputRequestV3.ResultData.Links.AnyNotNull()
                                       ? relationshipInInputRequestV3.ResultData.Links.Exists(n =>
                                           n.Target == s.NationalCode &&
                                           RelationshipLookup.TryGetRelationship(n.Description, out var rel) &&
                                           RelationshipLookup.GetCode(rel) == s.RelationType
                                         )
                                       : false
                        }).ToList();

                        var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                        var result = Result.Create(message, relationsResponse);

                        dispatcherMessage.EndPointResponse = result.ToSafeJson();
                        dispatcherMessage.ContentType = MediatorConst.JsonContentType;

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
                        dispatcherMessage.EndPointResponse = relationshipInInputRequestV3.ToSafeJson();
                        dispatcherMessage.ContentType = MediatorConst.JsonContentType;
                    }
                }
                #endregion
                #region Version2
                else
                {

                    var relationshipInInputRequest = (dispatcherMessage.GetExtraValue<string>($"{MediatorConst.Response}-{MediatorConst.MediatorName}")?.JsonDeserialize<RelationshipInputRequest>()) ?? throw new MediatorException("RelationshipInputRequestIsEmpty", (int)RsCodeType.InvalidServerResponse);

                    if (relationshipInInputRequest.IsSuccess && relationshipInInputRequest.ResultData != null)
                    {
                        if (inputRequest.CustomerType == 1)
                        {
                            relationsResponse = inputRequest.Relations.Select(s => new EsbRelationsResponse
                            {
                                NationalCode = s.NationalCode,
                                Status = relationshipInInputRequest.ResultData.RealPersons.AnyNotNull()
                                ? relationshipInInputRequest.ResultData.RealPersons.Exists(x => x.RealRelations.Any(n => n.PersonNin == s.NationalCode && n.RelationType.Equals(s.RelationType, StringComparison.OrdinalIgnoreCase)))
                                : false
                            }).ToList();
                        }
                        else
                        {
                            relationsResponse = inputRequest.Relations.Where(s => s.NationalCode.Length == 10)?.Select(s => new EsbRelationsResponse
                            {
                                NationalCode = s.NationalCode,
                                Status = relationshipInInputRequest.ResultData.RealPersons.AnyNotNull()
                                ? relationshipInInputRequest.ResultData.RealPersons.Any(x => x.RealRelations.Exists(n => n.PersonNin == s.NationalCode && n.RelationType.Equals(s.RelationType, StringComparison.OrdinalIgnoreCase)))
                                : false
                            }).ToList();

                            var legalRelationsResponse = inputRequest.Relations.Where(s => s.NationalCode.Length == 11).Select(s => new EsbRelationsResponse
                            {
                                NationalCode = s.NationalCode,
                                Status = relationshipInInputRequest.ResultData.LegalPersons != null && relationshipInInputRequest.ResultData.LegalPersons.LegalRelations.AnyNotNull()
                                ? relationshipInInputRequest.ResultData.LegalPersons.LegalRelations.Exists(x => x.LegalNin == s.NationalCode && x.RelationType.Equals(s.RelationType.ToSafeString(), StringComparison.OrdinalIgnoreCase))
                                : false
                            }).ToList();

                            relationsResponse.AddRange(legalRelationsResponse);
                        }

                        var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                        var result = Result.Create(message, relationsResponse);

                        dispatcherMessage.EndPointResponse = result.ToSafeJson();
                        dispatcherMessage.ContentType = MediatorConst.JsonContentType;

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
                        dispatcherMessage.EndPointResponse = relationshipInInputRequest.ToSafeJson();
                        dispatcherMessage.ContentType = MediatorConst.JsonContentType;
                    }
                }
                #endregion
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
