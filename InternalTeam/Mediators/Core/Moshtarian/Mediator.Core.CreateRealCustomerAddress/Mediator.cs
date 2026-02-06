using Mediator.Core.CreateRealCustomerAddress.Common;
using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Text.RegularExpressions;

namespace Mediator.Core.CreateRealCustomerAddress
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var request = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                Helpers.ValidateRequest(request);
                var options = dispatcherMessage.ApiOptions;
                var bankName = options["BankName"];
                if ((bankName.ToLower() == "sepah" || bankName.ToLower() == "resalat") && string.IsNullOrEmpty(request.PhoneNo)
                    || IsBadRequest(request, bankName))
                    throw new MediatorException("Invalid input data", 1038);

                var userName = options["CoreHttpUsecaseRunnerUsername"];
                var password = options["CoreHttpUsecaseRunnerPassword"];
                var ip = options["CoreHttpUsecaseRunnerIP"];
                var currentBranch = options["CoreHttpUsecaseRunnerCurrentBranch"];


                dispatcherMessage.X_Www_Form_Urlencoded_Content = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                    <list>
                        <usecases  username=""{userName}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"" addressmode=""relative"" basedir=""/resources/service_patterns"">
                            <usecase pattern=""create-address-to-customer-for-service.txt"" subsystem=""customer"" name=""create-address-to-customer-for-service"">
                                <request no=""1"">
                                    <parameter key=""customerNumber"" value=""{request.CustomerNumber}"" type=""constant""/>
                                    <parameter key=""postalCode"" value=""{request.PostalCode}"" type=""constant""/>
                                    <parameter key=""phoneNo"" value=""{request.PhoneNo}"" type=""constant""/>
                                    <parameter key=""addressType"" value=""select id from CategoryElement as C where value ='{request.AddressType}'"" type=""query"" />
                                    <parameter key=""provinceCode"" value=""select id from State as C where name='{request.ProvinceCode}'"" type=""query""/>
                                    <parameter key=""cityCode"" value=""select id from City as C where name='{request.CityCode}'"" type=""query""/>
                                    <parameter key=""street"" value=""{request.Street}"" type=""constant""/>
                                    <parameter key=""alley"" value=""{request.Alley}"" type=""constant""/>
                                    <parameter key=""plaque"" value=""{request.Plaque}"" type=""constant""/>
                                    <parameter key=""floor"" value=""{request.floor}"" type=""constant""/>
                                    <parameter key=""unit"" value=""{request.Unit}"" type=""constant""/>
                                </request>
                            </usecase>
                        </usecases>
                    </list>";
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            dynamic deserializationResponse = null;
            await Policy<dynamic>
                .Handle<InvalidOperationException>()
                .FallbackAsync(async cancellationToken => deserializationResponse = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                .ExecuteAsync(async () => deserializationResponse = await dispatcherMessage.EndPointResponse.XmlDeserialize<EsbCustomerAddressVO>());

            string endpointResponse;
            if (deserializationResponse is EsbCustomerAddressVO response)
            {
                var message = await requestManager.GetThirdPartyResultMessages("Core", response.RsCode);
                endpointResponse = message.RsCode == 1 ?
                    SetSuccessResult(message, response) :
                    SetUnsuccessResult(message, response.ErrorMessage);
            }
            else
            {
                var generalResponse = deserializationResponse as GeneralVO;
                var message = await requestManager.GetThirdPartyResultMessages("Core", generalResponse.rsCode);
                endpointResponse = SetUnsuccessResult(message, generalResponse.errorMessage);
            }

            dispatcherMessage.EndPointResponse = endpointResponse;
            dispatcherMessage.ContentType = "application/json";
        }
        private bool IsBadRequest(RequestModel request, string bankName)
        {
            if (bankName.ToLower() == "resalat" || bankName.ToLower() == "sepah")
            {
                var regex = new Regex(@"^\d+$");
                if (!regex.IsMatch(request.PhoneNo))
                    return true;

            }
            if (request.AddressType.Trim() != "محل کار" && request.AddressType.Trim() != "محل سکونت")
                return true;

            return request.PostalCode.Length != 10;
        }
        private string SetSuccessResult(Message message, EsbCustomerAddressVO esbCustomerAddress)
        {
            return new
            {
                IsSuccess = true,
                message.RsCode,
                Message = message.FaMessage,
                TransactionDate = esbCustomerAddress.ResponseDateTime
            }.ToJson();
        }
        private string SetUnsuccessResult(Message message, string errorMessage)
        {
            return new
            {
                IsSuccess = false,
                message.RsCode,
                Message = errorMessage,
            }.ToJson();
        }


    }
}
