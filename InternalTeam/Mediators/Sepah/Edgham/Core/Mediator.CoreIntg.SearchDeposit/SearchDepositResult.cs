using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.ComponentModel;
using System.Xml.Serialization;

namespace Mediator.CoreIntg.SearchDeposit
{
    public class SearchDepositResult
    {
        [Description("مشخصات")]
        public List<DepositOwnerInfo> DepositOwnerInfos { get; set; }
        [Description("شرایط برداشت")]
        public string WithdrawConditions { get; set; }
        [Description("وضعیت سپرده")]
        public long DepositStatus { get; set; }
        [Description("نام محصول سپرده")]
        public string DepositTypeTitle { get; set; }
        [Description("مانده سپرده")]
        public long DepositBalance { get; set; }
        [Description("مانده قابل برداشت")]
        public long DepositAvailableBalance { get; set; }
        [Description("کد وضعیت عملیات")]
        public int RsCode { get; set; }
        [Description("شماره سپرده")]
        public string DepositNumber { get; set; }
        [Description("شماره IBAN")]
        public string DepositIBAN { get; set; }

    }

    public class DepositOwnerInfo
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FatherName { get; set; }
        public string NationalCode { get; set; }
        public string PhoneNumber { get; set; }
        public string MobileNumber { get; set; }

    }

    [XmlType(TypeName = "com.fanap.business.deposit.service.valueobjects.CustomerDepositReturnVO")]
    public class SearchDepositVO : GeneralVO
    {
        public List<CustomerDepositInfos> customerDepositInfos { get; set; }
    }

    [XmlType(TypeName = "com.fanap.business.deposit.service.valueobjects.CustomerDepositInfoVO")]
    public class CustomerDepositInfos
    {
        public string UID { get; set; }
        public string depositBalance { get; set; }
        public string depositStatus { get; set; }
        public string depositAvailableBalance { get; set; }
        public string withdrawConditions { get; set; }
        public string depositTypeTitle { get; set; }
        public string depositNumber { get; set; }
        public string depositIBAN { get; set; }

        public List<CustomerDepositInfoVO> depositOwnerInfos { get; set; }
        public List<DepositCustomerSignaturesInfoVO> depositCustomerSignatures { get; set; }

    }

    [XmlType(TypeName = "com.fanap.business.deposit.service.valueobjects.DepositCustomerSignatureVO")]
    public class DepositCustomerSignaturesInfoVO
    {
        public List<SignatureItemInfoVO> signatures { get; set; }
        public string firstName { get; set; }
        public string lastName { get; set; }
        public string nationalCode { get; set; }
    }

    [XmlType(TypeName = "com.fanap.business.deposit.service.valueobjects.CustomerSignatureVO")]
    public class SignatureItemInfoVO
    {
        public string signature { get; set; }
    }

    [XmlType(TypeName = "com.fanap.business.deposit.service.valueobjects.DepositOwnerInfoVO")]
    public class CustomerDepositInfoVO
    {
        public string firstName { get; set; }
        public string lastName { get; set; }
        public string fatherName { get; set; }
        public string nationalCode { get; set; }
        public string phoneNumber { get; set; }
        public string mobileNumber { get; set; }
    }
}