using Mediator.Dgt.PodDgt.GetBusinessAccountInfo.Result.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;
using Mediator.Dgt.PodDgt.GetBusinessAccountInfo.Result.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Mediator.Dgt.PodDgt.GetBusinessAccountInfo.Result.Models.ResponseModels;

namespace Mediator.Dgt.PodDgt.GetBusinessAccountInfo.Result
{

    /// <summary>
    /// ESBDGT-718 
    /// نیاز به اصلاح نام کسب و کار در سرویس PodDgt/GetBusinessAccountInfo توسط پاد
    /// </summary>
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inquiryPodResult = dispatcherMessage.GetExtraValue<string>($"{ConstVariables.PrefixResult}-{ConstVariables.InquiryPodAccountOrder}");
                var resultModel = inquiryPodResult.JsonDeserialize<ResultModel>();
                if (resultModel.IsSuccess)
                {
                    if (string.IsNullOrWhiteSpace(resultModel.ResultData.AccountInfo.BusinessNationalCode))
                    {
                        //resultModel.ResultData.AccountInfo.OwnerNationalCode;// ba in beram core 
                        //dispatcherMessage.SetExtraValue($"{ConstVariables.NationalCode}", resultModel.ResultData.AccountInfo.OwnerNationalCode);
                        //var outputRequest = OutputRequest.Create(resultModel.ResultData.AccountInfo.OwnerNationalCode);
                        //var outputRequest = OutputRequest.Create(resultModel.ResultData.AccountInfo.OwnerNationalCode).ToSafeJson();

                        //dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson();
                        dispatcherMessage.SecondaryBodyBytes = OutputRequest.Create(resultModel.ResultData.AccountInfo.OwnerNationalCode).ToSafeJson().ConvertToBytes();

                        dispatcherMessage.ContentType = ConstVariables.ContentTypeApplicationJson;
                        dispatcherMessage.HttpMethod = HttpMethodType.Post;
                    }
                    else
                    {
                        dispatcherMessage.EndPointResponse = inquiryPodResult;
                        dispatcherMessage.IsPreMediationStep = true;
                    }
                }
                else
                {
                    dispatcherMessage.EndPointResponse = inquiryPodResult;
                    dispatcherMessage.IsPreMediationStep = true;
                }


            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {

            //dispatcherMessage.EndPointResponse
            try
            {
                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<SerachRealCustomerResult>();
                var inquiryPodResult = dispatcherMessage.GetExtraValue<string>($"{ConstVariables.PrefixResult}-{ConstVariables.InquiryPodAccountOrder}");
                var resultAccountInfo = inquiryPodResult.JsonDeserialize<ResultModel>();
                if (response.IsSuccess)
                {

                    if (string.IsNullOrWhiteSpace(response.ResultData.NameDescPe))
                    {
                        resultAccountInfo.ResultData.AccountInfo.OwnerFullName = $"{response.ResultData.FirstName} {response.ResultData.LastName}";
                        resultAccountInfo.ResultData.AccountInfo.OwnerFirstName = response.ResultData.FirstName;
                        resultAccountInfo.ResultData.AccountInfo.OwnerLastName = response.ResultData.LastName;
                        resultAccountInfo.ResultData.AccountInfo.OwnerShahabCode = response.ResultData.Shahab;

                    }
                    else
                    {
                        resultAccountInfo.ResultData.AccountInfo.OwnerFullName = response.ResultData.NameDescPe;
                        resultAccountInfo.ResultData.AccountInfo.OwnerShahabCode = response.ResultData.Shahab;
                    }

                    dispatcherMessage.EndPointResponse = resultAccountInfo.ToSafeJson();
                }
                else
                {
                    dispatcherMessage.EndPointResponse = ResultModel.Create(response).ToSafeJson();
                    //chi bedam   
                }
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
            }
        }

    }
}