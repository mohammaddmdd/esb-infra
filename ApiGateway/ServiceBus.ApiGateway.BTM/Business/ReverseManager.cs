using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Polly;
using ServiceBus.ApiGateway.BTM.Configs;
using ServiceBus.ApiGateway.BTM.DomainModels;
using ServiceBus.ApiGateway.BTM.Models;
using ServiceBus.ApiGateway.BTM.ResponseModels;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;

namespace ServiceBus.ApiGateway.BTM.Business
{
    public interface IReverseManager
    {
        Task<bool> DoIssueDocReverse(string billSerialNumber);
        Task<bool> DoBillChargeReverse(string model);
        Task<bool> DoChargingReverse(string model);
        Task<bool> DoPayaReverse(string transactionId);
        Task<bool> DoSatnaReverse(string transactionId);
        Task<bool> DoAssuranceReverse(string model);
    }

    public class ReverseManager : IReverseManager
    {
        private readonly ILogger<ReverseManager> _logger;
        private readonly Options _options;
        private readonly IRequestManager _requestManager;
        public ReverseManager(IOptions<Options> options, ILogger<ReverseManager> logger, IRequestManager requestManager)
        {
            _options = options.Value;
            _logger = logger;
            _requestManager = requestManager;
        }

        public async Task<bool> DoPayaReverse(string transactionId)
        {
            _logger.LogInformation($"Try to DoPayaReverse. transactionId: {transactionId}.");

            try
            {
                var requestContent =
                    $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                       <list version=""2"">
                         <usecases username=""{_options.Core.Username}"" password=""{_options.Core.Password}"" ip=""{_options.Core.IP}"" currentBranch=""{_options.Core.CurrentBranch}"">
                            <usecase name= ""reverse-ct-request"">
                             <parameter key=""transactionId"" value=""{transactionId}""/>
                            </usecase>
                         </usecases>
                       </list>";

                var response = await _requestManager.MakeDirectCoreServiceCall(requestContent, _options.Core.Url);

                if (string.IsNullOrWhiteSpace(response))
                    return false;

                dynamic serializedResult = null;
                await Policy<dynamic>
                    .Handle<InvalidOperationException>()
                    .FallbackAsync(async (cancellationToken) =>
                        serializedResult = await response.XmlDeserialize<GeneralVO>())
                    .ExecuteAsync(async () => serializedResult = await response.XmlDeserialize<ResponseModel>());

                if (serializedResult is ResponseModel model)
                {
                    var castModel = model;

                    //TODO MapPayaRsCodes
                    return castModel?.TransferMoneyReturnVOList?.First().RsCode == "DE_01"
                           || castModel?.TransferMoneyReturnVOList?.First().RsCode == "DE_33";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }

            return false;
        }

        public async Task<bool> DoSatnaReverse(string transactionId)
        {
            _logger.LogInformation($"Try to DoSatnaReverse. transactionId: {transactionId}.");

            try
            {
                var requestContent = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                    <list version=""2"">
                        <usecases username=""{_options.Core.Username}"" password=""{_options.Core.Password}"" ip=""{_options.Core.IP}"" currentBranch=""{_options.Core.CurrentBranch}"">
                            <usecase name= ""reverse-c2c-message"">
                                <parameter key=""transactionId"" value=""{transactionId}""/>
                            </usecase>
                        </usecases>
                    </list>";

                var response = await _requestManager.MakeDirectCoreServiceCall(requestContent, _options.Core.Url);

                if (string.IsNullOrWhiteSpace(response))
                    return false;

                dynamic serializedResult = null;
                await Policy<dynamic>
                    .Handle<InvalidOperationException>()
                    .FallbackAsync(async (cancellationToken) =>
                        serializedResult = await response.XmlDeserialize<GeneralVO>())
                    .ExecuteAsync(async () => serializedResult = await response.XmlDeserialize<ResponseModel>());

                if (serializedResult is ResponseModel model)
                {
                    var castModel = model;

                    //TODO MapSatnaRsCodes
                    return castModel?.TransferMoneyReturnVOList?.First().RsCode == "DE_01"
                           || castModel?.TransferMoneyReturnVOList?.First().RsCode == "DE_33";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }

            return false;
        }

        public async Task<bool> DoIssueDocReverse(string billSerialNumber)
        {
            _logger.LogInformation($"Try to DoIssueDocReverse {billSerialNumber}.");

            try
            {
                var requestContent =
                    $@"<list>
                        <usecases username=""{_options.Core.Username}"" password=""{_options.Core.Password}"" ip=""{_options.Core.IP}"" addressmode=""relative"" basedir=""/resources/service_patterns"" currentBranch=""{_options.Core.CurrentBranch}"">
                            <usecase subsystem=""deposit"" pattern=""cancel-deposit-transactions.txt"" name=""cancel-deposit-transactions"">
                                <request no=""1""/>
                                <request no=""2""/>
                                <request no=""3"">
                                <parameter key=""transferMoneyBill"" value=""{billSerialNumber}"" type=""constant""/>
                                </request>
                            </usecase>
                        </usecases>
                </list>";

                var response = await _requestManager.MakeDirectCoreServiceCall(requestContent, _options.Core.Url);

                if (string.IsNullOrWhiteSpace(response))
                    return false;

                dynamic serializedResult = null;
                await Policy<dynamic>
                    .Handle<InvalidOperationException>()
                    .FallbackAsync(async (cancellationToken) =>
                        serializedResult = await response.XmlDeserialize<GeneralVO>())
                    .ExecuteAsync(async () => serializedResult = await response.XmlDeserialize<ResponseModel>());

                if (serializedResult is ResponseModel model)
                {
                    var castModel = model;
                    return castModel.TransferMoneyReturnVOList?.First().RsCode == "DE_01"
                           || castModel.TransferMoneyReturnVOList?.First().RsCode == "DE_33";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }

            return false;
        }

        public async Task<bool> DoBillChargeReverse(string model)
        {
            _logger.LogInformation($"Try to Call ESB reverse BillCharge: {model}.");
            EsbResponse result = null;
            try
            {
                var request = new HttpRequestMessage
                {
                    RequestUri = new Uri($"{_options.Esb.BillChargeReverseUrl}"),
                    Method = HttpMethod.Post,
                    Content = new StringContent(model, Encoding.UTF8, "application/json")
                };
                result = await _requestManager.MakeRestReqToEsb(request);
                _logger.LogInformation($"Reverse billCharge response : {result.ToJson()} .");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }

            return result == null ? false : result.IsSuccess; ;
        }

        public async Task<bool> DoChargingReverse(string model)
        {
            _logger.LogInformation($"Try to Call ESB reverse charging: {model}.");
            EsbResponse result = null;
            try
            {
                var request = new HttpRequestMessage
                {
                    RequestUri = new Uri($"{_options.Esb.ChargingReverseUrl}"),
                    Method = HttpMethod.Post,
                    Content = new StringContent(model, Encoding.UTF8, "application/json")
                };
                result = await _requestManager.MakeRestReqToEsb(request);
                _logger.LogInformation($"Reverse Charging response : {result.ToJson()} .");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }

            return result?.IsSuccess ?? false;
        }

        public async Task<bool> DoAssuranceReverse(string model)
        {
            _logger.LogInformation($"Try to Call ESB reverse charging: {model}.");
            EsbResponse result = null;
            try
            {
                var request = new HttpRequestMessage
                {
                    RequestUri = new Uri($"{_options.Esb.AssuranceReverseUrl}"),
                    Method = HttpMethod.Post,
                    Content = new StringContent(model, Encoding.UTF8, "application/json")
                };
                result = await _requestManager.MakeRestReqToEsb(request);
                _logger.LogInformation($"Reverse Charging response : {result.ToJson()} .");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }

            return result?.IsSuccess ?? false;
        }
    
    }
}
