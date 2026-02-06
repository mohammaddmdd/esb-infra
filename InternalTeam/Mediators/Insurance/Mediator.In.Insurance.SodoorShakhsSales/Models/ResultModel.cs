using Mediator.In.Insurance.SodoorShakhsSales.Convertor;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mediator.In.Insurance.SodoorShakhsSales.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public Result ResultData { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<ErrorItem> ErrorList { get; set; }
        public static string Set(Message message, ResponseModel responseModel = null)
        {
            var isSuccess = message.RsCode == 1;
            return new ResultModel
            {
                IsSuccess = isSuccess,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = isSuccess && responseModel!=null ? Result.Set(responseModel) : null,
                ErrorList = isSuccess ? null : Result.GenerateErrorListItem(responseModel?.Validations)
            }.ToJson();
        }
    }
    public class Result
    {
        public string InsuranceNumber { get; set; }
        public string CenteralInsuranceNumber { get; set; }
        public string InsuranceId { get; set; }
        public string NetInsuranceCost { get; set; }
        public string Tax { get; set; }
        public string Toll { get; set; }
        public string InsuranceCost { get; set; }
        public string Currency { get; set; }
        public string IdCode { get; set; }
        public string MarketingType { get; set; }
        public string SystemType { get; set; }
        public string IssuenceCenter { get; set; }
        public string MarketerID { get; set; }
        public string DraftNumber { get; set; }
        public string DraftSequence { get; set; }
        public string LastInsuranceNumber { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public string AggreementCode { get; set; }
        public string PaymentId { get; set; }
        public string LifeCommitmentAmount { get; set; }
        public string CommitmentAmount { get; set; }
        public string DriverCommitmentAmount { get; set; }
        public string DiscountQualify { get; set; }
        public string LastInsuranceDamageStatus { get; set; }
        public string LastInsuranceDriverDamageStatus { get; set; }
        public string LastInsuranceDiscountPercent { get; set; }
        public string LastInsuranceDriverDiscountPercent { get; set; }
        public string LastInsuranceDiscountYears { get; set; }
        public string LastInsuranceDriverDiscountYears { get; set; }
        public string DiscountPercent { get; set; }
        public string DiscountYears { get; set; }
        public string DriverDiscountPercent { get; set; }
        public string DriverDiscountYears { get; set; }
        public string InsuranceTransferNumber { get; set; }
        public string InsuranceTransferCompanyId { get; set; }
        public string UsedType { get; set; }
        public List<string> IssuancePlanList { get; set; }
        public List<FinancialDocuments> FinancialDocumentsList { get; set; }
        public List<PremiumDetail> PremiumDetailList { get; set; }
        public static Result Set(ResponseModel responseModel)
        {
            return responseModel == null ? null : new Result
            {
                LifeCommitmentAmount = responseModel?.Parameter?.TaahodJaani?.DoubleToNonExponential().ToSafeString(),
                UsedType = responseModel?.Parameter?.MoredEstefadehID,
                InsuranceTransferCompanyId = responseModel?.Parameter?.SherkatBimehEnteghaliID,
                InsuranceTransferNumber = responseModel?.Parameter?.ShomarehBimehnamehEnteghali,
                DiscountPercent = responseModel.DarsadTakhfifSales,
                DriverDiscountPercent = responseModel.DarsadTakhfifHavades,
                DriverDiscountYears = responseModel.TedaadSaalAdamKhesaratHavades,
                DiscountYears = responseModel.TedaadSaalAdamKhesaratSales,
                LastInsuranceDriverDiscountYears = responseModel?.Parameter?.TedaadSaalHavadesBG,
                LastInsuranceDriverDiscountPercent = responseModel?.Parameter?.DarsadTakhfifHavadesBG,
                LastInsuranceDiscountYears = responseModel?.Parameter?.TedaadSaalSalesBG,
                LastInsuranceDiscountPercent = responseModel?.Parameter?.DarsadTakhfifSalesBG,
                LastInsuranceDriverDamageStatus = responseModel?.Parameter?.VaziatKhesaratHavadesBGID,
                DiscountQualify = responseModel?.Parameter?.MashmoolTakhfif,
                LastInsuranceDamageStatus = responseModel?.Parameter?.VaziatKhesaratSalesBGID,
                CommitmentAmount = responseModel?.Parameter?.TaahodMaali?.DoubleToNonExponential().ToSafeString(),
                DriverCommitmentAmount = responseModel?.Parameter?.TaahodSarneshin?.DoubleToNonExponential().ToSafeString(),
                MarketingType = responseModel?.Parameter?.NoeMarketing,
                SystemType = responseModel?.Parameter?.NoeSystem,
                IssuenceCenter = responseModel?.Parameter?.VahedSodoorID,
                MarketerID = responseModel?.Parameter?.MarketerID,
                DraftNumber = responseModel?.Parameter?.ShomarehPishnevis,
                DraftSequence = responseModel?.Parameter?.SequencePishnevis,
                LastInsuranceNumber = responseModel?.Parameter?.ShomarehUniqueGB,
                StartDate = responseModel?.Parameter?.TarikhShoroo,
                EndDate = responseModel?.Parameter?.TarikhPayan,
                AggreementCode = responseModel?.Parameter?.MovafeghatNamehID,
                IssuancePlanList = responseModel?.TarhSodoorIDList,
                PaymentId = responseModel?.Parameter?.ShenasehPardakht,
                InsuranceNumber = responseModel.ShomarehBimehnameh,
                CenteralInsuranceNumber = responseModel.ShomarehBimehnamehMarkazi,
                InsuranceId = responseModel.Id,
                NetInsuranceCost = responseModel.HaghbimehKhales?.DoubleToNonExponential().ToSafeString(),
                Tax = responseModel.Maaliat?.DoubleToNonExponential().ToSafeString(),
                Toll = responseModel.Avarez?.DoubleToNonExponential().ToSafeString(),
                InsuranceCost = responseModel.Haghbimeh?.DoubleToNonExponential().ToSafeString(),
                Currency = responseModel.VahedPooli,
                IdCode = responseModel?.Parameter?.CodeShenaseh,
                FinancialDocumentsList = responseModel.AsnadMaaliList?.Select(x => new FinancialDocuments
                {
                    Amount = x.Mablagh?.DoubleToNonExponential().ToSafeString(),
                    IdCode = x.Codehenaseh,
                    DueDate = string.IsNullOrEmpty(x.TarikhSarresid) ? null : DateTimeConvertor.UnixTimeStampToDateTime(x.TarikhSarresid),
                    InsuranceAccount = x.HesabBimeh,
                    Currency = x.VahedPooli,
                    PaymentCode = x.ShenasehPardakht,
                    Bank = x.Baank,
                    FinancialDocumentType = x.NoeMostanad

                }).ToList(),
                PremiumDetailList = responseModel.HaghBimehDetailList?.Select(x => new PremiumDetail
                {
                    Name = x.Naam,
                    Code = x.Code,
                    Priority = x.Olaviat,
                    Premium = x.HaghBimeh?.DoubleToNonExponential().ToSafeString()
                }).ToList(),
            };
        }
        public static List<ErrorItem> GenerateErrorListItem(List<Validation> validations)
        {
            if (validations == null || validations?.Count == 0) return null;
            var errorList = new List<ErrorItem>();

            foreach (var validation in validations)
                errorList.Add(new ErrorItem { Code = 0, Desc = validation.Name, ParamPath = null, ParamName = null });
            return errorList;
        }
    }
    public class PremiumDetail
    {
        public string Name { get; set; }
        public string Code { get; set; }
        public string Priority { get; set; }
        public string Premium { get; set; }
    }
    public class FinancialDocuments
    {
        public string Amount { get; set; }
        public string IdCode { get; set; }
        public string DueDate { get; set; }
        public string InsuranceAccount { get; set; }
        public string Currency { get; set; }
        public string PaymentCode { get; set; }
        public string Bank { get; set; }
        public string FinancialDocumentType { get; set; }
    }

}
