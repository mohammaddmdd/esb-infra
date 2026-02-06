using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.In.Core.GetAccountInfolight.Models
{
    [XmlRoot(ElementName = "accountType")]
    public class AccountTypeVOs
    {
        [XmlElement(ElementName = "treeRoot")]
        public string TreeRoot { get; set; }
        [XmlElement(ElementName = "description")]
        public string Description { get; set; }
        [XmlElement(ElementName = "code")]
        public string Code { get; set; }
        [XmlElement(ElementName = "name")]
        public string Name { get; set; }
    }

    [XmlRoot(ElementName = "accountStatus")]
    public class AccountStatusVO
    {
        [XmlElement(ElementName = "name")]
        public string Name { get; set; }
        [XmlElement(ElementName = "description")]
        public string Description { get; set; }
        [XmlElement(ElementName = "code")]
        public string Code { get; set; }
    }

    [XmlRoot(ElementName = "accountOwnershipType")]
    public class AccountOwnershipTypeVO
    {
        [XmlElement(ElementName = "name")]
        public string Name { get; set; }
        [XmlElement(ElementName = "description")]
        public string Description { get; set; }
        [XmlElement(ElementName = "code")]
        public string Code { get; set; }
    }

    [XmlRoot(ElementName = "accountCustomerTypeVO")]
    public class AccountCustomerTypeVO
    {
        [XmlElement(ElementName = "name")]
        public string Name { get; set; }
        [XmlElement(ElementName = "description")]
        public string Description { get; set; }
        [XmlElement(ElementName = "code")]
        public string Code { get; set; }
    }
    [XmlRoot(ElementName = "com.fanap.business.customer.valueobjects.SearchEsbRealCustomerVO")]
    public class SearchEsbRealCustomerVO : CustomerVO
    {
        [XmlElement(ElementName = "firstName")]
        public string FirstName { get; set; }

        [XmlElement(ElementName = "lastName")]
        public string LastName { get; set; }

        [XmlElement(ElementName = "nationalCode")]
        public string NationalCode { get; set; }
        [XmlElement(ElementName = "isSecondary")]
        public string IsSecondary { get; set; }
        [XmlElement(ElementName = "liveStatus")]
        public string LiveStatus { get; set; }

    }

    [XmlRoot(ElementName = "com.fanap.business.customer.valueobjects.SearchEsbLegalCustomerVO")]
    public class SearchEsbLegalCustomerVO : CustomerVO
    {

        [XmlElement(ElementName = "nationalId")]
        public string NationalId { get; set; }

        [XmlElement(ElementName = "name")]
        public string Name { get; set; }

        [XmlElement(ElementName = "activityStatusCode")]
        public string ActivityStatusCode { get; set; }

        [XmlElement(ElementName = "activityStatusName")]
        public string ActivityStatusName { get; set; }

        [XmlElement(ElementName = "checkActivityStatus")]
        public string CheckActivityStatus { get; set; }

    }

    [XmlRoot(ElementName = "customerList")]
    public class CustomerList
    {

        [XmlElement(ElementName = "com.fanap.business.customer.valueobjects.SearchEsbLegalCustomerVO")]
        public List<SearchEsbLegalCustomerVO> SearchEsbLegalCustomerVO { get; set; }

        [XmlElement(ElementName = "com.fanap.business.customer.valueobjects.SearchEsbRealCustomerVO")]
        public List<SearchEsbRealCustomerVO> SearchEsbRealCustomerVO { get; set; }
    }
    [XmlRoot(ElementName = "AccountHaveSupportType")]
    public class AccountHaveSupportType
    {
        [XmlElement(ElementName = "name")]
        public string Name { get; set; }
        [XmlElement(ElementName = "description")]
        public string Description { get; set; }
        [XmlElement(ElementName = "code")]
        public string Code { get; set; }
    }
   
    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.CustomerPortionVO")]
    public class CustomerPortionVO
    {
        [XmlElement(ElementName = "customerNumber")]
        public string CustomerNumber { get; set; }

        [XmlElement(ElementName = "portion")]
        public string Portion { get; set; }
    }
    [XmlRoot(ElementName = "customerPortionVOList")]
    public class CustomerPortionVOList
    {
        [XmlElement(ElementName = "com.fanap.business.deposit.service.valueobjects.CustomerPortionVO")]
        public List<CustomerPortionVO> CustomerPortionVOs { get; set; }
    }
    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.AccountVO")]
    public class ResponseModel : GeneralVO
    {
        [XmlElement(ElementName = "accNum")]
        public string AccNum { get; set; }

        [XmlElement(ElementName = "accTitle")]
        public string AccTitle { get; set; }

        [XmlElement(ElementName = "isRial")]
        public string IsRial { get; set; }

        [XmlElement(ElementName = "IsReal")]
        public string IsReal { get; set; }

        [XmlElement(ElementName = "iban")]
        public string Iban { get; set; }

        [XmlElement(ElementName = "accountType")]
        public AccountTypeVOs AccountType { get; set; }

        [XmlElement(ElementName = "createDate")]
        public string CreateDate { get; set; }

        [XmlElement(ElementName = "lastChangeDate")]
        public string LastChangeDate { get; set; }

        [XmlElement(ElementName = "accountStatus")]
        public AccountStatusVO AccountStatus { get; set; }

        [XmlElement(ElementName = "actualAmount")]
        public string ActualAmount { get; set; }

        [XmlElement(ElementName = "availableAmount")]
        public string AvailableAmount { get; set; }
        [XmlElement(ElementName = "availableAmountForBlock")]
        public string AvailableAmountForBlock { get; set; }

        [XmlElement(ElementName = "besAmount")]
        public string BesAmount { get; set; }

        [XmlElement(ElementName = "bedAmount")]
        public string BedAmount { get; set; }

        [XmlElement(ElementName = "blockAmount")]
        public string BlockAmount { get; set; }

        [XmlElement(ElementName = "blockDate")]
        public string BlockDate { get; set; }

        [XmlElement(ElementName = "accountOwnershipType")]
        public AccountOwnershipTypeVO AccountOwnershipType { get; set; }

        [XmlElement(ElementName = "createBranchCode")]
        public string CreateBranchCode { get; set; }

        [XmlElement(ElementName = "customerList")]
        public CustomerList CustomerList { get; set; }

        [XmlElement(ElementName = "AccountHaveSupportType")]
        public AccountHaveSupportType AccountHaveSupportType { get; set; }

        [XmlElement(ElementName = "customerPortionVOList")]
        public CustomerPortionVOList CustomerPortionVOList { get; set; }

        [XmlElement(ElementName = "accountCustomerTypeVO")]
        public AccountCustomerTypeVO AccountCustomerTypeVO { get; set; }

        [XmlElement(ElementName = "trusteeBranchCode")]
        public string TrusteeBranchCode { get; set; }
        [XmlElement(ElementName = "followCode")]
        public string FollowCode { get; set; }

    }
    public class CustomerVO
    {

        [XmlElement(ElementName = "cid")]
        public string Cid { get; set; }

        [XmlElement(ElementName = "customerType")]
        public string CustomerType { get; set; }


    }
}
