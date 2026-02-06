using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Mediator.Ex.Chakad.ChallengeCode.Order.Models;
using Mediator.Ex.Chakad.ChallengeCode.Order.Shares;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.Chakad.ChallengeCode.Order.Models.SubModels;

namespace Mediator.Ex.Chakad.ChallengeCode.Order
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var proxySelfCallResponse = dispatcherMessage.GetExtraValue<string>($"{MediatorConst.Response}-{MediatorConst.ProxySelfCallMediatorName}");
                var searchCustomerByNumberInputRequest = proxySelfCallResponse?.JsonDeserialize<SearchCustomerByNumberResultInputRequest>();
                if (searchCustomerByNumberInputRequest == null)
                    throw new MediatorException("BodyRequestIsNull.", (int)RsCodeType.InvalidServerResponse);

                if (!searchCustomerByNumberInputRequest.IsSuccess || searchCustomerByNumberInputRequest.RsCode != (int)RsCodeType.SuccessResult)
                    dispatcherMessage.EndPointResponse = searchCustomerByNumberInputRequest.ToSafeJson();
                else
                {
                    if (searchCustomerByNumberInputRequest.ResultData == null || !searchCustomerByNumberInputRequest.ResultData.Any())
                        throw new MediatorException("ResponseRequestIsNull.", (int)RsCodeType.InvalidServerResponse);

                    CustomerChallengeCode customer = null;
                    OrganizationChallengeCode organization = null;
                    foreach (var result in searchCustomerByNumberInputRequest.ResultData.Where(x => x.IsSuccess && x.RsCode == (int)RsCodeType.SuccessResult))
                    {
                        if (result.ResultData != null && !string.IsNullOrWhiteSpace(result.ResultData.Shahab) && !string.IsNullOrWhiteSpace(result.ResultData.NationalCode) && !string.IsNullOrWhiteSpace(result.ResultData.CustomerType))
                        {
                            if (result.ResultData.NationalCode == inputRequest.CustomerNationalCode)
                                customer = CustomerChallengeCode.Create(result);
                            else if (result.ResultData.NationalCode == inputRequest.OrganizationNationalCode)
                                organization = OrganizationChallengeCode.Create(result);
                        }
                    }
                    if (customer == null)
                        throw new MediatorException("CustomerIsNull.", (int)RsCodeType.InvalidServerResponse);
                    if (organization == null && !string.IsNullOrWhiteSpace(inputRequest.OrganizationNationalCode))
                        throw new MediatorException("OrganizationIsNull.", (int)RsCodeType.InvalidServerResponse);

                    var bankId = dispatcherMessage.ApiOptions[MediatorConst.BankId];
                    var cellPhoneNumber = string.IsNullOrWhiteSpace(inputRequest.OrganizationNationalCode)
                        ? searchCustomerByNumberInputRequest.ResultData.Where(x => x.ResultData.NationalCode == inputRequest.CustomerNationalCode).First()?.ResultData?.CellPhoneNumber
                        : searchCustomerByNumberInputRequest.ResultData.Where(x => x.ResultData.NationalCode == inputRequest.OrganizationNationalCode).First()?.ResultData?.CellPhoneNumber;

                    var outputRequest = OutputRequest.Create(inputRequest, customer, organization, cellPhoneNumber, bankId);
                    dispatcherMessage.SetExtraValue($"{MediatorConst.Request}-{MediatorConst.ChallengeMediatorName}", outputRequest.ToSafeJson());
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
    }
}