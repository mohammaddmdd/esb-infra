namespace Mediator.In.Core.TransferPodToPasargad.End.Models
{
    public class ResultPodTransfer
    {

        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }

        public ResultDataModelPodTransfer ResultData { get; set; }

    }
    public class ResultDataModelPodTransfer
    {
        //public ResultTransferTransaction TransferTransaction { get; set; }

        public string ReferenceNumber { get; set; }

        //public int Count { get; set; }

        //public string Ott { get; set; }

    }

    //public class ResultTransferTransaction
    //{
    //    public long? Id { get; set; }

    //    public decimal? Amount { get; set; }

    //    public string RequestDate { get; set; }

    //    public ResultCustomerProfile CustomerProfile { get; set; }

    //    public string TransferDate { get; set; }

    //    public string Status { get; set; }

    //    public ResultCurrency Currency { get; set; }

    //    public string ToolCode { get; set; }

    //    public string ToolId { get; set; }

    //    public ResultDestUser DestUser { get; set; }

    //    public ResultWallet Wallet { get; set; }

    //    public string Description { get; set; }

    //    public string TransactionId { get; set; }

    //    public string Type { get; set; }

    //    public string CancelDate { get; set; }

    //    public ResultDetailType DetailType { get; set; }

    //    public ResultIssuer Issuer { get; set; }

    //    public ResultCustomerAccount CustomerAccount { get; set; }

    //    //public ResultPolTransfer PolTransfer { get; set; }

    //    public string SrcToolId { get; set; }

    //    public string SrcToolCode { get; set; }

    //    //public string PaymentId { get; set; }


    //}

    //public class ResultCurrency
    //{
    //    public string Name { get; set; }

    //    public string Code { get; set; }
    //}

    //public class ResultDestUser
    //{
    //    public long? Id { get; set; }

    //    public string Name { get; set; }

    //    public string SsoId { get; set; }

    //    public long? SsoIssuerCode { get; set; }

    //    public string ProfileImage { get; set; }
    //}

    //public class ResultWallet
    //{
    //    public string Code { get; set; }

    //    public string Name { get; set; }
    //}

    //public class ResultDetailType
    //{
    //    public long? Id { get; set; }

    //    public string Name { get; set; }

    //    public string Code { get; set; }

    //}

    //public class ResultIssuer
    //{
    //    public long? Id { get; set; }

    //    public string Name { get; set; }

    //    public string SsoId { get; set; }

    //    public long? SsoIssuerCode { get; set; }

    //}

    //public class ResultPolTransfer
    //{
    //    public long? Id { get; set; }

    //    public string Status { get; set; }

    //    public string SrcToolCode { get; set; }

    //    public string SrcToolId { get; set; }

    //    public string ReferenceId { get; set; }

    //    public string SendingDate { get; set; }

    //    public string DoneDate { get; set; }

    //    public string TransactionId { get; set; }

    //}

    //public class ResultCustomerAccount
    //{
    //    public string AccountNumber { get; set; }

    //    public string DepositAccountNumber { get; set; }

    //    public string DepositAccountNumberName { get; set; }

    //    public string Name { get; set; }

    //    public decimal? Amount { get; set; }

    //    public decimal? WithdrawableAmount { get; set; }

    //    public string Sheba { get; set; }

    //    public bool? Blocked { get; set; }

    //    public bool? Cartable { get; set; }

    //}

    //public class ResultCustomerProfile
    //{
    //    public string FirstName { get; set; }

    //    public string LastName { get; set; }

    //    public string NickName { get; set; }

    //    public string JoinDate { get; set; }

    //    public long? UserId { get; set; }

    //    public string UserName { get; set; }

    //    public string SsoId { get; set; }

    //    public bool? RegisteredInSayyah { get; set; }

    //}
}
