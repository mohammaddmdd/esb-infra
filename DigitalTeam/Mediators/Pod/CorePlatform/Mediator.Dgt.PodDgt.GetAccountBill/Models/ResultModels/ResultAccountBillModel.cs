using Mediator.Dgt.PodDgt.GetAccountBill.Helpers;
using Mediator.Dgt.PodDgt.GetAccountBill.Models.ResponseModels;
using Mediator.Dgt.PodDgt.GetAccountBill.Shared;
using Microsoft.Extensions.Logging;

namespace Mediator.Dgt.PodDgt.GetAccountBill.Models.ResultModels;

public class ResultAccountBill
{
    public string AccountName { get; set; }

    public string IssuanceDate { get; set; }

    public decimal? Amount { get; set; }

    public bool? Debtor { get; set; }

    public decimal? AfterTransactionAmount { get; set; }

    public string Description { get; set; }

    public long? DocumentId { get; set; }

    public string TransactionNumber { get; set; }

    public bool? Canceled { get; set; }

    public ResultCurrency Currency { get; set; }

    public string EntityType { get; set; }

    public long? EntityId { get; set; }

    public long? DocumentItemId { get; set; }

    public string ClientIp { get; set; }

    public string DepositNumber { get; set; }

    public string AccountNumber { get; set; }

    public bool? Special { get; set; }

    public bool? DepositRight { get; set; }

    public decimal? CurrentWithdrawableAmount { get; set; }

    public string BranchCode { get; set; }

    public bool? CompleteBlock { get; set; }

    public bool? PartialBlock { get; set; }

    public bool? WithdrawRight { get; set; }

    public string DepositTypeKind { get; set; }

    public ResultIssuerClient IssuerClient { get; set; }


    public static ResultAccountBill Create(ResponseAccountBillResult data, ILogger logger)
    {
        if (data == null)
            return null;

        return new ResultAccountBill
        {
            AccountName = data.AccountName,
            AfterTransactionAmount = data.AfterTxAmount,
            Amount = data.Amount,
            IssuanceDate = data.IssuanceDate.ToDateTime(logger, ConstVariables.ResultDateTimeFormat).ToPersianDate(),
            BranchCode = data.BranchCode,
            Canceled = data.Canceled,
            Currency = ResultCurrency.Create(data.Currency),
            CurrentWithdrawableAmount = data.CurrentWithdrawableAmount,
            Debtor = data.Debtor,
            DepositNumber = data.DepositNumber,
            DepositRight = data.DepositRight,
            Description = data.Description,
            DocumentItemId = data.DocItemId,
            DocumentId = data.DocumentId,
            EntityId = data.EntityId,
            EntityType = data.EntityType,
            TransactionNumber = data.TxNumber,
            AccountNumber = data.AccountNumber,
            ClientIp = data.ClientIp,
            CompleteBlock = data.CompleteBlock,
            DepositTypeKind = data.DepositTypeKind,
            PartialBlock = data.PartialBlock,
            Special = data.Special,
            WithdrawRight = data.WithdrawRight,
            IssuerClient = ResultIssuerClient.Create(data.IssuerClient)
        };
    }

}
