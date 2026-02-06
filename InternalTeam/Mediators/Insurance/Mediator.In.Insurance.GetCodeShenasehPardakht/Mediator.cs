using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Mediator.In.Insurance.GetCodeShenasehPardakht.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.In.Insurance.GetCodeShenasehPardakht
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var request = dispatcherMessage.GetExtraValue<string>("REQUEST-MEDIATOR.IN.INSURANCE.GETCODESHENASEHPARDAKHT.REQUEST");

                var requestModel = !string.IsNullOrEmpty(request)
                    ? request.JsonDeserialize<RequestModel>()
                    : dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();

                var cookie = dispatcherMessage.GetExtraValue<string>("Cookie");

                AddSessionToHeader(dispatcherMessage, cookie);
                dispatcherMessage.SecondaryBodyBytes = GenerateRequestBody(requestModel);
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch(exception.Message, exception);
                throw new MediatorException("InFlowException", 0);
            }
        }
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (dispatcherMessage.StatusCode == HttpStatusCode.OK)
                {
                    var serializeResult = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();
                    await ExtendSessionCacheTime(dispatcherMessage, cacheService);
                    if (serializeResult != null && serializeResult.success)
                    {
                        var message = await requestManager.GetResultMessageByRsCode(1);
                        dispatcherMessage.EndPointResponse = ResultModel.Set(message, serializeResult);
                    }
                    else
                    {
                        var message = await requestManager.GetResultMessageByRsCode(1651);
                        dispatcherMessage.EndPointResponse = ResultModel.Set(message, serializeResult);
                        dispatcherMessage.StatusCode = HttpStatusCode.BadRequest;
                        dispatcherMessage.FlowState = false;
                    }
                }
                else if (dispatcherMessage.StatusCode == HttpStatusCode.Unauthorized)
                {
                    logger.MediatorOutFlowData("UnAuthorized");
                    await ClearDependentCacheAndMoveBackward(cacheService, dispatcherMessage);
                }
                else
                {
                    var message = await requestManager.GetResultMessageByRsCode(804);
                    dispatcherMessage.EndPointResponse = ResultModel.Set(message);
                    dispatcherMessage.FlowState = false;
                }
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
        #region Private Methods
        private byte[] GenerateRequestBody(RequestModel requestModel)
        {
            var driver = requestModel?.Driver;
            if (driver is null)
            {
                throw new MediatorException("Invalid Input", 1038,
                       new List<ErrorItem> { new ErrorItem { Code = 1038, Desc = "", ParamName = "Driver" } });
            }
            if (driver.Owner == false && requestModel.Contarct is null)
            {
                throw new MediatorException("Invalid Input", 1038,
                       new List<ErrorItem> { new ErrorItem { Code = 1038, Desc = "", ParamName = "Contarct" } });
            }
            var contarct = requestModel?.Contarct;
            if (driver.Owner == false && contarct != null && contarct.RealCustomer == 0)
            {
                if (contarct.NationalCode == null)
                    throw new MediatorException("Invalid Input", 1038,
                        new List<ErrorItem> { new ErrorItem { Code = 2941, Desc = "", ParamName = "NationalCode" } });
                if (contarct.BirthDate == null)
                    throw new MediatorException("Invalid Input", 1038,
                        new List<ErrorItem> { new ErrorItem { Code = 2941, Desc = "", ParamName = "BirthDate" } });
            }

            if (driver.Owner == false && contarct != null && contarct.RealCustomer == 1)
            {
                if (contarct.NationalId == null)
                    throw new MediatorException("Invalid Input", 1038,
                        new List<ErrorItem> { new ErrorItem { Code = 2941, Desc = "", ParamName = "NationalId" } });
            }
            
            var ranandehlist = new List<Dictionary<string, object>>();
            var driversList = requestModel?.Driver;
            if (driversList != null)
            {
                ranandehlist.Add(new Dictionary<string, object>
                {
                   { "isTarafAsli",driversList.MainPerson},
                   { "isBimehgozar",driversList.Insurer},
                   { "isPardakhtKonandeh",driversList.Payer},
                   { "haghighiHoghooghi",driversList.RealCustomer},
                   { "noeTarafGharardad",driversList.TypeOfContract},
                   { "maalek",driversList.Owner},
                   { "tarikhTavalod",driversList.BirthDate},
                   { "naam",driversList.FirstName},
                   { "naamKhanevadegi",driversList.LastName},
                   { "codeMelli",driversList.NationalCode},
                   { "jensiat",driversList.Sex},
                   { "vaziatTaahol",driversList.Married},
                   { "madrakTahsili",driversList.Degree},
                   { "noeGovahinameh",driversList.LicenseType},
                   { "shomarehGovahinameh",driversList.LicenseNumber},
                   { "sharayetRanandegi",driversList.LicenseCondition},
                   { "tarikhSodoor",driversList.IssueDate},
                   { "tarikhSodoorAvalieh",driversList.FirstIssueDate},
                   { "moddatEtebar",driversList.LicenseExpirationId},
                   { "melliatID",driversList.Nationality},
                   { "shahr",driversList.City}
                 });
            }

            var tarafGharardadList = new List<Dictionary<string, object>>();
            if (contarct != null)
            {
                tarafGharardadList.Add(new Dictionary<string, object>
                {
                   { "haghighiHoghooghi",contarct.RealCustomer},
                   { "isBimehgozar",contarct.Insurer},
                   { "isPardakhtKonandeh",contarct.Payer},
                   { "isTarafAsli",contarct.MainPerson},
                   { "noeTarafGharardad",contarct.TypeOfContract},
                   { "shenasehMelliHoghooghi",contarct.NationalId},
                   { "codeMelli",contarct.NationalCode},
                   { "naam",contarct.FirstName},
                   { "naamKhanevadegi",contarct.LastName},
                   { "jensiat",contarct.Sex},
                   { "tarikhTavalod",contarct.BirthDate},
                   { "melliatID",contarct.Nationality},
                   { "vaziatTaahol",contarct.Married},
                   { "madrakTahsili",contarct.Degree},
                });
            }
            
            var contactDetails = new Dictionary<string, object>
            {
                   { "codePosti",requestModel?.ContactDetails?.PostalCode},
                   { "mobile",requestModel?.ContactDetails?.MobileNumber},
                   { "tel",requestModel?.ContactDetails?.TelephonenNumber},
                   { "neshani",requestModel?.ContactDetails?.Address},
                   { "shahrID",requestModel?.ContactDetails?.CityID},
            };
            var vasilehNaghlieh = new Dictionary<string, object>
            {
                   { "sefrKiloometr",requestModel?.Vehicle?.ZeroKilometer},
                   { "tipID",requestModel?.Vehicle?.TypeId},
                   { "rangID",requestModel?.Vehicle?.ColorId},
                   { "otaghBarID",requestModel?.Vehicle?.TruckId},
                   { "taghvimSaleSakht",requestModel?.Vehicle?.ManfactoringCalenderType},
                   { "saleSakht",requestModel?.Vehicle?.ProduceDate},
                   { "shomarehEntezami1",requestModel?.Vehicle?.PlaquePart1},
                   { "shomarehEntezami2",requestModel?.Vehicle?.PlaquePart2},
                   { "shomarehEntezami3",requestModel?.Vehicle?.PlaquePart3},
                   { "serialPelakID",requestModel?.Vehicle?.PleaqueSerial},
                   { "noePelakID",requestModel?.Vehicle?.PlaqueType},
                   { "shomarehShasi",requestModel?.Vehicle?.ChassisNumber},
                   { "shomarehMotor",requestModel?.Vehicle?.MotorNumber},
                   { "vin",requestModel?.Vehicle?.Vin},
                   { "keshvarSazandehID",requestModel?.Vehicle?.ManufactoringCountry},
            };
            var sherkatBimehGhabl = new Dictionary<string, object>
            {
                   { "sherkatBimehID",requestModel?.LastInsuranceCompany?.LastInsuranceCompanyId},
                   { "tarikhEnghezaBimehnameh",requestModel?.LastInsuranceCompany?.LastInsuranceExpireTime},
                   { "shomarehBimehnameh",requestModel?.LastInsuranceCompany?.InsuranceNumber},
            };
            var RequestBody = new Dictionary<string, object>
                {
                   { "shomarehUniqueGB", requestModel?.UniqueCode},
                   { "noeBimehID",requestModel?.InsuranceType },
                   { "tarikhShoroo",requestModel?.StartDate},
                   { "tarikhPayan",requestModel?.EndDate},
                   { "tedaadSaalHavadesBG",requestModel?.LastInsuranceDriverDciscountYears},
                   { "tedaadSaalSalesBG",requestModel?.LastInsuranceDiscountYears},
                   { "darsadTakhfifHavadesBG",requestModel?.LastInsuranceDriverDiscountPercent},
                   { "darsadTakhfifSalesBG",requestModel?.LastInsuranceDiscountPercent},
                   { "vaziatKhesaratHavadesBGID",requestModel?.LastInsuranceDriverDamageStatus},
                   { "vaziatKhesaratSalesBGID",requestModel?.LastInsuranceDamageStatus},
                   { "mashmoolTakhfif",requestModel?.DiscountQualify},
                   { "tarikhSarresidGhabli",requestModel?.PreviousInsuranceEndDate},
                   { "taahodMaali",requestModel?.CommitmentAmount},
                   { "taahodJaani",requestModel?.LifeCommitmentAmount},
                   { "taahodSarneshin",requestModel?.DriverCommitmentAmount},
                   { "moredEstefadehID",requestModel?.UsageCode},
                   { "movafeghatNamehID",requestModel?.AgreementCommitments},
                   { "vahedSodoorID",requestModel?.InsuranceUnitId},
                   { "marketerID",requestModel?.MarketerId},
                   { "ranandehList",ranandehlist},
                   { "tarafGharardadList",tarafGharardadList},
                   { "address",contactDetails},
                   { "vasilehNaghlieh",vasilehNaghlieh},
                   { "sherkatBimehGhabl",sherkatBimehGhabl},
                 };
            if (requestModel.IssuancePlanList != null && requestModel.IssuancePlanList.Any())
                RequestBody.Add("tarhSodoorIDList", requestModel.IssuancePlanList);
            return RequestBody.ToJson().ConvertToBytes();
        }


        private void MoveToPrevMediatorToGetValidSession(IDispatcherMessage dispatcherMessage)
        {
            dispatcherMessage.CallBackMediator = dispatcherMessage.GetMediatorName();
            dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.In.Insurance.InsuranceServicesLogin");
        }
        private void AddSessionToHeader(IDispatcherMessage dispatcherMessage, string Cookie)
        {
            if (!dispatcherMessage.RequestHeaders.ContainsKey("Cookie"))
                dispatcherMessage.RequestHeaders.Add("Cookie", new[] { Cookie });
            else
                dispatcherMessage.RequestHeaders["Cookie"] = new[] { Cookie };
        }
        private async Task ClearDependentCacheAndMoveBackward(IBackendCacheService cacheService, DispatcherMessage dispatcherMessage)
        {
            await cacheService.DeleteKey("InsuranceSessionIdKey");
            MoveToPrevMediatorToGetValidSession(dispatcherMessage);
        }
        private static async Task ExtendSessionCacheTime(DispatcherMessage dispatcherMessage, IBackendCacheService cacheService)
        {
            var sessionId = dispatcherMessage.GetExtraValue<string>("Cookie");
            var expiry = dispatcherMessage.ApiOptions["InsuranceSessionIdExpireDate"];
            await cacheService.SetAsync("InsuranceSessionIdKey", sessionId,
           TimeSpan.FromMinutes(double.Parse(expiry)));
        }
        #endregion
    }
}
