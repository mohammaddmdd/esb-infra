using System.Collections.Generic;
using System.Xml.Serialization;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.IranNara.PrepareChequeInfoPrint
{
    [XmlRoot(ElementName = "com.fanap.business.deposit.valueobjects.cheque.sayad.print.AccountOwner")]
    public class AccountOwner
    {
        [XmlElement(ElementName = "firstName")]
        public string FirstName { get; set; }      
        [XmlElement(ElementName = "lastName")]
        public string LastName { get; set; }
        [XmlElement(ElementName = "name")]
        public string Name { get; set; }
        [XmlElement(ElementName = "nationalCode")]
        public string NationalCode { get; set; }
        [XmlElement(ElementName = "isMainCustomer")]
        public bool IsMainCustomer { get; set; }      
    }

    [XmlRoot(ElementName = "accountOwners")]
    public class AccountOwners
    {
        [XmlElement(ElementName = "com.fanap.business.deposit.valueobjects.cheque.sayad.print.AccountOwner")]
        public List<AccountOwner> AccountOwner { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.deposit.valueobjects.cheque.sayad.print.ChequeSheet")]
    public class ChequeSheet
    {
        [XmlElement(ElementName = "sayadSerial")]
        public string SayadSerial { get; set; }
    }

    [XmlRoot(ElementName = "chequeSheets")]
    public class ChequeSheets
    {
        [XmlElement(ElementName = "com.fanap.business.deposit.valueobjects.cheque.sayad.print.ChequeSheet")]
        public List<ChequeSheet> ChequeSheet { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.deposit.valueobjects.cheque.sayad.print.ChequeBookInfo")]
    public class ChequeBookInfo
    {
        [XmlElement(ElementName = "requestBranchName")]
        public string RequestBranchName { get; set; }

        [XmlElement(ElementName = "requestBranchCode")]
        public string RequestBranchCode { get; set; }

        [XmlElement(ElementName = "transfereeBranchName")]
        public string TransfereeBranchName { get; set; }

        [XmlElement(ElementName = "transfereeBranchCode")]
        public string TransfereeBranchCode { get; set; }

        [XmlElement(ElementName = "requestCode")]
        public string RequestCode { get; set; }
        [XmlElement(ElementName = "requestDate")]
        public string RequestDate { get; set; }
        [XmlElement(ElementName = "customerBranchName")]
        public string CustomerBranchName { get; set; }
        [XmlElement(ElementName = "customerBranchCode")]
        public string CustomerBranchCode { get; set; }
        [XmlElement(ElementName = "customerBranchAddress")]
        public string CustomerBranchAddress { get; set; }
        [XmlElement(ElementName = "chequeBookType")]
        public string ChequeBookType { get; set; }
        [XmlElement(ElementName = "sheetCount")]
        public string SheetCount { get; set; }        
        private string _CustomerType;
        [XmlElement(ElementName = "customerType")]
        public int CustomerType { get; set; }

        [XmlElement(ElementName = "depositNumber")]
        public string DepositNumber { get; set; }
        [XmlElement(ElementName = "iban")]
        public string Iban { get; set; }
        [XmlElement(ElementName = "accountOwners")]
        public AccountOwners AccountOwners { get; set; }
        [XmlElement(ElementName = "chequeSheets")]
        public ChequeSheets ChequeSheets { get; set; }
        [XmlElement(ElementName = "QRString")]
        public string QRString { get; set; }

        private string GetCoustomerType(string status)
        {
            switch (status.ToSafeInt())
            {
                case 1: return "حقیقی ایرانی";
                case 2: return "حقیقی اتباع";
                case 3: return "حقوقی ایرانی";
                case 4: return "حقوقی اتباع";
                default: return "";
            }
        }
    }

    [XmlRoot(ElementName = "chequeBookInfoList")]
    public class ChequeBookInfoList
    {
        [XmlElement(ElementName = "com.fanap.business.deposit.valueobjects.cheque.sayad.print.ChequeBookInfo")]
        public List<ChequeBookInfo> ChequeBookInfo { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.deposit.valueobjects.cheque.sayad.print.ChequeBooksPrintInfoVO")]
    public class ResponseModel
    {
        [XmlElement(ElementName = "chequeBookInfoList")]
        public ChequeBookInfoList ChequeBookInfoList { get; set; }
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
        [XmlElement(ElementName = "transactionCode")]
        public string TransactionCode { get; set; }
        [XmlElement(ElementName = "otherValues")]
        public string OtherValues { get; set; }
        [XmlElement(ElementName = "errorMessage")]
        public string ErrorMessage { get; set; }
        [XmlElement(ElementName = "responseTimeMillis")]
        public string ResponseTimeMillis { get; set; }
        [XmlElement(ElementName = "requestDateTime")]
        public string RequestDateTime { get; set; }
        [XmlElement(ElementName = "responseDateTime")]
        public string ResponseDateTime { get; set; }
    }
}
