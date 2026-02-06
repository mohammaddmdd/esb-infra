using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;

namespace Mediator.In.Core.SearchLoanTypebyCustomerNumber.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<ResultData> ResultData { get; set; }
        public static string Set(bool isSuccess, string message, int rsCode, List<LoanTypeVO> responseModel = null)
        {
            return new ResultModel
            {
                IsSuccess = isSuccess,
                Message = message,
                RsCode = rsCode,
                ResultData = responseModel?.Select(x => new ResultData
                {
                    LoanTypeCode = x.Code,
                    PaymentMainDepositNumber = (x.ContractTypeDepositsVOs.ContractTypeDepositsVO != null && x.ContractTypeDepositsVOs.ContractTypeDepositsVO.Any()) ? x.ContractTypeDepositsVOs?.ContractTypeDepositsVO?.FirstOrDefault().PaymentMainDepositNumber : x.PaymentMainDepositNumber,
                    MainDepositNumber = (x.ContractTypeDepositsVOs.ContractTypeDepositsVO!= null && x.ContractTypeDepositsVOs.ContractTypeDepositsVO.Any()) ? x.ContractTypeDepositsVOs?.ContractTypeDepositsVO?.FirstOrDefault().MainDepositNumber : x.MainDepositNumber,
                    HasGrantDeposit = x.HasGrantDeposit,
                    MainBranchCode = (x.ContractTypeDepositsVOs.ContractTypeDepositsVO != null && x.ContractTypeDepositsVOs.ContractTypeDepositsVO.Any()) ? x.ContractTypeDepositsVOs?.ContractTypeDepositsVO?.FirstOrDefault().MainBranchCode : x.MainBranchCode,
                    PaymentMainBranchCode = (x.ContractTypeDepositsVOs.ContractTypeDepositsVO != null && x.ContractTypeDepositsVOs.ContractTypeDepositsVO.Any()) ? x.ContractTypeDepositsVOs?.ContractTypeDepositsVO?.FirstOrDefault().PaymentMainBranchCode : x.PaymentMainBranchCode,
                    Description = x.Description,
                    ContractTypeDeposit = x?.ContractTypeDepositsVOs?.ContractTypeDepositsVO?.Select(s => new ContractTypeDepositsVO()
                    {
                        ContractTypeCode = s.ContractTypeCode,
                        ContractTypeName = s.ContractTypeName,
                        ContractTypeNumber = s.ContractTypeNumber,
                        MainBranchCode = s.MainBranchCode,
                        MainDepositNumber = s.MainDepositNumber,
                        PaymentMainBranchCode = s.PaymentMainBranchCode,
                        PaymentMainDepositNumber = s.PaymentMainDepositNumber
                    }).ToList(),
                    GrantCondition = x?.GrantConditionVOS?.GrantConditionVO?.Select(item => new GrantCondition
                    {
                        MinimumContractAmount = item.MinimumAmount,
                        MaximumContractAmount = item.MaximumAmount,
                        MinimumContractDuration = item.MinimumContractDuration,
                        MaximumContractDuration = item.MaximumContractDuration,
                        NeededAssurancePercent = item.NeededAssurancePercent,
                        EconomicalSection = item.EconomicalSection,
                        Title = item.Title,
                        GrantType = item.GrantType,
                        PaymentType = item.PaymentType,
                        ConfirmTypes = item.ConfirmTypes?.KeyValueDTO?.Select(c => new ConfirmTypesResult
                        {
                            Key = c.Key,
                            Value = c.Value
                        }).ToList(),
                        AssuranceTypes = item.AssuranceType?.KeyValueDTO?.Select(c => new AssuranceTypeResult
                        {
                            Key = c.Key,
                            Value = c.Value
                        }).ToList()
                    }).ToList()
                }).ToList()
            }.ToJson();
        }
    }
    public class ResultData
    {
        public string LoanTypeCode { get; set; }
        public string PaymentMainDepositNumber { get; set; }
        public string MainDepositNumber { get; set; }
        public bool HasGrantDeposit { get; set; }
        public string Description { get; set; }
        public string MainBranchCode { get; set; }
        public string PaymentMainBranchCode { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<ContractTypeDepositsVO> ContractTypeDeposit { get; set; }

        public List<GrantCondition> GrantCondition { get; set; }
    }
    public class GrantCondition
    {
        public string MinimumContractAmount { get; set; }
        public string MaximumContractAmount { get; set; }
        public string MinimumContractDuration { get; set; }
        public string MaximumContractDuration { get; set; }
        public string NeededAssurancePercent { get; set; }
        public string EconomicalSection { get; set; }
        public string Title { get; set; }
        public string GrantType { get; set; }
        public string PaymentType { get; set; }
        public List<ConfirmTypesResult> ConfirmTypes { get; set; }
        public List<AssuranceTypeResult> AssuranceTypes { get; set; }
    }
    public class ConfirmTypesResult
    {
        public string Key { get; set; }
        public string Value { get; set; }
    }
    public class AssuranceTypeResult
    {
        public string Key { get; set; }
        public string Value { get; set; }
    }
}
