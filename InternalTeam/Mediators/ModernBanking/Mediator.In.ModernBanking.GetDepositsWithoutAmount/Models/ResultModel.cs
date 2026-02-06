using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.ModernBanking.GetDepositsWithoutAmount.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }
        
        public static string Set(bool isSuccess, string message, int rsCode, List<ResponseModel> responseModel = null)
        {
            return new ResultModel
            {
                IsSuccess = isSuccess,
                Message = message,
                RsCode = rsCode,
                ResultData = isSuccess? ResultData.Set(responseModel):null
            }.ToJson();
        }
    }

    public class ResultData
    {
        public List<ResultDataModel> Result { get; set; }
        public static ResultData Set(List<ResponseModel> responseModel)
        {
            return new ResultData{ Result = ResultDataModel.Set(responseModel)};
        }
    }
    public class ResultDataModel
    {
        public string IsSatchel { get; set; }
        public string IsIdle { get; set; }
        public string IsUnclaimed { get; set; }
        public string IsSatchelActive { get; set; }
        public string Iban { get; set; }
        public string DepositNumber { get; set; }
        public string BranchName { get; set; }
        public string MainWithdrawTool { get; set; }
        public List<CustomersRelation>  CustomersRelation { get; set; }
        public string HaveWithdrawAccess { get; set; }
        public string UserHaveWithdrawAccess { get; set; }
        public string Kind { get; set; }
        public string DepositName { get; set; }
        public string WithdrawPossibility { get; set; }
        public string IsOuterDeposit { get; set; }
        public DepositType DepositType { get; set; }
        public string DepositOpeningDate { get; set; }
        public string DepositOpeningDateObject { get; set; }
        public string DepositExpireDate { get; set; }
        public string DepositExpireDateObject { get; set; }
        public string DepositInterestDay { get; set; }
        public string DepositInterestRate { get; set; }
        public List<string> DepositSupporterList { get; set; }
        public string BranchCode { get; set; }
        public string SerialNumber { get; set; }
        public string MainCustomerNumber { get; set; }
        public string DepositIsReal { get; set; }
        public string DepositInterestNumber { get; set; }

        public static List<ResultDataModel> Set(List<ResponseModel> responseModel)
        {
            return responseModel?.Select(x => new ResultDataModel
            {
                IsSatchel = x.IsSatchel.ToString(),
                IsIdle = x.IsIdle.ToString(),
                IsUnclaimed = x.IsUnclaimed.ToString(),
                IsSatchelActive = x.IsSatchelActive.ToString(),
                Iban = x.ShebaNumber,
                DepositNumber = x.DepositNumber,
                BranchName = x.BranchName,
                MainWithdrawTool = x.MainWithdrawTool.ToString(),
                CustomersRelation = x.CustomersRelation?.Select(y=> new Models.CustomersRelation
                {
                    CustomerName = y.CustomerName,
                    CustomerNumber = y.CustomerNumber,
                    Relation = y.Relation.ToString(),
                    RelationTitle = y.RelationTitle
                }).ToList(),
                HaveWithdrawAccess = x.HaveWithdrawAccess.ToString(),
                UserHaveWithdrawAccess = x.UserHaveWithdrawAccess.ToString(),
                Kind = x.Kind.ToString(),
                DepositName = x.DepositName,
                WithdrawPossibility = x.WithdrawPossibility.ToString(),
                IsOuterDeposit = x.IsOuterDeposit.ToString(),
                DepositType = new DepositType
                {
                    DepositRight = x.DepositType.DepositRight.ToString(),
                    DepositTypeKind = x.DepositType.DepositTypeKind.ToString(),
                    Number = x.DepositType.Number,
                    Title = x.DepositType.Title,
                    WithdrawRight = x.DepositType.WithdrawRight.ToString()
                },
                DepositOpeningDate = x.DepositOpeningDate,
                DepositOpeningDateObject = x.DepositOpeningDateObject,
                DepositExpireDate = x.DepositExpireDate,
                DepositExpireDateObject = x.DepositExpireDateObject,
                DepositInterestDay = x.DepositInterestDay,
                DepositInterestRate = x.DepositInterestRate,
                DepositSupporterList = x.DepositSupporterList,
                BranchCode = x.BranchCode,
                SerialNumber =x.SerialNumber,
                MainCustomerNumber = x.MainCustomerNumber,
                DepositIsReal = x.DepositIsReal.ToString(),
                DepositInterestNumber = x.DepositInterestNumber
            }).ToList();
        }
    }

    public class CustomersRelation
    {
        public string CustomerName { get; set; }
        public string CustomerNumber { get; set; }
        public string RelationTitle { get; set; }
        public string Relation { get; set; }
    }
    public class DepositType
    {
        public string Number { get; set; }
        public string Title { get; set; }
        public string DepositTypeKind { get; set; }
        public string WithdrawRight { get; set; }
        public string DepositRight { get; set; }
    }
}


