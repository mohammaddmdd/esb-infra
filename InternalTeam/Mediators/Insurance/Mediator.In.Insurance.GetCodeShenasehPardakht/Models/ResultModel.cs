using Mediator.In.Insurance.GetCodeShenasehPardakht.Convertor;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mediator.In.Insurance.GetCodeShenasehPardakht.Models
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
                ResultData = isSuccess ? Result.Set(responseModel) : null,
                ErrorList = isSuccess ? null : Result.GenerateErrorListItem(responseModel?.validations)
            }.ToJson();
        }
    }
    public class Result
    {
        public string DiscountPercent { get; set; }
        public string DriverDiscountPercent { get; set; }
        public string DiscountYears { get; set; }
        public string DriverDiscountYears { get; set; }
        public List<int> IssuancePlanList { get; set; }
        public double? NetInsuranceCost { get; set; }
        public double? Tax { get; set; }
        public double? Toll { get; set; }
        public string InsuranceCost { get; set; }
        public string Currency { get; set; }
        public string IdCode { get; set; }
        public string PaymentId { get; set; }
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
        public string LifeCommitmentAmount { get; set; }
        public string DriverCommitmentAmount { get; set; }
        public string DiscountQualify { get; set; }
        public string InsuranceTransferNumber { get; set; }
        public string InsuranceTransferCompanyId { get; set; }
        public string UsageCode { get; set; }
        public List<PremiumDetail> PremiumDetailList { get; set; }
        public double? PremiumAmount {get; set; }
        public string Id { get; set; }
        public static Result Set(ResponseModel responseModel)
        {
            return responseModel == null ? null : new Result
            {
                DiscountPercent = responseModel.result?.darsadTakhfifSales,
                DriverDiscountPercent = responseModel.result?.darsadTakhfifHavades,
                DiscountYears = responseModel.result?.tedaadSaalAdamKhesaratSales,
                DriverDiscountYears = responseModel.result?.tedaadSaalAdamKhesaratHavades,
                IssuancePlanList = responseModel?.result?.tarhSodoorIDList,
                NetInsuranceCost = double.Parse(responseModel.result?.haghbimehKhales),
                Tax = double.Parse(responseModel.result?.maaliat),
                Toll = double.Parse(responseModel.result?.avarez),
                InsuranceCost = responseModel.result?.haghbimeh,
                Currency = responseModel.result?.vahedPooli,
                IdCode = responseModel?.codeShenaseh,
                PaymentId = responseModel?.result?.parameter?.shenasehPardakht,
                MarketingType = responseModel?.result?.parameter?.noeMarketing,
                SystemType = responseModel?.result?.parameter?.noeSystem,
                IssuenceCenter = responseModel?.result?.parameter?.vahedSodoorID,
                MarketerID = responseModel?.result?.parameter?.marketerID,
                DraftNumber = responseModel?.result?.parameter?.shomarehPishnevis,
                DraftSequence = responseModel?.result?.parameter?.sequencePishnevis,
                LastInsuranceNumber = responseModel?.result?.parameter?.shomarehUniqueGB,
                StartDate = DateTimeConvertor.UnixTimeStampToDateTime(responseModel?.result?.parameter?.tarikhShoroo),
                EndDate = DateTimeConvertor.UnixTimeStampToDateTime(responseModel?.result?.parameter?.tarikhPayan),
                AggreementCode = responseModel?.result?.parameter?.movafeghatNamehID,
                LifeCommitmentAmount = responseModel?.result?.parameter?.taahodJaani?.DoubleToNonExponential().ToString(),
                DriverCommitmentAmount = responseModel?.result?.parameter?.taahodSarneshin?.DoubleToNonExponential().ToString(),
                DiscountQualify = responseModel?.result?.parameter?.mashmoolTakhfif,
                InsuranceTransferNumber = responseModel?.result?.parameter?.shomarehBimehnamehEnteghali,
                InsuranceTransferCompanyId = responseModel?.result?.parameter?.sherkatBimehEnteghaliID,
                UsageCode = responseModel?.result?.parameter?.moredEstefadehID,
                PremiumAmount = responseModel?.mablagh,
                Id = responseModel.refID,
                PremiumDetailList = responseModel.result?.haghBimehDetailList?.Select(x => new PremiumDetail
                {
                    Name = x.naam,
                    Code = x.code,
                    Priority = x.olaviat,
                    Premium = double.Parse(x.haghBimeh)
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
        public double? Premium { get; set; }
    }
}