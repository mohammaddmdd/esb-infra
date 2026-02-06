using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.GetCustomerDepositInfoLight.Models
{
    public class ResultDataModel
    {
        public string DepositNumber { get; set; }
        public string MainCustomerNumber { get; set; }
        public string DepositTitle { get; set; }
        public string DepositTypeNumber { get; set; }
        public string DepositTypeTitle { get; set; }
        public string DepositState { get; set; }
        public List<CurrencyInfoVO> CurrencyInfo { get; set; }
        public string WithdrawRight { get; set; }
        public string BranchCode { get; set; }
        public string BranchName { get; set; }
        public string DepositIban { get; set; }
        public string IsSpecial { get; set; }
        public string IsLongTerm { get; set; }
        public string OpeningDate { get; set; }
        public List<string> WithdrawTool { get; set; }
        public string FollowCode { get; set; }
        public List<SignerInfoVO> SignerInfo { get; set; }
        public bool? IsActive { get; set; }
        public string DepositOldIban { get; set; }


        public static ResultDataModel Set(ResponseModel responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }
            return new ResultDataModel
            {
                DepositNumber = responseModel.DepositNumber,
                MainCustomerNumber = responseModel.MainCustomerNumber,
                DepositTitle = responseModel.DepositTitle,
                DepositTypeNumber = responseModel.DepositTypeNumber,
                DepositTypeTitle = responseModel.DepositTypeTitle,
                DepositState = responseModel.DepositState,
                CurrencyInfo = responseModel?.CurrencyInfo?.CurrencyInfoVO?.Select(x=>new CurrencyInfoVO
                {
                    CurrencyName = x.CurrencyName,
                    CurrencySwiftCode = x.CurrencySwiftCode,
                    ActualAmount = x.ActualAmount,
                    AvailableAmount = x.AvailableAmount,
                    DepositCurrencyState = x.DepositCurrencyState,
                }).ToList(),
                WithdrawRight = responseModel.WithdrawRight,
                BranchCode = responseModel.BranchCode,
                BranchName = responseModel.BranchName,
                DepositIban = responseModel.DepositIban,
                IsSpecial = responseModel.IsSpecial,
                IsLongTerm = responseModel.IsLongTerm,
                OpeningDate = responseModel.OpeningDate,
                WithdrawTool = responseModel.WithdrawTools?.String,
                FollowCode = responseModel.FollowCode,
                IsActive = string.IsNullOrWhiteSpace(responseModel.IsActive) ? null : responseModel.IsActive.ToSafeBool(),
                DepositOldIban = responseModel.DepositOldIban,
                SignerInfo = responseModel?.SignerInfo?.SignerInfoVO?.Select(x => new SignerInfoVO
                {
                    CustomerNumber = x.CustomerNumber,
                    CustomerRelationWithDepositEnglish = x.CustomerRelationWithDepositEnglish,
                    CustomerRelationWithDepositPersian = x.CustomerRelationWithDepositPersian,
                    FullName = x.FullName,
                    Portion = x.Portion,
                    ZoneActivityTypeCode = x.ZoneActivityTypeCode
                }).ToList()
            };
        }
    }
}