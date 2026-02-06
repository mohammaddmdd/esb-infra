using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.SearchChequeV2.Models
{
    public class ResultDataModel
    {
        public string Count { get; set; }
        public List<ChequesInfo> ChequesInfo { get; set; }
        public static ResultDataModel Set(ResponseModel responseModel)
        {
            return new ResultDataModel()
            {
                Count = responseModel.Count,
                ChequesInfo = responseModel.Cheques?.SharedChequeList?.Select(item => new ChequesInfo()
                {
                    CommitedDepositNumber = item?.CommittedDepositNumber,
                    ChequeNumber = item?.ChequeNumber,
                    SayadSerialNumber = item?.SayadSerialNumber,
                    Amount = item?.Amount,
                    Currency = new CurrencyResult() {Name = item?.Currency?.Name, SwiftCode= item?.Currency?.SwiftCode },
                    Date = item?.Date,
                    OwnerBank = new OwnerBankResult() { Name = item?.OwnerBank?.Name, Code = item?.OwnerBank?.Code },
                    OwnerBranch = new OwnerBranchResult() { Name = item?.OwnerBranch?.Name, Code = item?.OwnerBranch?.Code,SamCode = item?.OwnerBranch?.SamCode },
                    AcquireDepositNumber = item?.AcquireDepositNumber,
                    ChequeState = new ChequeStateResult() { Name = item?.ChequeState?.Value, Code = item?.ChequeState?.Code },
                    ChequeMediaType = new ChequeMediaTypeResult() { Name = item?.ChequeMediaType?.Value, Code = item?.ChequeMediaType?.Code },
                    ChequeType = new ChequeTypeResult() { Name = item?.ChequeType?.Value, Code = item?.ChequeType?.Code },
                    IsBlocked = item?.IsChequeBlocked.ToSafeBool(),
                    IsResolvedNegativeEffect = item?.IsResolveNegativeEffect.ToSafeBool()

                }).ToList()
            };
        }
    }

    public class ChequesInfo
    {
        public string CommitedDepositNumber { get; set; }
        public string ChequeNumber { get; set; }
        public string SayadSerialNumber { get; set; }
        public string Amount { get; set; }
        public CurrencyResult Currency { get; set; }
        public string Date { get; set; }
        public OwnerBankResult OwnerBank { get; set; }
        public OwnerBranchResult OwnerBranch { get; set; }
        public string AcquireDepositNumber { get; set; }
        public ChequeStateResult ChequeState { get; set; }
        public ChequeMediaTypeResult ChequeMediaType { get; set; }
        public ChequeTypeResult ChequeType { get; set; }
        public bool? IsBlocked { get; set; }
        public bool? IsResolvedNegativeEffect { get; set; }

    }

    public class CurrencyResult
    {
        public string SwiftCode { get; set; }
        public string Name { get; set; }
    }

    public class ChequeStateResult
    {
        public string Code { get; set; }
        public string Name { get; set; }

    }


    public class ChequeTypeResult
    {
        public string Code { get; set; }
        public string Name { get; set; }
    }

    public class ChequeMediaTypeResult
    {
        public string Code { get; set; }
        public string Name { get; set; }
    }

    public class OwnerBankResult
    {
        public string Code { get; set; }
        public string Name { get; set; }
    }

    public class OwnerBranchResult
    {
        public string Code { get; set; }
        public string SamCode { get; set; }
        public string Name { get; set; }
    }
}


