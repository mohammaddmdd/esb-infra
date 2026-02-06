
namespace Core.Paya.Shared.EsbModels
{
    public class IssueDocument
    {
        public int TransactionKind { get; set; }
        public string SourceAccount { get; set; }
        public long? SourceAmount { get; set; }
        public string BranchCode { get; set; }
        public string SourceComment { get; set; }
        public string DocumentItemType { get; set; }
        public string PersonnelCode { get; set; }
        public string DocumentItemTypeName { get; set; }
        public List<Creditor> Creditors { get; set; }
        public string TitleComment { get; set; }
        public string TransactionId { get; set; }
        public string BillId { get; set; }
        public string PayId { get; set; }
        public string CreditorCommand { get; set; }
        public string CreditorComment { get; set; }
        public string DebtorCommand { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string CurrentBranch { get; set; }
        public string Client { get; set; }
        public string TransferBillNumber { get; set; }
        public string DocumentTitle { get; set; }
        public List<DocumentItem> DocumentItem { get; set; }
        public string TerminalCode { get; set; }
        public string TransactionChannel { get; set; }
        public List<Detail> UserMetaData { get; set; }
        public bool? FromCMS { get; set; }
        public string DocumentTemplateCode { get; set; }
        public bool ShowDocumentNumber { get; set; }
        public bool DeactiveBillNumStarPrefix { get; set; }
        public string DocumentExtraInfoIgnoreSayahBizCheck { get; set; }
        public string TransactionType { get; set; }
        public string BusinessCode { get; set; }
        public static IssueDocument Create(object data)
        {
            if (data is null)
                return null;
            //return new IssueDocument
            //{
            //    TransactionId = "C5163-E1271771ea8c14108af06be6c9419490f-20220911090307051-3297",
            //    TransferBillNumber = "",
            //    DocumentTitle = "شرح سند حسابداری1",
            //    DocumentItem = new List<DocumentItem>() {
            //        new DocumentItem()  {
            //            IsDeptor = true,
            //            Personnelcode = "10",
            //            AccountNumber = "201.40.10068.1",
            //            DocumentItemType = "DEPOSIT",
            //            BranchCode = "",
            //            Amount = 2000,
            //            Comment = "debtor1"
            //        },
            //   new DocumentItem()  {
            //        IsDeptor = true,
            //        AccountNumber = "875",
            //        DocumentItemType = "TOPIC",
            //        BranchCode = "100",
            //        Amount = 3000,
            //        Comment = "creditor1 "
            //    },
            //   new DocumentItem()  {
            //        IsDeptor = true,
            //        Personnelcode = "20",
            //        DocumentItemType = "VIRTUALBOX",
            //        BranchCode = "100",
            //        Amount = 1000,
            //        Comment = "debtor2"
            //    },
            //   new DocumentItem()  {
            //        IsDeptor = false,
            //        AccountNumber = "1-100-02-IRR-4",
            //        DocumentItemType = "ACCOUNT",
            //        BranchCode = "",
            //        Amount = 3000,
            //        Comment = "creditor1 "
            //    },
            //    new DocumentItem()  {
            //        IsDeptor = false,
            //        Personnelcode = "123987",
            //        DocumentItemType = "VIRTUALBOX",
            //        BranchCode = "100",
            //        Amount = 3000,
            //        Comment = "creditor2",
            //        SystemMetaData = new List<Detail>() {
            //  new Detail()  {
            //        Key = "age",
            //        Value = "14"
            //    },
            //   new Detail() {
            //        Key = "color",
            //        Value = "Blue"
            //    }
            //        },

            //} }
            //};
            return new IssueDocument
            {
                /*BillId =data.,
                BranchCode =data.,
                BusinessCode =data.,
                Client =data.,
                CreditorCommand =data.,
                CreditorComment =data.,
                Creditors =data.,
                CurrentBranch =data.,
                DeactiveBillNumStarPrefix =data.,
                DebtorCommand =data.,
                DocumentExtraInfoIgnoreSayahBizCheck =data.,
                DocumentItem =data.,
                DocumentItemType =data.,
                DocumentItemTypeName =data.,
                DocumentTemplateCode =data.,
                DocumentTitle =data.,
                FromCMS =data.,
                Password =data.,data.,
                PayId =data.,
                PersonnelCode =data.,
                ShowDocumentNumber =data.,
                SourceAccount =data.,
                SourceAmount =data.,
                SourceComment =data.,
                TerminalCode =data.,
                TitleComment =data.,
                TransactionChannel =data.,
                TransactionId =data.,
                TransactionKind =data.,
                TransactionType =data.,
                TransferBillNumber =data.,
                UserMetaData =data.,
                UserName =*/
            };
        }
    }
    public class Detail
    {
        public string Key { get; set; }
        public string Value { get; set; }
    }
    public class Creditor
    {
        public readonly string IsDebtor = "false";
        public string DestinationAccount { get; set; }
        public long DestinationAmount { get; set; }
        public string DestinationComment { get; set; }
        public string DestinationSerialNumber { get; set; }
        public string DocumentItemType { get; set; }
        public string DocumentItemTypeName { get; set; }
        public string BranchCode { get; set; }
        public string PersonnelCode { get; set; }
    }

    public class DocumentItem
    {
        public bool IsDeptor { get; set; }
        public string AccountNumber { get; set; }
        public string DocumentItemType { get; set; }
        public string BranchCode { get; set; }
        public long Amount { get; set; }
        public string Comment { get; set; }
        public string PersonnelCode { get; set; }
        public string BillNumber { get; set; }
        public string ItemSOC { get; set; }
        public string IsoCode { get; set; }
        public string SecondaryBillSerialNumber { get; set; }
        public string TransactionFirstName { get; set; }
        public string TransactionLastName { get; set; }
        public string SrcDepositNumber { get; set; }
        public string DestDepositNumber { get; set; }
        public string SideName { get; set; }
        public string SequenceCounter { get; set; }
        public string RRN { get; set; }
        public string AcquireBankId { get; set; }
        public string AcquireBankCode { get; set; }
        public string AcquireBankName { get; set; }
        public string GateType { get; set; }
        public List<Detail> ItemUserMetaData { get; set; }
        public List<Detail> SystemMetaData { get; set; }
    }
}
