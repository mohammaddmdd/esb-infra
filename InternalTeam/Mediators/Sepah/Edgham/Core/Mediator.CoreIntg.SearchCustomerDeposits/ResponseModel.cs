using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace Mediator.CoreIntg.SearchCustomerDeposits
{
    public class SearchCustomerDepositsResult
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
        [Description("شماره حساب")]
        public string DepositNumber { get; set; }
        [Description("تاریخ سررسید")]
        public string DueDate { get; set; }
        [Description("مبلغ مسدود")]
        public long BlockedAmount { get; set; }
        [Description("شماره شبا")]
        public string IbanNumber { get; set; }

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
    public class SearchCustomerDepositVO : GeneralVO
    {
        public List<CustomerDepositInfos> customerDepositInfos { get; set; }
    }

    [XmlType(TypeName = "com.fanap.business.deposit.service.valueobjects.CustomerDepositInfoVO")]
    public class CustomerDepositInfos
    {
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
        public byte[] signature { get; set; }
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
