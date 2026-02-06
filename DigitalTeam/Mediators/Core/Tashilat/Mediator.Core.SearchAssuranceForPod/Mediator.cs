using Mediator.Core.SearchAssuranceForPod.Models;
using Mediator.Core.SearchAssuranceForPod.Shared;
using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.Core.SearchAssuranceForPod
{
    /// <summary>
    /// ESBDGT-576
    /// سرویس دریافت لیست وثایق
    /// </summary>
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestItem = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                if (IsBadRequest(requestItem))
                {
                    var message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.WrongInputParameters);
                    dispatcherMessage.EndPointResponse = new
                    {
                        IsSuccess = false,
                        message.RsCode,
                        Message = message.FaMessage,
                        ErrorList = new[] {
                            new { Code = (int)RsCodeTypes.WrongInputParameters, Desc = "", ParamName = ConstVariables.PropertySerial },
                            new { Code = (int)RsCodeTypes.WrongInputParameters, Desc = "", ParamName = ConstVariables.PropertyCustomerNumber }
                        }
                    }.ToJson();
                    return;
                }

                var username = dispatcherMessage.ApiOptions[Settings.Username];
                var password = dispatcherMessage.ApiOptions[Settings.Password];
                var ip = dispatcherMessage.ApiOptions[Settings.IP];
                var currentBranch = dispatcherMessage.ApiOptions[Settings.CurrentBranch];

                dispatcherMessage.X_Www_Form_Urlencoded_Content = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
<list version=""2"">
    <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
        <usecase name=""search-assurance-for-pod"">
            <parameter key=""serial"" value=""{requestItem.Serial}""/>
            <parameter key=""minExpireDate"" value=""{requestItem.MinExpireDate}""/>
            <parameter key=""customerNumber"" value=""{requestItem.CustomerNumber}""/>
            <parameter key=""assuranceTypeCodes"" value=""{string.Join("#", requestItem.AssuranceTypeCodes)}""/>
        </usecase>
    </usecases>
</list>";

                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = ConstVariables.ContentTypeUrlEncoded;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch(exception.Message, exception);
                throw new MediatorException(exception.Message, (int)RsCodeTypes.UnknownError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            dynamic deserializedResult = null;

            await Policy<dynamic>
            .Handle<InvalidOperationException>()
            .FallbackAsync(async (cancellationToken) => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
            .ExecuteAsync(async () => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<Response>());

            string endpointResponse;
            try
            {
                if (deserializedResult is Response result)
                {
                    if (result.SearchAssuranceVO.Any())
                    {
                        var message = await requestManager.GetThirdPartyResultMessages(ConstVariables.CoreSource, result.SearchAssuranceVO.First().RsCode);
                        endpointResponse = result.SearchAssuranceVO.Any(x => x.RsCode.ToLower() == ConstVariables.CoreSuccsessCode) ?
                            SetSuccessfulResult(message.FaMessage, message.RsCode, result.SearchAssuranceVO) :
                            SetUnsuccessfulResult(result.SearchAssuranceVO.First().ErrorMessage, message.RsCode);
                    }
                    else
                    {
                        var message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.RecordNotFound);
                        endpointResponse = SetSuccessfulResult(message.FaMessage, message.RsCode, null);
                    }
                }
                else
                {
                    var generalVoResult = deserializedResult as GeneralVO;
                    var message = await requestManager.GetThirdPartyResultMessages(ConstVariables.CoreSource, generalVoResult.rsCode);
                    var errorMessage = string.IsNullOrEmpty(generalVoResult.errorMessage) ? message.FaMessage : generalVoResult.errorMessage;
                    endpointResponse = SetUnsuccessfulResult(errorMessage, message.RsCode);
                }
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch(exception.Message, exception);
                throw new MediatorException(exception.Message, (int)RsCodeTypes.UnknownError);
            }
            dispatcherMessage.EndPointResponse = endpointResponse;
            dispatcherMessage.ContentType = ConstVariables.ContentTypeApplicationJson;
        }

        private string SetSuccessfulResult(string message, int rsCode, List<SearchAssuranceVO> searchLoanFiles)
        {
            return new
            {
                IsSuccess = true,
                RsCode = rsCode,
                Message = message,
                ResultData = searchLoanFiles?.Where(s => s.RsCode.ToLower() == ConstVariables.CoreSuccsessCode).Select(s => new
                {
                    s.CustomerName,
                    s.CustomerNumber,
                    s.MortgageDate,
                    s.MortgageDuration,
                    s.RemainingPrice,
                    s.AssuranceSerial,
                    s.MortgagePrice,
                    s.AssuranceTypeCode,
                    s.AssuranceType,
                    s.AssurancePrice,
                    s.IsSpecial,
                    s.CurrencySwiftCode,
                    s.UsedMortgagePrice,
                    s.ActualUsedMortgagePrice,
                    s.EstateMainPlaqueNumber,
                    s.EstateSecondaryPlaqueNumber,
                    s.CreateDate,
                    s.AssuranceTypeId,
                    AssuranceUsages = s.AssuranceUsages?.SearchAssuranceUsageVO
                })
            }.ToJson();
        }

        private string SetUnsuccessfulResult(string message, int rsCode)
        {
            return new
            {
                IsSuccess = false,
                RsCode = rsCode,
                Message = message
            }.ToJson();
        }

        private bool IsBadRequest(InputRequest requestItem)
        {
            return string.IsNullOrEmpty(requestItem.Serial) && string.IsNullOrEmpty(requestItem.CustomerNumber);
        }
    }
}
