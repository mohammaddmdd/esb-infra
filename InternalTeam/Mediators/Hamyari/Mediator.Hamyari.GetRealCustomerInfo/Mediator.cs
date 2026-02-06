using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Hamyari.GetRealCustomerInfo
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var requestItem = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
            dispatcherMessage.RequestHeaders.Add("ClientIP", new[] { dispatcherMessage.ClientIp });

            dispatcherMessage.EndPointModel.QueryStrings = new Dictionary<string, string>
            {{"serialNumber", requestItem.SerialNumber}};

            dispatcherMessage.HttpMethod = ServiceBus.ApiGateway.Core.Business.Enums.HttpMethodType.Get;

        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            string endpointResponse;

            try
            {
                if (dispatcherMessage.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    var response = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();
                    var message = await requestManager.GetResultMessageByRsCode(1);
                    endpointResponse = SetSuccessResult(message, response);
                }
                else
                {
                    var response = dispatcherMessage.EndPointResponse.JsonDeserialize<ErrorResponse>();
                    var message = await requestManager.GetThirdPartyResultMessages("Hamyari", response.ErrorCode.ToString());

                    endpointResponse = SetErrorResult(message.RsCode, response.Message);
                }
            }
            catch (Exception ex)
            {
                var message = await requestManager.GetResultMessageByRsCode(0);
                logger.MediatorOutFlowCatch("CastingExc", ex);
                throw new MediatorException(message.FaMessage, 0);
            }

            dispatcherMessage.EndPointResponse = endpointResponse;
            dispatcherMessage.StatusCode = System.Net.HttpStatusCode.OK;

        }
        private string SetSuccessResult(Message message, ResponseModel responseModel)
        {
            return new ResultModel
            {
                IsSuccess = true,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = new ResultData
                {
                    FaName = responseModel.faName,
                    FaLastName = responseModel.faLastName,
                    EnName = responseModel.enName,
                    EnLastName = responseModel.enLastName,
                    FatherName = responseModel.fatherName,
                    BirthCertificateNumber = responseModel.shomarehShenasnameh,
                    BirthPlace = responseModel.birthPlace,
                    BirthDate = responseModel.birthDate,
                    NationalCode = responseModel.nationalCode,
                    RegisterLocation = responseModel.sodoorShenasnameh,
                    SerialShenasnameh = responseModel.serialShenasnameh,
                    HozehShenasnameh = responseModel.hozehShenasnameh,
                    Nationality = responseModel.nationality,
                    Religion = responseModel.religion.ToString(),
                    serialNationalCard = responseModel.serialNationalCard,
                    Occupation = responseModel.occupation,
                    IsWoman = responseModel.isWoman,
                    IsMarried = responseModel.isMarried,
                    IsMoghim = responseModel.isMoghim,
                    education = responseModel.education,
                    Mobile = responseModel.mobile,
                    Email = responseModel.email,
                    HomeAddressModel = responseModel.homeAddressModel == null ? null : new HomeaddressmodelResult
                    {
                        City = responseModel.homeAddressModel.city == null ? null : new CityResult
                        {
                            Id = responseModel.homeAddressModel.city.id,
                            Name = responseModel.homeAddressModel.city.name,
                            ProvinceId = responseModel.homeAddressModel.city.provinceId
                        },
                        Province = responseModel.homeAddressModel.province == null ? null : new ProvinceResult
                        {
                            Id = responseModel.homeAddressModel.province.id,
                            Name = responseModel.homeAddressModel.province.name
                        },
                        Street = responseModel.homeAddressModel.street,
                        Alley = responseModel.homeAddressModel.alley,
                        Number = responseModel.homeAddressModel.number,
                        Floor = responseModel.homeAddressModel.floor,
                        Unit = responseModel.homeAddressModel.unit,
                        PostalCode = responseModel.homeAddressModel.postalCode,
                        Phone1 = responseModel.homeAddressModel.phone1,
                        Phone2 = responseModel.homeAddressModel.phone2,
                        Fax = responseModel.homeAddressModel.fax
                    },
                    WorkAddressModel = responseModel.workAddressModel == null ? null : new WorkaddressmodelResult
                    {
                        City = responseModel.workAddressModel.city == null ? null : new CityResult
                        {
                            Id = responseModel.workAddressModel.city.id,
                            Name = responseModel.workAddressModel.city.name,
                            ProvinceId = responseModel.workAddressModel.city.provinceId
                        },
                        Province = responseModel.workAddressModel.province == null ? null : new ProvinceResult
                        {
                            Id = responseModel.workAddressModel.province.id,
                            Name = responseModel.workAddressModel.province.name
                        },
                        Street = responseModel.workAddressModel.street,
                        Alley = responseModel.workAddressModel.alley,
                        Number = responseModel.workAddressModel.number,
                        Floor = responseModel.workAddressModel.floor,
                        Unit = responseModel.workAddressModel.unit,
                        PostalCode = responseModel.workAddressModel.postalCode,
                        Phone1 = responseModel.workAddressModel.phone1,
                        Phone2 = responseModel.workAddressModel.phone2,
                        Fax = responseModel.workAddressModel.fax

                    },
                    ReferenceNumber = responseModel.referenceNumber,
                    CustomerNumber = responseModel.customerNumber,
                    Deposit = responseModel.sepordeh,
                    BranchCode = responseModel.branchCode,
                    NoeShenasnameh = responseModel.noeShenasnameh.ToString(),
                    CreatorPanelType = responseModel.creatorPanelType.ToString(),
                    state = responseModel.state,
                    createTime = responseModel.createTime,
                    StateTime = responseModel.stateTime,
                    Comment = responseModel.comment,
                    AgentBranchCode = responseModel.agentBranchCode,
                    SerialNumber = responseModel.serialNumber,
                    RequestVersion = responseModel.requestVersion,
                    ApproverSupervisor = responseModel.approverSupervisor == null ? null : new BaseClassResult
                    {
                        Code = responseModel.approverSupervisor.code,
                        Name = responseModel.approverSupervisor.name,
                        Status = responseModel.approverSupervisor.status
                    },
                    Banker = responseModel.banker == null ? null : new BaseClassResult
                    {
                        Code = responseModel.banker.code,
                        Name = responseModel.banker.name,
                        Status = responseModel.banker.status

                    },
                    project = responseModel.project == null ? null : new BaseClassResult
                    {
                        Code = responseModel.project.code,
                        Name = responseModel.project.name,
                        Status = responseModel.project.status

                    },
                    CreatorKanon = responseModel.creatorKanon == null ? null : new BaseClassResult
                    {
                        Code = responseModel.creatorKanon.code,
                        Name = responseModel.creatorKanon.name,
                        Status = responseModel.creatorKanon.status

                    },
                    CreatorHamyar = responseModel.creatorHamyar == null ? null : new BaseClassResult
                    {
                        Code = responseModel.creatorHamyar.code,
                        Name = responseModel.creatorHamyar.name,
                        Status = responseModel.creatorHamyar.status

                    },
                    ReferenceHamyar = responseModel.referenceHamyar == null ? null : new BaseClassResult
                    {
                        Code = responseModel.referenceHamyar.code,
                        Name = responseModel.referenceHamyar.name,
                        Status = responseModel.referenceHamyar.status

                    },
                    ReferenceKanon = responseModel.referenceKanon == null ? null : new BaseClassResult
                    {
                        Code = responseModel.referenceKanon.code,
                        Name = responseModel.referenceKanon.name,
                        Status = responseModel.referenceKanon.status

                    },
                    JobDescription=responseModel.jobDescription
                }
            }.ToJson();
        }
        private string SetErrorResult(int rsCode, string errorMessage)
        {
            return new
            {
                IsSuccess = false,
                RsCode = rsCode,
                Message = errorMessage
            }.ToJson();
        }
    }

}
