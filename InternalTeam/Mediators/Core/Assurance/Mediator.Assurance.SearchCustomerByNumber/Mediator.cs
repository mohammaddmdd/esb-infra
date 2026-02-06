using System;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Threading.Tasks;
using System.Xml.Linq;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;

namespace Mediator.Assurance.SearchCustomerByNumber
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestItem = await dispatcherMessage.DeserializeBody<SearchCustomerByNumberRequest>();

                var mediatorOptions = dispatcherMessage.ApiOptions;
                var username = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
                var password = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
                var ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
                var currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];

                requestItem.CustomerNumber = requestItem.CustomerNumber.Trim();

                dispatcherMessage.X_Www_Form_Urlencoded_Content = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                <list>
                  <usecases addressmode=""relative"" basedir=""/resources/service_patterns"" ip=""{ip}"" currentBranch=""{currentBranch}"" password=""{password}"" username=""{username}"">
                      <usecase pattern=""search-customer-by-number-for-service.txt"" subsystem=""customer"" name=""search-customer-by-number-for-service"">
                          <request no=""1"">
                              <parameter key=""customerNumber"" value=""{requestItem.CustomerNumber}"" type=""constant""/>
                          </request>
                      </usecase>
                  </usecases>
                </list>";
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch(exception.Message, exception);
                throw new MediatorException(exception.Message, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var xmlElement = XElement.Parse(dispatcherMessage.EndPointResponse);

            string resultMessage;
            switch (xmlElement.GetXmlPropValue("customerType"))
            {
                case "RealCustomer":
                    var real = await dispatcherMessage.EndPointResponse.XmlDeserialize<SearchRealCustomerResultVO>();
                    var realMessage = await requestManager.GetThirdPartyResultMessages("Core", real.rsCode);
                    if (real.rsCode == "CU_01")
                    {
                        resultMessage = new
                        {
                            RsCode = realMessage.RsCode,
                            Message = realMessage.FaMessage,
                            IsSuccess = true,
                            ResultData = new
                            {
                                CustomerType = real.searchCustomerVOs.customerType,
                                FirstName = real.searchCustomerVOs.firstName,
                                LastName = real.searchCustomerVOs.lastName,
                                FatherName = real.searchCustomerVOs.fatherName,
                                NationalCode = real.searchCustomerVOs.nationalCode,
                                BirthDate = real.searchCustomerVOs.birthDate,
                                BirthCertificateNumber = real.searchCustomerVOs.identificationNumber,
                                BirthCertificateSerialNumber = real.searchCustomerVOs.birthCertificateSerialNumber,
                                Address = real.searchCustomerVOs.address,
                                PostalCode = real.searchCustomerVOs.postCode,
                                CellPhoneNumber = real.searchCustomerVOs.cellphoneNumber,
                                PhoneNo = ""
                            }
                        }.ToJson();
                    }
                    else
                    {
                        resultMessage = new
                        {
                            realMessage.RsCode,
                            Message = realMessage.FaMessage,
                            IsSuccess = false

                        }.ToJson();
                    }
                    break;
                case "LegalCustomer":
                    var legal = await dispatcherMessage.EndPointResponse.XmlDeserialize<SearchLegalCustomerResultVO>();
                    var legalMessage = await requestManager.GetThirdPartyResultMessages("Core", legal.rsCode);
                    if (legal.rsCode == "CU_01")
                    {
                        resultMessage = new
                        {
                            RsCode = legalMessage.RsCode,
                            Message = legalMessage.FaMessage,
                            IsSuccess = true,
                            ResultData = new
                            {
                                CustomerType = legal.searchCustomerVOs.customerType,
                                Name = legal.searchCustomerVOs.nameDescPe,
                                NationalCode = legal.searchCustomerVOs.nationalId,
                                RegisterDate = legal.searchCustomerVOs.registerDate,
                                RegistrationNumber = legal.searchCustomerVOs.registerNumber,
                                PostalCode = legal.searchCustomerVOs.postCode,
                                RegisterLocationName = legal.searchCustomerVOs.registerLocation,
                                CellphoneNo = legal.searchCustomerVOs.cellphoneNumber,
                                PhoneNo = "",
                                Address = legal.searchCustomerVOs.address
                            }
                        }.ToJson();

                    }
                    else
                    {
                        resultMessage = new
                        {
                            legalMessage.RsCode,
                            Message = legalMessage.FaMessage,
                            IsSuccess = false

                        }.ToJson();
                    }
                    break;

                case "ForeignRealCustomer":
                    var foreignReal = await dispatcherMessage.EndPointResponse.XmlDeserialize<ForeignRealCustomerResultVO>();
                    var foreignRealMessage = await requestManager.GetThirdPartyResultMessages("Core", foreignReal.rsCode);
                    if (foreignReal.rsCode == "CU_01")
                    {
                        resultMessage = new
                        {
                            RsCode = foreignRealMessage.RsCode,
                            Message = foreignRealMessage.FaMessage,
                            IsSuccess = true,
                            ResultData =
                                new
                                {
                                    CustomerType = foreignReal.searchCustomerVOs.customerType,
                                    FirstName = foreignReal.searchCustomerVOs.firstName,
                                    LastName = foreignReal.searchCustomerVOs.lastName,
                                    FatherName = foreignReal.searchCustomerVOs.fatherName,
                                    NationalCode = foreignReal.searchCustomerVOs.nationalCode,
                                    BirthDate = foreignReal.searchCustomerVOs.birthDate,
                                    BirthCertificateNumber = "",
                                    Address = foreignReal.searchCustomerVOs.address,
                                    PostalCode = foreignReal.searchCustomerVOs.postCode,
                                    CellPhoneNumber = foreignReal.searchCustomerVOs.cellphoneNumber,
                                    PhoneNo = ""
                                }
                        }.ToJson();
                    }
                    else
                    {
                        resultMessage = new
                        {
                            foreignRealMessage.RsCode,
                            Message = foreignRealMessage.FaMessage,
                            IsSuccess = false

                        }.ToJson();
                    }
                    break;
                case "ForeignLegalCustomer":
                    var foreignLegal = await dispatcherMessage.EndPointResponse.XmlDeserialize<ForeignLegalCustomerResultVO>();
                    var foreignLegalMessage = await requestManager.GetThirdPartyResultMessages("Core", foreignLegal.rsCode);
                    if (foreignLegal.rsCode == "CU_01")
                    {
                        resultMessage = new
                        {
                            RsCode = foreignLegalMessage.RsCode,
                            Message = foreignLegalMessage.FaMessage,
                            IsSuccess = true,
                            ResultData = new
                            {
                                CustomerType = foreignLegal.searchCustomerVOs.customerType,
                                Name = foreignLegal.searchCustomerVOs.name,
                                UniversalId = foreignLegal.searchCustomerVOs.universalId,
                                RegisterDate = foreignLegal.searchCustomerVOs.registerDate,
                                RegistrationNumber = foreignLegal.searchCustomerVOs.registerNumber,
                                PostalCode = foreignLegal.searchCustomerVOs.postCode,
                                RegisterLocationName = foreignLegal.searchCustomerVOs.registerLocation,
                                CellphoneNo = foreignLegal.searchCustomerVOs.cellphoneNumber,
                                PhoneNo = "",
                                Address = foreignLegal.searchCustomerVOs.address
                            }
                        }.ToJson();
                    }
                    else
                    {
                        resultMessage = new
                        {
                            foreignLegalMessage.RsCode,
                            Message = foreignLegalMessage.FaMessage,
                            IsSuccess = false

                        }.ToJson();
                    }
                    break;
                default:
                    var result = await dispatcherMessage.EndPointResponse.XmlDeserialize<SearchRealCustomerResultVO>();
                    var message = await requestManager.GetThirdPartyResultMessages("Core", result.rsCode);
                    resultMessage = new
                    {
                        message.RsCode,
                        Message = result.errorMessage,
                        IsSuccess = false

                    }.ToJson();
                    break;
            }
            dispatcherMessage.EndPointResponse = resultMessage;
            dispatcherMessage.ContentType = "application/json";
        }
    }
}
