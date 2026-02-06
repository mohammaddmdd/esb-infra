using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mediator.In.Insurance.GetCodeShenasehPardakht.Request.Convertor;
using Mediator.In.Insurance.GetCodeShenasehPardakht.Request.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;


namespace Mediator.In.Insurance.GetCodeShenasehPardakht.Request
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();

                dispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.IN.INSURANCE.GETCODESHENASEHPARDAKHT.REQUEST", GenerateRequestBody(requestModel, dispatcherMessage));
                dispatcherMessage.IsPreMediationStep = true;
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

        #region Private Methods
        private string GenerateRequestBody(RequestModel requestModel, IDispatcherMessage dispatcherMessage)
        {
            var searchAssuranceByUniqueCodeResult = dispatcherMessage.GetExtraValue<string>("RESPONSE-MEDIATOR.DGT.ASSURANCE.SEARCHASSURANCEBYUNIQUECODE").JsonDeserialize<SearchAssuranceByUniqueCodeResultModel>();
            var insurancePolicies = searchAssuranceByUniqueCodeResult?.ResultData?.Policies?.LastOrDefault();
            var supplements = insurancePolicies?.Supplements?.LastOrDefault();

            var tedaadSaalHavadesBG = supplements?.DiscountPersonYearNumber;
            if (string.IsNullOrEmpty(tedaadSaalHavadesBG))
                tedaadSaalHavadesBG = insurancePolicies?.DiscountPersonYearNumber;

            if (string.IsNullOrEmpty(tedaadSaalHavadesBG))
                BadRequest();

            var tedaadSaalSalesBG = supplements?.DiscountFinancialYearNumber;
            if (string.IsNullOrEmpty(tedaadSaalSalesBG))
                tedaadSaalSalesBG = insurancePolicies?.DiscountFinancialYearNumber;

            if (string.IsNullOrEmpty(tedaadSaalSalesBG))
                BadRequest();

            var darsadTakhfifHavadesBG = supplements?.DiscountPersonYearPercent;
            if (string.IsNullOrEmpty(darsadTakhfifHavadesBG))
                darsadTakhfifHavadesBG = insurancePolicies?.DiscountPersonYearPercent;

            if (string.IsNullOrEmpty(darsadTakhfifHavadesBG))
                BadRequest();

            var darsadTakhfifSalesBG = supplements?.DiscountFinancialYearPercent;
            if (string.IsNullOrEmpty(darsadTakhfifSalesBG))
                darsadTakhfifSalesBG = insurancePolicies?.DiscountFinancialYearPercent;

            if (string.IsNullOrEmpty(darsadTakhfifSalesBG))
                BadRequest();


            var beginDate = insurancePolicies?.BeginDate;
            var endDate = insurancePolicies?.EndDate;

            if (string.IsNullOrEmpty(beginDate))
                BadRequest();

            if (string.IsNullOrEmpty(endDate))
                BadRequest();

            DateTime GregorianBeginDate = DateTime.Parse(beginDate.ToGregorianDate());
            DateTime GregorianEndDate = DateTime.Parse(endDate.ToGregorianDate());
            var totalDays = (GregorianEndDate - GregorianBeginDate).TotalDays;
            var mashmoolTakhfif = (totalDays >= 364 && totalDays <= 366) ? 0 : 1;

            if (string.IsNullOrEmpty(insurancePolicies?.ProduceDate))
                BadRequest();

            var losses = insurancePolicies?.Losses;

            var VaziatKhesarat = GetVaziatKhesaratID(dispatcherMessage, losses);

            var inquiryPersonByNidBirthDate = GetInquiryPersonByNidBirthDate(dispatcherMessage);

            var requestModelForMainService = new MainServiceRequestModel()
            {
                UniqueCode = requestModel.UniqueCode,
                InsuranceType = GetInsuranceTypeId(dispatcherMessage),
                StartDate = DateTimeConvertor.ConvertShamsiDateTimeToTimeStampInMillisecond(requestModel.StartDate),
                EndDate = DateTimeConvertor.ConvertShamsiDateTimeToTimeStampInMillisecond(requestModel.EndDate),
                LastInsuranceDriverDiscountYears = int.Parse(tedaadSaalHavadesBG),
                LastInsuranceDiscountYears = int.Parse(tedaadSaalSalesBG),
                LastInsuranceDriverDiscountPercent = int.Parse(darsadTakhfifHavadesBG),
                LastInsuranceDiscountPercent = int.Parse(darsadTakhfifSalesBG),
                LastInsuranceDriverDamageStatus = VaziatKhesarat["VaziatKhesaratHavadesBGID"],
                LastInsuranceDamageStatus = VaziatKhesarat["VaziatKhesaratSalesBGID"],
                DiscountQualify = mashmoolTakhfif,
                PreviousInsuranceEndDate = DateTimeConvertor.ConvertShamsiDateTimeToTimeStampInMillisecond(string.Concat(endDate, " 12:00:00:000")),
                CommitmentAmount = Convert.ToDecimal(requestModel.CommitmentAmount),
                LifeCommitmentAmount = GetLifeCommitmentAmount(dispatcherMessage),
                DriverCommitmentAmount = GetDriverCommitmentAmount(dispatcherMessage),
                UsageCode = int.Parse(requestModel.UsageCode),
                InsuranceUnitId = int.Parse(requestModel.InsuranceUnitId),
                Driver = GetDriversList(requestModel.Driver, inquiryPersonByNidBirthDate),
                Contarct = GetContarctList(requestModel.Contarct, inquiryPersonByNidBirthDate),
                ContactDetails = GetAddress(requestModel.ContactDetails),
                Vehicle = GetVehicle(requestModel.Vehicle, insurancePolicies, dispatcherMessage),
                AgreementCommitments = !string.IsNullOrEmpty(requestModel.AgreementCommitments) ? int.Parse(requestModel.AgreementCommitments) : (int?)null,
                MarketerId = !string.IsNullOrEmpty(requestModel.MarketerId) ? int.Parse(requestModel.MarketerId) : (int?)null,
                IssuancePlanList = requestModel.IssuancePlanList,
                LastInsuranceCompany = GetLastInsuranceCompany(insurancePolicies, dispatcherMessage),
            };

            return requestModelForMainService.ToJson();
        }
        private int GetInsuranceTypeId(IDispatcherMessage dispatcherMessage)
        {
            var insuranceType = dispatcherMessage.GetExtraValue<string>("InsuranceType");
            if (string.IsNullOrEmpty(insuranceType))
                BadRequest();

            var serializeResult = insuranceType.JsonDeserialize<InsuranceTypeResultModel>();
            if (serializeResult?.ResultData == null || !serializeResult.ResultData.Any())
                BadRequest();

            return serializeResult.ResultData.Where(x => x.Code.ToLower() == "bimehshakhssales").FirstOrDefault().AnvaBimehID;
        }

        private Dictionary<string, int> GetVaziatKhesaratID(IDispatcherMessage dispatcherMessage, List<ResultLosses> losses)
        {
            int countMaali = 0, countJaani = 0, countSarneshin = 0;
            if (losses != null && losses.Any())
            {
                countMaali = losses.Where(x => Double.Parse(x.PayAmount) > 0 && x.LossesType?.Trim() == "مالی").GroupBy(x => x.LossesCompanyDocNo).Count();
                countJaani = losses.Where(x => Double.Parse(x.PayAmount) > 0 && x.LossesType?.Trim() == "جانی").GroupBy(x => x.LossesCompanyDocNo).Count();
                countSarneshin = losses.Where(x => Double.Parse(x.PayAmount) > 0 && x.LossesType?.Trim() == "حوادث راننده").GroupBy(x => x.LossesCompanyDocNo).Count();
            }
            var thirdPartyDiscount = dispatcherMessage.GetExtraValue<string>("ThirdPartyDiscount");
            if (string.IsNullOrEmpty(thirdPartyDiscount))
                BadRequest();

            var thirdPartyDiscountResultModel = thirdPartyDiscount.JsonDeserialize<ThirdPartyDiscountResultModel>();
            Dictionary<string, int> result = new Dictionary<string, int>();

            if (thirdPartyDiscountResultModel?.ResultData == null)
                BadRequest();

            result.Add("VaziatKhesaratSalesBGID", thirdPartyDiscountResultModel.ResultData.Where(x => x.LifeDamageNumber == countJaani && x.FinancialDamageNumber == countMaali && x.DriverDamageNumber == countSarneshin).FirstOrDefault().DiscountStatus);
            result.Add("VaziatKhesaratHavadesBGID", thirdPartyDiscountResultModel.ResultData.Where(x => x.DriverDamageNumber == countSarneshin && x.DriverDamage == 0).FirstOrDefault().DiscountStatus);

            return result;
        }
        private decimal GetLifeCommitmentAmount(IDispatcherMessage dispatcherMessage)
        {
            var taahodJaani = dispatcherMessage.GetExtraValue<string>("TaahodJaani");
            if (string.IsNullOrEmpty(taahodJaani))
                BadRequest();

            var serializeResult = taahodJaani.JsonDeserialize<TaahodJaaniResultModel>();
            if (serializeResult?.ResultData == null || !serializeResult.ResultData.Any())
                BadRequest();

            return serializeResult.ResultData.FirstOrDefault().CommitmentAmount;
        }

        private decimal GetDriverCommitmentAmount(IDispatcherMessage dispatcherMessage)
        {
            var taahodSarneshin = dispatcherMessage.GetExtraValue<string>("TaahodSarneshin");
            if (string.IsNullOrEmpty(taahodSarneshin))
                BadRequest();

            var serializeResult = taahodSarneshin.JsonDeserialize<TaahodSarneshinResultModel>();
            if (serializeResult?.ResultData == null || !serializeResult.ResultData.Any())
                BadRequest();

            return serializeResult.ResultData.FirstOrDefault().CommitmentAmount;
        }

        private DriversForMainService GetDriversList(Driver driver, InquiryPersonByNidBirthDateResultModel inquiryPersonByNidBirthDate)
        {
            if (driver != null)
            {
                (string name, string family, int gender, string nationalCode) = GetInquiryPersonInfo("0", driver.NationalCode, inquiryPersonByNidBirthDate);

                var convertName = Convert.FromBase64String(name);
                name = System.Text.Encoding.UTF8.GetString(convertName);
                var convertFamily = Convert.FromBase64String(family);
                family = System.Text.Encoding.UTF8.GetString(convertFamily);

                return new DriversForMainService()
                {
                    MainPerson = driver.MainPerson,
                    Insurer = true,
                    Payer = driver.MainPerson,
                    RealCustomer = 0,
                    TypeOfContract = 5,
                    Owner = driver.Owner,
                    Married = !string.IsNullOrEmpty(driver.Married) ? int.Parse(driver.Married) : (int?)null,
                    FirstName = name,
                    LastName = family,
                    NationalCode = driver.NationalCode,
                    Sex = gender == 0 ? 1 : 0,
                    Degree = !string.IsNullOrEmpty(driver.Degree) ? int.Parse(driver.Degree) : (int?)null,
                    BirthDate = DateTimeConvertor.ConvertShamsiDateTimeToTimeStampInMillisecond(driver.BirthDate),
                    LicenseType = int.Parse(driver.LicenseType),
                    LicenseNumber = driver.LicenseNumber,
                    LicenseCondition = int.Parse(driver.LicenseCondition),
                    IssueDate = DateTimeConvertor.ConvertShamsiDateTimeToTimeStampInMillisecond(driver.IssueDate),
                    FirstIssueDate = DateTimeConvertor.ConvertShamsiDateTimeToTimeStampInMillisecond(driver.FirstIssueDate),
                    LicenseExpirationId = int.Parse(driver.LicenseExpirationId),
                    Nationality = int.Parse(driver.Nationality),
                    City = int.Parse(driver.City),
                };
            }
            return null;
        }

        private (string name, string family, int gender, string nationalCode) GetInquiryPersonInfo(string realCustomer, string nationalCode, InquiryPersonByNidBirthDateResultModel inquiryPersonByNidBirthDateResult)
        {
            if (realCustomer == "0")
            {
                if (inquiryPersonByNidBirthDateResult?.ResultData == null)
                    BadRequest();

                var inquiryPersonInfo = inquiryPersonByNidBirthDateResult.ResultData.Where(x => x.ResultData.NationalId == nationalCode).FirstOrDefault();
                if (inquiryPersonInfo?.ResultData == null)
                    BadRequest();
                return (inquiryPersonInfo.ResultData.Name, inquiryPersonInfo.ResultData.Family, inquiryPersonInfo.ResultData.Gender, inquiryPersonInfo.ResultData.NationalId);
            }
            else return ("", "", 0, nationalCode);
        }

        private ContarctForMainService GetContarctList(Contarct contract, InquiryPersonByNidBirthDateResultModel inquiryPersonByNidBirthDate)
        {
            if (contract != null)
            {
                (string name, string family, int gender, string nationalCode) = GetInquiryPersonInfo(contract.RealCustomer, contract.NationalCode, inquiryPersonByNidBirthDate);
                var convertName = Convert.FromBase64String(name);
                name = System.Text.Encoding.UTF8.GetString(convertName);
                var convertFamily = Convert.FromBase64String(family);
                family = System.Text.Encoding.UTF8.GetString(convertFamily);

                return new ContarctForMainService()
                {
                    RealCustomer = int.Parse(contract.RealCustomer),
                    Insurer = true,
                    Payer = contract.MainPerson,
                    MainPerson = contract.MainPerson,
                    TypeOfContract = 9,
                    NationalId = contract.NationalId,
                    NationalCode = contract.NationalCode,
                    FirstName = name,
                    LastName = family,
                    Sex = gender == 0 ? 1 : 0,
                    BirthDate = DateTimeConvertor.ConvertShamsiDateTimeToTimeStampInMillisecond(contract.BirthDate),
                    Nationality = int.Parse(contract.Nationality),
                    Married = !string.IsNullOrEmpty(contract.Married) ? int.Parse(contract.Married) : (int?)null,
                    Degree = !string.IsNullOrEmpty(contract.Degree) ? int.Parse(contract.Degree) : (int?)null,
                };
            }
            return null;
        }

        private ContactDetailsForMainService GetAddress(ContactDetails address)
        {
            return new ContactDetailsForMainService
            {
                PostalCode = address.PostalCode,
                MobileNumber = address.MobileNumber,
                TelephonenNumber = address.TelephonenNumber,
                Address = address.Address,
                CityID = address.CityID
            };
        }

        private VehicleForMainService GetVehicle(Vehicle vehicle, ResultPolicies insurancePolicies, IDispatcherMessage dispatcherMessage)
        {
            if (vehicle != null)
            {
                int.TryParse(insurancePolicies.ProduceDate, out int saleSakht);
                var taghvimSaleSakht = (saleSakht >= 1350 && saleSakht <= 1450) ? 0 : (saleSakht >= 1950 && saleSakht <= 2050) ? 1 : -1;
                var plaque = insurancePolicies.Supplements.Any() ? insurancePolicies.Supplements.LastOrDefault()?.Plaque : insurancePolicies.Plaque;
                var manufactoringCountry = insurancePolicies.CountryCode;
                var serializeResult = dispatcherMessage.GetExtraValue<string>("Country").JsonDeserialize<CountryResultModel>();
                var keshvarSazandehID = serializeResult.ResultData.Where(x => x.CountryCode.ToString() == manufactoringCountry).FirstOrDefault()?.CentralInsuranceCode;

                return new VehicleForMainService
                {
                    ZeroKilometer = 1,
                    TypeId = int.Parse(vehicle.TypeId),
                    ColorId = int.Parse(vehicle.ColorId),
                    TruckId = !string.IsNullOrEmpty(vehicle.TruckId) ? int.Parse(vehicle.TruckId) : (int?)null,
                    ManfactoringCalenderType = taghvimSaleSakht,
                    ProduceDate = int.Parse(insurancePolicies.ProduceDate),
                    PlaquePart1 = int.Parse(plaque.Substring(0, 3)),
                    PlaquePart2 = plaque.Substring(3, 1),
                    PlaquePart3 = int.Parse(plaque.Substring(7, 2)),
                    PleaqueSerial = int.Parse(vehicle.PleaqueSerialId),
                    PlaqueType = int.Parse(vehicle.PlaqueType),
                    ChassisNumber = insurancePolicies.ChasisNumber,
                    MotorNumber = insurancePolicies.MotorNumber,
                    Vin = insurancePolicies.VIN,
                    ManufactoringCountry = int.Parse(manufactoringCountry),
                };
            }
            return null;
        }

        private LastInsuranceCompanyForMainService GetLastInsuranceCompany(ResultPolicies insurancePolicies, IDispatcherMessage dispatcherMessage)
        {
            var lastCompanyCode = insurancePolicies.LastCompanyCode;
            var serializeResult = dispatcherMessage.GetExtraValue<string>("InsuranceCompany").JsonDeserialize<InsuranceCompanyResultModel>();
            if (serializeResult?.ResultData == null)
                BadRequest();
            var sherkatBimehID = serializeResult.ResultData.Where(x => x.CentralInsuranceCode.ToString() == lastCompanyCode).FirstOrDefault()?.InsuranceCompanyCode;
            return new LastInsuranceCompanyForMainService
            {
                LastInsuranceCompanyId = sherkatBimehID,
                LastInsuranceExpireTime = DateTimeConvertor.ConvertShamsiDateTimeToTimeStampInMillisecond(string.Concat(insurancePolicies.EndDate, " 12:00:00:000")),
                InsuranceNumber = insurancePolicies.LastCompanyDocumentNumber
            };
        }

        private InquiryPersonByNidBirthDateResultModel GetInquiryPersonByNidBirthDate(IDispatcherMessage dispatcherMessage)
        {
            var batchInquiryPersonByNidBirthDate = dispatcherMessage.GetExtraValue<string>("BatchInquiryPersonByNidBirthDate");
            if (string.IsNullOrEmpty(batchInquiryPersonByNidBirthDate))
                BadRequest();

            return batchInquiryPersonByNidBirthDate.JsonDeserialize<InquiryPersonByNidBirthDateResultModel>();
        }

        private void BadRequest()
        {
            throw new MediatorException("OtherServiceCallProblem", 3708);
        }
        #endregion
    }
}