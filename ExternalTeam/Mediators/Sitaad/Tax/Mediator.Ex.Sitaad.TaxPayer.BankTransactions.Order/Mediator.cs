using ResultData = Mediator.Ex.Sitaad.TaxPayer.BankTransactions.Order.Models.SubModels.ResultData;
using Mediator.Ex.Sitaad.TaxPayer.BankTransactions.Order.Models;
using Mediator.Ex.Sitaad.TaxPayer.BankTransactions.Order.Shared;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using System;
using Mediator.Ex.Sitaad.TaxPayer.BankTransactions.Order.Models.SubModels;

namespace Mediator.Ex.Sitaad.TaxPayer.BankTransactions.Order
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.GetExtraValue<string>($"ExBiResult").JsonDeserialize<InputRequest>();

                Message message;
                Result result;
                if (!inputRequest.IsSuccess)
                {
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse);
                    result = Result.Create(message);
                    dispatcherMessage.EndPointResponse = result.ToSafeJson();
                }
                else
                {
                    List<OutputRequest> outputRequest;
                    
                    var body = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<BodyByte>();
                    if (inputRequest?.ResultData is null)
                    {
                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.RecordNotFoundGeneral);

                        outputRequest = GenerateNotFoundOutput(body);
                    }
                    else
                    {
                        var sortedData = inputRequest.ResultData.Details.OrderBy(x => x.Id.ToSafeLong());
                        var item = sortedData.Skip((body.PageIndex - 1) * body.PageSize).Take(body.PageSize).ToList();

                        logger.LogInformation($"CurrentPageIndex: {body.PageIndex} - PageSize: {body.PageSize} - Remain Count Of Package : {inputRequest.ResultData.TotalCount - (body.PageIndex * body.PageSize)}");

                        outputRequest = GenerateOutput(item);
                    }
                    dispatcherMessage.BodyBytes = outputRequest.ToSafeJson().ConvertToBytes();
                    dispatcherMessage.HttpMethod = HttpMethodType.Post;
                    dispatcherMessage.IsPreMediationStep = true;
                }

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

        #region PRIVATE METHODS

        private static List<OutputRequest> GenerateOutput(List<Detail> details)
        {
            var outputRequestList = new List<OutputRequest>();
            outputRequestList = details.Select(OutputRequest.Set).ToList();

            return outputRequestList;
        }

        private static List<OutputRequest> GenerateNotFoundOutput(BodyByte body)
        {
            var outputRequestList = new List<OutputRequest>();
            var outputRequest = OutputRequest.SetNotFound(body);
            outputRequestList.Add(outputRequest);

            return outputRequestList;
        }
        #endregion
    }
}