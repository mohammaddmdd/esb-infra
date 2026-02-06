using Mediator.Ex.TaxPayer.BankTransactions.Order.Models.SubModels;
using Mediator.Ex.TaxPayer.BankTransactions.Order.Helper;
using Mediator.Ex.TaxPayer.BankTransactions.Order.Models;
using Mediator.Ex.TaxPayer.BankTransactions.Order.Shared;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using System;

namespace Mediator.Ex.TaxPayer.BankTransactions.Order
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var IsProccessBiResult = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.IsProccess);
                var callTax = dispatcherMessage.MediatorNamespaces.Any(a => a.Equals(MediatorConst.TaxMediatorName, StringComparison.OrdinalIgnoreCase));
                var biResponseStr = dispatcherMessage.GetExtraValue<string>(MediatorConst.ExBiResult);
                if (callTax)
                {

                    var biResponse = biResponseStr?.JsonDeserialize<InputRequest>();

                    if (biResponse.IsSuccess)
                    {
                        var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<BodyData>();
                        if (biResponse?.ResultData is null)
                        {
                            var request = new List<OmurMaliatiData> { OmurMaliatiData.SetNotFound(inputRequest) };
                            dispatcherMessage.SetExtraValue(MediatorConst.ExtraOutput, request.ToSafeJson());
                        }
                        else
                        {
                            var isActivePagingByBi = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.IsSendPagination);
                            if (isActivePagingByBi.ToSafeBool())
                            {
                                var request = biResponse.ResultData.Report.Select(OmurMaliatiData.Set).ToList();
                                dispatcherMessage.SetExtraValue(MediatorConst.ExtraOutput, request.ToSafeJson());
                            }
                            else
                            {
                                var filterRequest = biResponse.ResultData.Report.Skip((int)(inputRequest.PageIndex * inputRequest.PageSize)).Take((int)inputRequest.PageSize).ToList();
                                var request = filterRequest.Select(OmurMaliatiData.Set).ToList();
                                dispatcherMessage.SetExtraValue(MediatorConst.ExtraOutput, request.ToSafeJson());
                            }
                        }
                        dispatcherMessage.IsPreMediationStep = true;
                        return;
                    }
                    else
                    {
                        dispatcherMessage.EndPointResponse = biResponseStr;
                        dispatcherMessage.FlowState = false;
                        return;
                    }
                }
                else if (!IsProccessBiResult.ToSafeBool())
                {
                    var result = biResponseStr.JsonDeserialize<InputRequestBase>();
                    dispatcherMessage.EndPointResponse = result.ToSafeJson();
                    dispatcherMessage.FlowState = false;
                    return;
                }
                else
                {
                    var outputRequestList = new List<OutputRequest>();
                    var body = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<BodyData>();
                    var biResponse = biResponseStr?.JsonDeserialize<InputRequest>();

                    if (biResponse?.ResultData is null)
                        outputRequestList.Add(OutputRequest.SetNotFound(body));
                    else
                    {
                        if (body.PageDetails != null && body.PageDetails.Any())
                        {
                            var useCache = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.UseCache).ToSafeBool();
                            var reports = biResponse.ResultData?.Report?.OrderBy(x => x.Id.ToSafeLong());

                            foreach (var item in body.PageDetails)
                            {
                                var pack = reports.Skip((int)(item.PageIndex * item.PageSize)).Take((int)item.PageSize).ToList();
                                logger.LogInformation($"CurrentPageIndex: {item.PageIndex} - PageSize: {item.PageIndex} - Remain Count Of Package : {body.PageDetails.Count - (item.PageIndex * item.PageSize)}");

                                outputRequestList.Add(OutputRequest.Set(pack, body, item.PageIndex));

                                if (useCache)
                                {
                                    var redisKey = $"TaxPayer:{body.NationalCode}:{item.PageIndex}:{item.PageSize}:{body.ReferenceNumber}";
                                    var expireTime = TimeSpan.FromSeconds(CommonHelper.GetConfig(dispatcherMessage, MediatorConst.ExpireTime).ToSafeDouble());
                                    await cacheService.SetKey(redisKey, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.ffffff"), expireTime);
                                }
                            }
                        }
                        else
                        {
                            var reports = biResponse.ResultData?.Report?.OrderBy(x => x.Id.ToSafeLong());
                            var pageSize = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.pageSize).ToSafeInt();
                            var count = (decimal)biResponse?.ResultData?.TotalCount / (decimal)pageSize;
                            int totalPagination = Convert.ToInt32(Math.Ceiling(count));
                            var counter = totalPagination > 1 ? totalPagination : 1;
                            var useCache = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.UseCache).ToSafeBool();
                            var ExpireTime = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.ExpireTime);

                            for (var pageIndex = 0; pageIndex < counter; pageIndex++)
                            {
                                var pack = reports.Skip(pageIndex * pageSize).Take(pageSize).ToList();

                                logger.LogInformation($"CurrentPageIndex: {pageIndex} - PageSize: {pageSize} - Remain Count Of Package : {biResponse.ResultData.TotalCount - (pageIndex * pageSize)}");

                                outputRequestList.Add(OutputRequest.Set(pack, body, pageIndex));

                                if (useCache)
                                {
                                    var redisKey = $"TaxPayer:{body.NationalCode}:{pageIndex}:{pageSize}:{body.ReferenceNumber}";
                                    var expireTime = TimeSpan.FromSeconds(CommonHelper.GetConfig(dispatcherMessage, MediatorConst.ExpireTime).ToSafeDouble());
                                    await cacheService.SetKey(redisKey, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.ffffff"), expireTime);
                                }
                            }
                        }
                    }

                    var response = outputRequestList.ToSafeJson();
                    dispatcherMessage.SecondaryBodyBytes = response.ConvertToBytes();
                    dispatcherMessage.HttpMethod = HttpMethodType.Post;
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

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dispatcherMessage.EndPointResponse = dispatcherMessage.GetExtraValue<string>(MediatorConst.ExBiResult);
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