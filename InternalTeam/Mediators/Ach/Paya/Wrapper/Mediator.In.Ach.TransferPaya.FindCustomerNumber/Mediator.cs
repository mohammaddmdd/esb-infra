using Mediator.In.Ach.TransferPaya.FindCustomerNumber.Helper;
using Mediator.In.Ach.TransferPaya.FindCustomerNumber.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.In.Ach.TransferPaya.FindCustomerNumber
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<NewPayaInputRequestModel>();
                dispatcherMessage.ApiOptions.TryGetValue("BankName", out var bankName);
                dispatcherMessage.ApiOptions.TryGetValue("ESB-In-ThreePartDepositBankName", out var bankNames);
                var banks = bankNames?.ToUpper().SplitString(",").ToList();
                bool isAccountNumber = false;
                isAccountNumber = Validation.CheckDepositIsAccountNumber(dispatcherMessage, inputRequest);
                dispatcherMessage.SetExtraValue("ISACCOUNTNUMBER", isAccountNumber);
                if (!inputRequest.DepositIsAccount && isAccountNumber)
                    throw new MediatorException("Source deposit cannot be the type of account", 5710);

                var SamsoniteIsEnable = CommonHelper.GetConfig(dispatcherMessage, "Esb-In-EnableSamsoniteSearchCustomer");

                if(SamsoniteIsEnable.ToSafeBool() == true)
                {
                    dispatcherMessage.IsPreMediationStep = true;
                    dispatcherMessage.SetExtraValue("CUSTOMERNUMBER", inputRequest.CustomerNumber);
                    return;
                }

                else if (isAccountNumber)
                {
                    if (!string.IsNullOrEmpty(inputRequest.CustomerNumber))
                    {
                        dispatcherMessage.IsPreMediationStep = true;
                        dispatcherMessage.SetExtraValue("CUSTOMERNUMBER", inputRequest.CustomerNumber);
                        return;
                    }

                    else if (!string.IsNullOrEmpty(inputRequest.RecieverFullName)
                                  && !string.IsNullOrEmpty(inputRequest.NationalCode)
                                  && !string.IsNullOrEmpty(inputRequest.Address)
                                  && !string.IsNullOrEmpty(inputRequest.ShahabCode)
                                  && !string.IsNullOrEmpty(inputRequest.PostalCode))
                    {
                        logger.LogInformation("Mediator.In.Ach.TransferPaya called");
                        var index = dispatcherMessage.RequestResponse.Module.RequestModuleApi.ModuleApiSteps.FirstOrDefault(s => s.NameSpace == "Mediator.In.Ach.TransferPaya.Start");
                        index.IsActive = false;
                        dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.In.Ach.TransferPaya");
                        dispatcherMessage.IsPreMediationStep = true;
                    }

                    else
                    {
                        Validation.ValidateInput(inputRequest);
                    }
                }

                else if (Validation.CheckInputIsPod(dispatcherMessage, inputRequest.SourceDepNum, logger))
                {
                    if (!string.IsNullOrEmpty(inputRequest.RecieverFullName)
                                  && !string.IsNullOrEmpty(inputRequest.NationalCode)
                                  && !string.IsNullOrEmpty(inputRequest.Address)
                                  && !string.IsNullOrEmpty(inputRequest.ShahabCode)
                                  && !string.IsNullOrEmpty(inputRequest.PostalCode))
                    {
                        //اگر تمام اطلاعات مشتری وارد شده باشد
                        logger.LogInformation("Mediator.In.Ach.TransferPaya called");
                        var index = dispatcherMessage.RequestResponse.Module.RequestModuleApi.ModuleApiSteps.FirstOrDefault(s => s.NameSpace == "Mediator.In.Ach.TransferPaya.Start");
                        index.IsActive = false;
                        dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.In.Ach.TransferPaya");
                        dispatcherMessage.IsPreMediationStep = true;
                    }
                    else if (
                        !string.IsNullOrEmpty(inputRequest.NationalCode) ||
                        !string.IsNullOrEmpty(inputRequest.Address) ||
                        !string.IsNullOrEmpty(inputRequest.ShahabCode) ||
                        !string.IsNullOrEmpty(inputRequest.PostalCode))
                    {
                        //اگر حداقل یک مورد از اطلاعات مشتری وارد نشده باشد
                        var errors = new List<ErrorItem>();

                        if (string.IsNullOrWhiteSpace(inputRequest.NationalCode))
                        {
                            errors.Add(new ErrorItem() { Code = 3064, ParamName = "NationalCode", ParamPath = "NationalCode" });
                        }

                        if (string.IsNullOrWhiteSpace(inputRequest.Address))
                        {
                            errors.Add(new ErrorItem() { Code = 3064, ParamName = "Address", ParamPath = "Address" });
                        }

                        if (string.IsNullOrWhiteSpace(inputRequest.ShahabCode))
                        {
                            errors.Add(new ErrorItem() { Code = 3064, ParamName = "ShahabCode", ParamPath = "ShahabCode" });
                        }

                        if (string.IsNullOrWhiteSpace(inputRequest.PostalCode))
                        {
                            errors.Add(new ErrorItem() { Code = 3064, ParamName = "PostalCode", ParamPath = "PostalCode" });
                        }

                        if (errors.Count != 0)
                        {
                            throw new MediatorException("Invalid Input", 1038, errors);
                        }
                    }
                    else
                    {
                        if (string.IsNullOrWhiteSpace(inputRequest.CustomerNumber))
                        {
                            //اگر اطلاعات مشتری وارد نشده و شماره مشتری هم خالی باشد
                            List<ErrorItem> errors = [new ErrorItem() { Code = 3064, ParamName = "CustomerNumber", ParamPath = "CustomerNumber" }];
                            throw new MediatorException("Invalid Input", 1038, errors);
                        }
                        else
                        {
                            //اگر فقط شماره مشتری وارد شده باشد
                            dispatcherMessage.IsPreMediationStep = true;
                            dispatcherMessage.SetExtraValue("CUSTOMERNUMBER", inputRequest.CustomerNumber);
                            return;
                        }
                        //Validation.ValidateInput(inputRequest);
                    }
                }

                else if ((inputRequest != null && (string.IsNullOrEmpty(inputRequest.CustomerNumber) || inputRequest.CustomerNumber.Contains(",")))
                    || (bankName != null && bankNames != null && bankNames.Any() && banks.Contains(bankName.ToUpper())))
                {
                    dispatcherMessage.SecondaryBodyBytes = OutputRequestModel.CreateGetCustomerDepositInfoLight(inputRequest).ToSafeJson().ConvertToBytes();
                    logger.LogInformation("CoreApi/GetCustomerDepositInfoLight called");
                }

                else
                {
                    dispatcherMessage.IsPreMediationStep = true;
                    dispatcherMessage.SetExtraValue("CUSTOMERNUMBER", inputRequest.CustomerNumber);
                    return;
                }
                dispatcherMessage.RequestHeaders.TryAdd("UseCache", new string[] { "1" });
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "InflowUnHandledExc");
                throw new MediatorException("InflowUnHandledExc", 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var responseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModelGetCustomerDepositInfoLight>();
                if (responseModel != null && responseModel.IsSuccess && responseModel.ResultData != null)
                {
                    dispatcherMessage.SetExtraValue("CUSTOMERNUMBER", responseModel.ResultData.MainCustomerNumber);
                    dispatcherMessage.SetExtraValue("DEPOSITIBAN", responseModel.ResultData.DepositIban);
                }
                else
                {
                    logger.LogInformation("GetOwnerAndSignerDeposit is unSuccess");
                    dispatcherMessage.FlowState = false;
                }
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "OutflowUnHandledExc");
                throw new MediatorException("OutflowUnHandledExc", 0);
            }
        }
    }
}
