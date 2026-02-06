using System;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Xml.Linq;
using System.Linq;
using System.Net;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using Mediator.SearchCustomerByNumber.Models;
using Mediator.SearchCustomerByNumber.Models.Responses;

namespace Mediator.SearchCustomerByNumber
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                string customerNumber;
                var customerNumberList = dispatcherMessage.GetExtraValue<List<string>>("CustomerNumberList");
                var customerNumberExtraValue = dispatcherMessage.GetExtraValue<string>("CustomerNumber");
                if (customerNumberList != null)
                {
                    if (customerNumberList.Any())
                        customerNumber = customerNumberList.First();
                    else
                        throw new MediatorException("EmptyCustomerNumberList", 0);
                }
                else if (!string.IsNullOrEmpty(customerNumberExtraValue))
                    customerNumber = customerNumberExtraValue;
                else
                    customerNumber = (await dispatcherMessage.DeserializeBody<SearchCustomerByNumberRequest>()).CustomerNumber.Trim();

                if (customerNumber.Contains(","))
                    customerNumber = customerNumber.Split(',').FirstOrDefault();

                dispatcherMessage.X_Www_Form_Urlencoded_Content = OutputRequestModel.Create(dispatcherMessage, customerNumber);
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch("InFlowException", exception);
                throw new MediatorException("InFlowException", 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var xmlElement = XElement.Parse(dispatcherMessage.EndPointResponse);

                var addressEsbVoList = xmlElement.GetXmlPropValue("addressEsbVOList");
                var responseIsNewVersion = !string.IsNullOrEmpty(addressEsbVoList);

                var nationalCode = "";
                string resultMessage;
                var bankName = dispatcherMessage.ApiOptions["BankName"].ToLower();
                var searchCustomerByNumberV2BankNames = dispatcherMessage.ApiOptions["SearchCustomerByNumberV2BankNames"].ToLower().Split(',');

                switch (xmlElement.GetXmlPropValue("customerType").ToLower())
                {
                    case "realcustomer":
                        var real = await dispatcherMessage.EndPointResponse.XmlDeserialize<SearchRealCustomerResultVO>();
                        nationalCode = real.searchCustomerVOs.nationalCode;
                        var realMessage = await requestManager.GetThirdPartyResultMessages("Core", real.rsCode);
                        if (real.rsCode.ToLower() == "cu_01")
                        {
                            if (responseIsNewVersion && string.IsNullOrEmpty(real.searchCustomerVOs.address))
                            {
                                var addressItem = real.searchCustomerVOs.AddressEsbVoList?.SearchCustomerAddressEsbVo.FirstOrDefault();
                                real.searchCustomerVOs.address = addressItem?.Address;
                                real.searchCustomerVOs.postCode = addressItem?.PostCode;
                                real.searchCustomerVOs.cellphoneNo = addressItem?.CellphoneNo;
                                real.searchCustomerVOs.provinceCode = addressItem?.ProvinceCode;
                                real.searchCustomerVOs.eparchyCode = addressItem?.EparchyCode;
                                real.searchCustomerVOs.cityName = addressItem?.CityName;
                                real.searchCustomerVOs.addressType = addressItem?.AddressType;
                                real.searchCustomerVOs.updateChannel = addressItem?.UpdateChannel;
                                real.searchCustomerVOs.createChannel = addressItem?.CreateChannel;
                                real.searchCustomerVOs.email = addressItem?.Email;
                            }

                            if (searchCustomerByNumberV2BankNames.Any(item => item == bankName))
                            {
                                resultMessage = ResultModel.Create(realMessage, real, nationalCode, isVersion2: true);
                            }
                            else
                            {
                                resultMessage = ResultModel.Create(realMessage, real, nationalCode, isVersion2: false);
                            }
                        }
                        else
                        {
                            resultMessage = ResultModel.Create(realMessage);
                            dispatcherMessage.StatusCode = HttpStatusCode.BadRequest;
                            dispatcherMessage.IsSuccessStatusCode = false;
                            dispatcherMessage.FlowState = false;
                        }
                        break;

                    case "legalcustomer":
                        var legal = await dispatcherMessage.EndPointResponse.XmlDeserialize<SearchLegalCustomerResultVO>();
                        nationalCode = legal.searchCustomerVOs.nationalId;
                        var legalMessage = await requestManager.GetThirdPartyResultMessages("Core", legal.rsCode);
                        if (legal.rsCode.ToLower() == "cu_01")
                        {
                            if (responseIsNewVersion && string.IsNullOrEmpty(legal.searchCustomerVOs.address))
                            {
                                var addressItem = legal.searchCustomerVOs.AddressEsbVoList?.SearchCustomerAddressEsbVo.FirstOrDefault();
                                legal.searchCustomerVOs.address = addressItem?.Address;
                                legal.searchCustomerVOs.postCode = addressItem?.PostCode;
                                legal.searchCustomerVOs.cellphoneNo = addressItem?.CellphoneNo;
                                legal.searchCustomerVOs.provinceCode = addressItem?.ProvinceCode;
                                legal.searchCustomerVOs.eparchyCode = addressItem?.EparchyCode;
                                legal.searchCustomerVOs.cityName = addressItem?.CityName;
                                legal.searchCustomerVOs.addressType = addressItem?.AddressType;
                                legal.searchCustomerVOs.updateChannel = addressItem?.UpdateChannel;
                                legal.searchCustomerVOs.createChannel = addressItem?.CreateChannel;
                                legal.searchCustomerVOs.email = addressItem?.Email;
                            }

                            if (searchCustomerByNumberV2BankNames.Any(item => item == bankName))
                            {
                                resultMessage = ResultModel.Create(legalMessage, legal, nationalCode, isVersion2: true);
                            }
                            else
                            {
                                resultMessage = ResultModel.Create(legalMessage, legal, nationalCode, isVersion2: false);
                            }
                        }
                        else
                        {
                            resultMessage = ResultModel.Create(legalMessage);
                            dispatcherMessage.StatusCode = HttpStatusCode.BadRequest;
                            dispatcherMessage.IsSuccessStatusCode = false;
                            dispatcherMessage.FlowState = false;
                        }
                        break;

                    case "foreignrealcustomer":
                        var foreignReal = await dispatcherMessage.EndPointResponse.XmlDeserialize<ForeignRealCustomerResultVO>();
                        nationalCode = string.IsNullOrEmpty(foreignReal.searchCustomerVOs.universalId) ? foreignReal.searchCustomerVOs.nationalCode : foreignReal.searchCustomerVOs.universalId;
                        var foreignRealMessage = await requestManager.GetThirdPartyResultMessages("Core", foreignReal.rsCode);
                        if (foreignReal.rsCode.ToLower() == "cu_01")
                        {
                            if (responseIsNewVersion && string.IsNullOrEmpty(foreignReal.searchCustomerVOs.address))
                            {
                                var addressItem = foreignReal.searchCustomerVOs.AddressEsbVoList?.SearchCustomerAddressEsbVo.FirstOrDefault();
                                foreignReal.searchCustomerVOs.address = addressItem?.Address;
                                foreignReal.searchCustomerVOs.postCode = addressItem?.PostCode;
                                foreignReal.searchCustomerVOs.cellphoneNo = addressItem?.CellphoneNo;
                                foreignReal.searchCustomerVOs.provinceCode = addressItem?.ProvinceCode;
                                foreignReal.searchCustomerVOs.eparchyCode = addressItem?.EparchyCode;
                                foreignReal.searchCustomerVOs.cityName = addressItem?.CityName;
                                foreignReal.searchCustomerVOs.addressType = addressItem?.AddressType;
                                foreignReal.searchCustomerVOs.updateChannel = addressItem?.UpdateChannel;
                                foreignReal.searchCustomerVOs.createChannel = addressItem?.CreateChannel;
                                foreignReal.searchCustomerVOs.email = addressItem?.Email;
                            }
                            if (searchCustomerByNumberV2BankNames.Any(item => item == bankName))
                            {
                                resultMessage = ResultModel.Create(foreignRealMessage, foreignReal, nationalCode, isVersion2: true);
                            }
                            else
                            {
                                resultMessage = ResultModel.Create(foreignRealMessage, foreignReal, nationalCode, isVersion2: false);
                            }
                        }
                        else
                        {
                            resultMessage = ResultModel.Create(foreignRealMessage);
                            dispatcherMessage.StatusCode = HttpStatusCode.BadRequest;
                            dispatcherMessage.IsSuccessStatusCode = false;
                            dispatcherMessage.FlowState = false;
                        }
                        break;

                    case "foreignlegalcustomer":
                        var foreignLegal = await dispatcherMessage.EndPointResponse.XmlDeserialize<ForeignLegalCustomerResultVO>();
                        nationalCode = string.IsNullOrEmpty(foreignLegal.searchCustomerVOs.universalId) ? foreignLegal.searchCustomerVOs.nationalId : foreignLegal.searchCustomerVOs.universalId;
                        var foreignLegalMessage = await requestManager.GetThirdPartyResultMessages("Core", foreignLegal.rsCode);
                        if (foreignLegal.rsCode.ToLower() == "cu_01")
                        {
                            if (responseIsNewVersion && string.IsNullOrEmpty(foreignLegal.searchCustomerVOs.address))
                            {
                                var addressItem = foreignLegal.searchCustomerVOs.AddressEsbVoList?.SearchCustomerAddressEsbVo.FirstOrDefault();
                                foreignLegal.searchCustomerVOs.address = addressItem?.Address;
                                foreignLegal.searchCustomerVOs.postCode = addressItem?.PostCode;
                                foreignLegal.searchCustomerVOs.cellphoneNo = addressItem?.CellphoneNo;
                                foreignLegal.searchCustomerVOs.provinceCode = addressItem?.ProvinceCode;
                                foreignLegal.searchCustomerVOs.eparchyCode = addressItem?.EparchyCode;
                                foreignLegal.searchCustomerVOs.cityName = addressItem?.CityName;
                                foreignLegal.searchCustomerVOs.addressType = addressItem?.AddressType;
                                foreignLegal.searchCustomerVOs.updateChannel = addressItem?.UpdateChannel;
                                foreignLegal.searchCustomerVOs.createChannel = addressItem?.CreateChannel;
                                foreignLegal.searchCustomerVOs.email = addressItem?.Email;
                            }
                            if (searchCustomerByNumberV2BankNames.Any(item => item == bankName))
                            {
                                resultMessage = ResultModel.Create(foreignLegalMessage, foreignLegal, nationalCode, isVersion2: true);
                            }
                            else
                            {
                                resultMessage = ResultModel.Create(foreignLegalMessage, foreignLegal, nationalCode, isVersion2: false);
                            }
                        }
                        else
                        {
                            resultMessage = ResultModel.Create(foreignLegalMessage);
                            dispatcherMessage.StatusCode = HttpStatusCode.BadRequest;
                            dispatcherMessage.IsSuccessStatusCode = false;
                            dispatcherMessage.FlowState = false;
                        }
                        break;

                    default:
                        dynamic deserializationResponse = null;
                        await Policy<dynamic>
                            .Handle<InvalidOperationException>()
                            .FallbackAsync(async cancellationToken => deserializationResponse = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                            .ExecuteAsync(async () => deserializationResponse = await dispatcherMessage.EndPointResponse.XmlDeserialize<SearchRealCustomerResultVO>());
                        if (deserializationResponse is SearchRealCustomerResultVO result)
                        {
                            var message = await requestManager.GetThirdPartyResultMessages("Core", result.rsCode);
                            if (!string.IsNullOrWhiteSpace(result.errorMessage))
                            {
                                message.FaMessage = result.errorMessage;
                            }
                            resultMessage = ResultModel.Create(message);
                        }
                        else
                        {
                            var generalResponse = deserializationResponse as GeneralVO;
                            var message = await requestManager.GetThirdPartyResultMessages("Core", generalResponse.rsCode);
                            if (!string.IsNullOrWhiteSpace(generalResponse.errorMessage))
                            {
                                message.FaMessage = generalResponse.errorMessage;
                            }
                            resultMessage = ResultModel.Create(message);
                        }

                        dispatcherMessage.StatusCode = HttpStatusCode.BadRequest;
                        dispatcherMessage.IsSuccessStatusCode = false;
                        dispatcherMessage.FlowState = false;
                        break;
                }

                dispatcherMessage.EndPointResponse = resultMessage;
                dispatcherMessage.SetExtraValue("resultMessage", resultMessage);

                var customerNumberList = dispatcherMessage.GetExtraValue<List<string>>("CustomerNumberList");
                var customerNumberExtraValue = dispatcherMessage.GetExtraValue<string>("CustomerNumber");
                dispatcherMessage.SetExtraValue("nationalCode", nationalCode);

                if (customerNumberList != null)
                {
                    var customerDetailList = dispatcherMessage.GetExtraValue<List<string>>("CustomerDetailsList");
                    customerDetailList.Add(resultMessage);
                    dispatcherMessage.SetExtraValue("CustomerDetailsList", customerDetailList);

                    customerNumberList.Remove(customerNumberList.First());
                    dispatcherMessage.RepeatMediatorStep = customerNumberList.Any();
                }
                else if (!string.IsNullOrEmpty(customerNumberExtraValue))
                    dispatcherMessage.SetExtraValue("CustomerDetails", resultMessage);

                var useInStep = dispatcherMessage.GetExtraValue<bool>("useInStep");
                if (useInStep)
                {
                    dispatcherMessage.FlowState = true;
                    dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.In.Core.SearchCustomerAddress.End");
                }
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch("OutFlowException", exception);
                throw new MediatorException("OutFlowException", 0);
            }
        }
    }
}