using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mediator.In.Insurance.EstelamSales.Request.Convertor;
using Mediator.In.Insurance.EstelamSales.Request.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.In.Insurance.EstelamSales.Request
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                
                dispatcherMessage.SetExtraValue("requestModel", GenerateRequestBody(requestModel, dispatcherMessage)) ;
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
            var searchAssuranceByUniqueCodeResult = dispatcherMessage.GetExtraValue<string>("RESPONSE-MEDIATOR.DGT.ASSURANCE.SEARCHASSURANCEBYUNIQUECODE").JsonDeserialize<SearchAssuranceByUniqueCodeResult>();
            var insurancePolicies = searchAssuranceByUniqueCodeResult?.ResultData?.Policies?.LastOrDefault();

            var tedaadSaalHavadesBG = insurancePolicies?.Supplements?.LastOrDefault()?.DiscountPersonYearNumber;
            if (string.IsNullOrEmpty(tedaadSaalHavadesBG))
                tedaadSaalHavadesBG = insurancePolicies?.DiscountPersonYearNumber;
            
            if (string.IsNullOrEmpty(tedaadSaalHavadesBG))
                BadRequest();

            var tedaadSaalSalesBG = insurancePolicies?.Supplements?.LastOrDefault()?.DiscountFinancialYearNumber;
            if (string.IsNullOrEmpty(tedaadSaalSalesBG))
                tedaadSaalSalesBG = insurancePolicies?.DiscountFinancialYearNumber;

            if (string.IsNullOrEmpty(tedaadSaalSalesBG))
                BadRequest();

            var darsadTakhfifHavadesBG = insurancePolicies?.Supplements?.LastOrDefault()?.DiscountPersonYearPercent;
            if (string.IsNullOrEmpty(darsadTakhfifHavadesBG))
                darsadTakhfifHavadesBG = insurancePolicies?.DiscountPersonYearPercent;

            if (string.IsNullOrEmpty(darsadTakhfifHavadesBG))
                BadRequest();

            var darsadTakhfifSalesBG = insurancePolicies?.Supplements?.LastOrDefault()?.DiscountFinancialYearPercent;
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
           var mashmoolTakhfif =( totalDays >= 364 && totalDays <= 366) ? 0 : 1;

            if (string.IsNullOrEmpty(insurancePolicies?.ProduceDate))
                BadRequest();

            int.TryParse(insurancePolicies?.ProduceDate , out int saleSakht);
            var taghvimSaleSakht = (saleSakht >= 1350 && saleSakht <= 1450) ? 0 : (saleSakht >= 1950 && saleSakht <= 2050)? 1: -1;
          
            var losses = insurancePolicies?.Losses;

            var VaziatKhesarat = GetVaziatKhesaratID(dispatcherMessage, losses);


            var requestModelForMainService = new RequestModelForMainService() {
                InsuranceType = GetInsuranceTypeId(dispatcherMessage),
                StartDate = DateTimeConvertor.ConvertShamsiDateTimeToTimeStampInMillisecond(requestModel.StartDate),
                EndDate = DateTimeConvertor.ConvertShamsiDateTimeToTimeStampInMillisecond(requestModel.EndDate),
                PreviousInsuranceEndDate = DateTimeConvertor.ConvertShamsiDateTimeToTimeStampInMillisecond(string.Concat(endDate," 12:00:00:000")),
                DiscountPersonYearNumber = int.Parse(tedaadSaalHavadesBG),
                DiscountFinancialYearNumber = int.Parse(tedaadSaalSalesBG),
                DiscountPersonYearPercent = int.Parse(darsadTakhfifHavadesBG),
                DiscountFinancialYearPercent = int.Parse(darsadTakhfifSalesBG),
                LastInsuranceDriverDamageStatus = VaziatKhesarat["VaziatKhesaratHavadesBGID"],
                LastInsuranceDamageStatus = VaziatKhesarat["VaziatKhesaratSalesBGID"],
                DiscountQualify = mashmoolTakhfif,
                CommitmentAmount = double.Parse(requestModel.CommitmentAmount),  
                LifeCommitmentAmount = GetLifeCommitmentAmount(dispatcherMessage),  
                DriverCommitmentAmount = GetDriverCommitmentAmount(dispatcherMessage),
                TypeId = int.Parse(requestModel.TypeId),
                PlaqueType = int.Parse(requestModel.PlaqueType),
                UsageCode = int.Parse(requestModel.UsageCode),
                TruckId = !string.IsNullOrEmpty(requestModel.TruckId) ? int.Parse(requestModel.TruckId):(int?) null,
                ManfactoringCalenderType = taghvimSaleSakht ,
                ManufactoringYear = saleSakht,
                IssuancePlanList = requestModel.IssuancePlanList ,
                AgreementCommitments = requestModel.AgreementCommitments
            };   
            
            return requestModelForMainService.ToJson();
        }
        private void BadRequest()
        {
            throw new MediatorException("OtherServiceCallProblem", 3708);
        }
        private int GetInsuranceTypeId(IDispatcherMessage dispatcherMessage)
        {
            var insuranceType = dispatcherMessage.GetExtraValue<string>("InsuranceType");
            if (string.IsNullOrEmpty(insuranceType))
                BadRequest();

            var serializeResult = insuranceType.JsonDeserialize<InsuranceTypeResponseModel>();
                return serializeResult.ResultData.Where(x => x.Code.ToLower() == "bimehshakhssales").FirstOrDefault().AnvaBimehID;
        }

        private Dictionary<string,int> GetVaziatKhesaratID(IDispatcherMessage dispatcherMessage , List<ResultLosses> losses)
        {
            int countMaali=0, countJaani=0, countSarneshin=0;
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
            Dictionary<string, int> result = new Dictionary<string,int>();

            result.Add("VaziatKhesaratSalesBGID", thirdPartyDiscountResultModel.ResultData.Where(x => x.LifeDamageNumber == countJaani && x.FinancialDamageNumber == countMaali && x.DriverDamageNumber == countSarneshin).FirstOrDefault().DiscountStatus);
            result.Add("VaziatKhesaratHavadesBGID", thirdPartyDiscountResultModel.ResultData.Where(x => x.DriverDamageNumber == countSarneshin && x.DriverDamage == 0).FirstOrDefault().DiscountStatus);
            
            return result;

        }
        private double GetLifeCommitmentAmount(IDispatcherMessage dispatcherMessage)
        {
            var taahodJaani = dispatcherMessage.GetExtraValue<string>("TaahodJaani");
            if (string.IsNullOrEmpty(taahodJaani))
                BadRequest();

            var serializeResult = taahodJaani.JsonDeserialize<TaahodJaaniResultModel>();
            return serializeResult.ResultData.FirstOrDefault().CommitmentAmount;
        }

        private double GetDriverCommitmentAmount(IDispatcherMessage dispatcherMessage)
        {
            var taahodSarneshin = dispatcherMessage.GetExtraValue<string>("TaahodSarneshin");
            if (string.IsNullOrEmpty(taahodSarneshin))
                BadRequest();

            var serializeResult = taahodSarneshin.JsonDeserialize<TaahodSarneshinResultModel>();
            return serializeResult.ResultData.FirstOrDefault().CommitmentAmount;
        }
        #endregion
    }
}
