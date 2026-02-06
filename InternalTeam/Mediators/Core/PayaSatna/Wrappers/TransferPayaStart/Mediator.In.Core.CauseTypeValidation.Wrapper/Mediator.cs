using Mediator.In.Core.CauseTypeValidation.Wrapper.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.In.Core.CauseTypeValidation.Wrapper
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                var bankCode = dispatcherMessage.ApiOptions["BankId"];

                dispatcherMessage.SetExtraValue("Detail", "LMAP");


                //dakheli 
                if (inputRequest.DestinationIban.Contains(".") || BankCodeValidation(bankCode, inputRequest.DestinationIban))
                {
                    dispatcherMessage.IsPreMediationStep = true;
                    return;
                }

                var outputReuqest = new OutputRequestModel();

                outputReuqest.CauseTypeCode = "LMAP";
                outputReuqest.Items =
                [
                    new Item
                    {
                        DepositOrIban = inputRequest.SourceDepNum,
                        IsExternal = BankCodeValidation(bankCode, inputRequest.SourceDepNum),
                        IsDebtor = true,
                        Customers = new List<Customer>()
                        {
                            new Customer(){CustomerNumber= inputRequest.CustomerNumber,NationalCode=inputRequest.NationalCode},
                        }

                    },
                    new Item
                    {
                        DepositOrIban = inputRequest.SentToCentralBankIban ?? inputRequest.DestinationIban,
                        IsExternal = BankCodeValidation(bankCode, inputRequest.DestinationIban),
                        IsDebtor = false,
                        Customers = new List<Customer>()
                        {
                            new Customer() { NationalCode = inputRequest.NationalCode }
                        }


                    },
                ];


                dispatcherMessage.SecondaryBodyBytes = outputReuqest.ToSafeJson().ConvertToBytes();
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.HttpMethod = HttpMethodType.Post;

            }

            catch (MediatorException)
            {

                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("UnHandledInflowExc", ex);
                throw new MediatorException("UnHandledInflowExc", 0);

            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {

            try
            {

                var detailType = dispatcherMessage.GetExtraValue<string>("Detail");
                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();


                //old implementation note:
                //modiriat naghdinegi 
                //if (detailType == "LMAP" || detailType == "10")
                //{
                //    if (response.IsSuccess)
                //        dispatcherMessage.SetExtraValue("CauseTypeValidationResult", true);
                //    else
                //        dispatcherMessage.SetExtraValue("CauseTypeValidationResult", false);
                //}
                //else
                //{
                //    if (response.IsSuccess)
                //        dispatcherMessage.SetExtraValue("CauseTypeValidationResult", false);
                //    else
                //        dispatcherMessage.SetExtraValue("CauseTypeValidationResult", true);
                //}



                // For "LMAP" or "10" a successful response means validation passed.
                // For other detail types a successful response means validation failed.
                var isSpecialDetail = string.Equals(detailType, "LMAP", StringComparison.OrdinalIgnoreCase)
                                      || string.Equals(detailType, "10", StringComparison.OrdinalIgnoreCase);

                var success = response?.IsSuccess ?? false;
                var causeTypeValidationResult = isSpecialDetail ? success : !success;

                //dispatcherMessage.SetExtraValue("CauseTypeValidationResult", causeTypeValidationResult);


                var maxAmount = dispatcherMessage.ApiOptions["ESB-In-PayaMaxAmount"];

                if (inputRequest.Amount > maxAmount.ToSafeLong() && !causeTypeValidationResult.ToSafeBool())
                {
                    var msg = await requestManager.GetResultMessageByRsCode(5768);
                    dispatcherMessage.EndPointResponse = new
                    {
                        IsSuccess = false,
                        msg.RsCode,
                        Message = msg.FaMessage,
                    }.ToSafeJson();
                    dispatcherMessage.FlowState = false;
                    return;
                }

            }
            catch (MediatorException)
            {

                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("UnHandledOutflowExc", ex);
                throw new MediatorException("UnHandledOutflowExc", 0);

            }
        }

        private bool BankCodeValidation(string bankId, string Iban)
        {
            try
            {
                var result = false;
                if (!Iban.ToLowerInvariant().StartsWith("ir") || Iban.ToLowerInvariant().Length != 26)
                    return result;
                if (Iban.Substring(4, 3) == bankId)
                    return result;
                else
                    return true;
            }
            catch (Exception ex)
            {

                throw;
            }
        }

    }


}
