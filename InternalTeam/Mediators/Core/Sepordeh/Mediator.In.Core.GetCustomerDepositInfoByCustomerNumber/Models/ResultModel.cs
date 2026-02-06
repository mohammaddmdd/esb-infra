using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.GetCustomerDepositInfoByCustomerNumber.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public int RsCode { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public static string Set(bool isSuccess, string message, int rsCode, DepositInfoVOs responseModel = null)
        {
            return new ResultModel
            {
                IsSuccess = isSuccess,
                Message = message,
                RsCode = rsCode,
                ResultData = ResultData.Set(responseModel)
            }.ToJson();
        }
    }

    public class ResultData
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<DepositInfo> DepositInfo { get; set; }

        public static ResultData Set(DepositInfoVOs responseModel)
        {
            var depositInfo = responseModel?.DepositInfoLightVos?.Select(x => new DepositInfo
            {
                DepositNumber = x.DepositNumber,
                MainCustomerNumber = x.MainCustomerNumber,
                DepositTitle = x.DepositTitle,
                DepositTypeNumber = x.DepositTypeNumber,
                DepositTypeTitle = x.DepositTypeTitle,
                CustomerRelationWithDepositPersian = x.CustomerRelationWithDepositPersian,
                CustomerRelationWithDepositEnglish = x.CustomerRelationWithDepositEnglish,
                DepositState = x.DepositState,
                CurrencyName = x.CurrencyName,
                WithdrawRight = x.WithdrawRight,
                CurrencySwiftCode = x.CurrencySwiftCode,
                BranchCode = x.BranchCode,
                DepositIban = x.DepositIban,
                Portion = x.Portion,
                TransactionCode = x.TransactionCode
            }).ToList();

            return depositInfo == null ? null : new ResultData { DepositInfo = depositInfo };
        }
    }

    public class DepositInfo
    {
        public string DepositNumber { get; set; }
        public string MainCustomerNumber { get; set; }
        public string DepositTitle { get; set; }
        public string DepositTypeNumber { get; set; }
        public string DepositTypeTitle { get; set; }
        public string CustomerRelationWithDepositPersian { get; set; }
        public string CustomerRelationWithDepositEnglish { get; set; }
        public string DepositState { get; set; }
        public string CurrencyName { get; set; }
        public string WithdrawRight { get; set; }
        public string CurrencySwiftCode { get; set; }
        public string BranchCode { get; set; }
        public string DepositIban { get; set; }
        public string Portion { get; set; }
        public string TransactionCode { get; set; }
    }
}
