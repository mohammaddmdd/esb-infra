using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;
using System.Xml.Serialization;

//List<ErrorMessage>





namespace Mediator.BracnhGateWebService.InquiryAccountInfo
{
    [XmlRoot]
    [XmlType("com.fanap.business.deposit.service.valueobjects.AccountVO")]
    public class ResponseObject
    {
        public long accNum { get; set; }
        public string iban { get; set; }
        public AccountType accountType { get; set; }
        public string createDate { get; set; }
        public AccountStatus accountStatus { get; set; }
        public string lastChangeDate { get; set; }
        public long actualAmount { get; set; }
        public long availableAmount { get; set; }
        public long besAmount { get; set; }
        public long bedAmount { get; set; }
        public long blockAmount { get; set; }
        public string blockDate { get; set; }
        public int stampCount { get; set; }
        public int signCount { get; set; }
        public string signDescription { get; set; }
        public AccountOwnershipType accountOwnershipType { get; set; }
        public int createBranchCode { get; set; }
        public RightOfWithdrawalType RightOfWithdrawalType { get; set; }
        public AccountHaveSupportType AccountHaveSupportType { get; set; }
        public List<Customer> customerList { get; set; }
        public List<ErrorMessageList> errorMessageList { get; set; }
    }
    public class ErrorMessageList
    {
        public string description { get; set; }
        public string ErrorCode { get; set; }
    }

    public class AccountType
    {
        public string description { get; set; }
        public int code { get; set; }
    }

    public class BaseCoreClass
    {
        public string description { get; set; }
        public string name { get; set; }
        public int code { get; set; }
    }


    public class AccountStatus : BaseCoreClass { }
    public class GenderType : BaseCoreClass { }
    public class AccountOwnershipType : BaseCoreClass { }

    public class RightOfWithdrawalType : BaseCoreClass { }
    public class AccountHaveSupportType : BaseCoreClass { }
    public class CustomerType : BaseCoreClass { }

    public class ValidateCustomer : BaseCoreClass { }

    public class ApproverType : BaseCoreClass { }

    public class EmailType : BaseCoreClass { }

    public class TelephoneType : BaseCoreClass { }

    public class MailBoxType : BaseCoreClass { }
    public class DeathStatus : BaseCoreClass { }
    public class DegreeType : BaseCoreClass { }
    public class MarriageType : BaseCoreClass { }
    public class IdentificationDocumentType : BaseCoreClass { }
    public class CompanyType : BaseCoreClass { }
    public class OwnershipType : BaseCoreClass { }
    public class CompanyActivityType : BaseCoreClass { }



    public class Customer
    {
        public long id { get; set; }
        public long cId { get; set; }
        public CustomerType customerType { get; set; }
        public ValidateCustomer validateCustomer { get; set; }
        public ApproverType approverType { get; set; }
        public string approverDate { get; set; }
        public long shahab { get; set; }
        public string customerImage { get; set; }
        public List<Address> addressList { get; set; }
        public List<Email> emailList { get; set; }
        public List<MailBox> mailboxList { get; set; }
        public List<Telephone> telephoneList { get; set; }
        public List<ErrorMessageList> errorMessageList { get; set; }

        public Customer()
        {

        }

        public Customer(long id, long cId, CustomerType customerType, ValidateCustomer validateCustomer, ApproverType approverType, string approverDate, long shahab, string customerImage, List<Address> addressList, List<Email> emailList, List<MailBox> mailboxList, List<Telephone> telephoneList, List<ErrorMessageList> errorMessageList)
        {
            this.addressList = new List<Address>();
            this.emailList = new List<Email>();
            this.mailboxList = new List<MailBox>();
            this.telephoneList = new List<Telephone>();
            this.errorMessageList = new List<ErrorMessageList>();


            this.id = id;
            this.cId = cId;
            this.customerType = customerType;
            this.validateCustomer = validateCustomer;
            this.approverType = approverType;
            this.approverDate = approverDate;
            this.shahab = shahab;
            this.customerImage = customerImage;
            this.addressList = addressList;
            this.emailList = emailList;
            this.mailboxList = mailboxList;
            this.telephoneList = telephoneList;
            this.errorMessageList = errorMessageList;
        }
    }


    public class RealCustomer : Customer
    {
        public GenderType genderType { get; set; }
        public long nationalCode { get; set; }
        public string firstname { get; set; }
        public string lastname { get; set; }
        public string fathername { get; set; }
        public string seriNumber { get; set; }
        public long serialNumber { get; set; }
        public long identificationNumber { get; set; }
        public string birthDate { get; set; }
        public long birthCityCode { get; set; }
        public string birthCityName { get; set; }
        public int birthCountryCode { get; set; }
        public DeathStatus deathStatus { get; set; }
        public int nationCodeExpireDate { get; set; }
        public string passportNumber { get; set; }
        public DegreeType degreeType { get; set; }
        public int degreeFieldCode { get; set; }
        public string degreeFieldName { get; set; }
        public int jobCode { get; set; }
        public string jobName { get; set; }
        public MarriageType marriageType { get; set; }
        public int marriageDate { get; set; }
        public BigInteger bookNumber { get; set; }
        public string bookRow { get; set; }
        public string officeCode { get; set; }
        public long customerId { get; set; }
        public RealCustomer()
        {

        }
        public RealCustomer(GenderType genderType, long nationalCode, string firstname, string lastname, string fathername, string seriNumber, long serialNumber, long identificationNumber, string birthDate, long birthCityCode, string birthCityName, int birthCountryCode, DeathStatus deathStatus, int nationCodeExpireDate, string passportNumber, DegreeType degreeType, int degreeFieldCode, string degreeFieldName, int jobCode, string jobName, MarriageType marriageType, int marriageDate, BigInteger bookNumber, string bookRow, string officeCode, long customerId)
        {
            this.genderType = genderType;
            this.nationalCode = nationalCode;
            this.firstname = firstname;
            this.lastname = lastname;
            this.fathername = fathername;
            this.seriNumber = seriNumber;
            this.serialNumber = serialNumber;
            this.identificationNumber = identificationNumber;
            this.birthDate = birthDate;
            this.birthCityCode = birthCityCode;
            this.birthCityName = birthCityName;
            this.birthCountryCode = birthCountryCode;
            this.deathStatus = deathStatus;
            this.nationCodeExpireDate = nationCodeExpireDate;
            this.passportNumber = passportNumber;
            this.degreeType = degreeType;
            this.degreeFieldCode = degreeFieldCode;
            this.degreeFieldName = degreeFieldName;
            this.jobCode = jobCode;
            this.jobName = jobName;
            this.marriageType = marriageType;
            this.marriageDate = marriageDate;
            this.bookNumber = bookNumber;
            this.bookRow = bookRow;
            this.officeCode = officeCode;
            this.customerId = customerId;
        }

    }

    public class LegalCustomer : Customer
    {
        public long nationalId { get; set; }
        public int nationalIdPaperDate { get; set; }
        public String nationalIdPaperNumber { get; set; }
        public String registerNumber { get; set; }
        public int registerDate { get; set; }
        public int registerNumberPaperDate { get; set; }
        public String registerNumberPaperNumber { get; set; }
        public String parentRegisterUnit { get; set; }
        public String registerUnit { get; set; }
        public String registerUnitPaperNumber { get; set; }
        public int registerUnitPaperDate { get; set; }
        public String nameDescPe { get; set; }
        public int fullNamePaperDate { get; set; }
        public String fullNamePaperNumber { get; set; }
        public String legalPersonType { get; set; }
        public int legalPersonTypePaperDate { get; set; }
        public String legalPersonTypePaperNum { get; set; }
        public int residencyPaperDate { get; set; }
        public String residencyPaperNumber { get; set; }
        public String settleSignatureTitle { get; set; }
        public int lastSettleDate { get; set; }
        public String settleAddress { get; set; }
        public String froumNumber { get; set; }
        public String froumDesc { get; set; }
        public String froumDate { get; set; }
        public int breakupDate { get; set; }
        public int breakupPaperDate { get; set; }
        public String breakupPaperNumber { get; set; }
        public int settleDate { get; set; }
        public int settlePaperDate { get; set; }
        public String settlePaperNumber { get; set; }
        public int umlautDate { get; set; }
        public int umlautPaperDate { get; set; }
        public String umlautPaperNumber { get; set; }
        public String nationalIdUmlautCode { get; set; }
        public String residency { get; set; }
        public long customerId { get; set; }
        public String address { get; set; }
        public String postCode { get; set; }


        public LegalCustomer()
        {

        }
        public LegalCustomer(long nationalId, int nationalIdPaperDate, String nationalIdPaperNumber, String registerNumber, int registerDate, int registerNumberPaperDate, String registerNumberPaperNumber, String parentRegisterUnit, String registerUnit, String registerUnitPaperNumber, int registerUnitPaperDate, String nameDescPe, int fullNamePaperDate, String fullNamePaperNumber, String legalPersonType, int legalPersonTypePaperDate, String legalPersonTypePaperNum, int residencyPaperDate, String residencyPaperNumber, String settleSignatureTitle, int lastSettleDate, String settleAddress, String froumNumber, String froumDesc, String froumDate, int breakupDate, int breakupPaperDate, String breakupPaperNumber, int settleDate, int settlePaperDate, String settlePaperNumber, int umlautDate, int umlautPaperDate, String umlautPaperNumber, String nationalIdUmlautCode, String residency, long customerId, String address, String postCode)
        {
            this.nationalId = nationalId;
            this.nationalIdPaperDate = nationalIdPaperDate;
            this.nationalIdPaperNumber = nationalIdPaperNumber;
            this.registerNumber = registerNumber;
            this.registerDate = registerDate;
            this.registerNumberPaperDate = registerNumberPaperDate;
            this.registerNumberPaperNumber = registerNumberPaperNumber;
            this.parentRegisterUnit = parentRegisterUnit;
            this.registerUnit = registerUnit;
            this.registerUnitPaperNumber = registerUnitPaperNumber;
            this.registerUnitPaperDate = registerUnitPaperDate;
            this.nameDescPe = nameDescPe;
            this.fullNamePaperDate = fullNamePaperDate;
            this.fullNamePaperNumber = fullNamePaperNumber;
            this.legalPersonType = legalPersonType;
            this.legalPersonTypePaperDate = legalPersonTypePaperDate;
            this.legalPersonTypePaperNum = legalPersonTypePaperNum;
            this.residencyPaperDate = residencyPaperDate;
            this.residencyPaperNumber = residencyPaperNumber;
            this.settleSignatureTitle = settleSignatureTitle;
            this.lastSettleDate = lastSettleDate;
            this.settleAddress = settleAddress;
            this.froumNumber = froumNumber;
            this.froumDesc = froumDesc;
            this.froumDate = froumDate;
            this.breakupDate = breakupDate;
            this.breakupPaperDate = breakupPaperDate;
            this.breakupPaperNumber = breakupPaperNumber;
            this.settleDate = settleDate;
            this.settlePaperDate = settlePaperDate;
            this.settlePaperNumber = settlePaperNumber;
            this.umlautDate = umlautDate;
            this.umlautPaperDate = umlautPaperDate;
            this.umlautPaperNumber = umlautPaperNumber;
            this.nationalIdUmlautCode = nationalIdUmlautCode;
            this.residency = residency;
            this.customerId = customerId;
            this.address = address;
            this.postCode = postCode;
        }
    }
    public class ForeignRealCustomer : Customer
    {
        public string universalId { get; set; }
        public string firstName { get; set; }
        public string lastName { get; set; }
        public string latinFirstName { get; set; }
        public string latinLastName { get; set; }
        public string fatherName { get; set; }
        public string ancestorName { get; set; }
        public /*CountryID*/ string birthCountry { get; set; }
        public /*CountryID*/string nationality { get; set; }
        public string birthCityName { get; set; }
        public string birthDate { get; set; }
        public GenderType genderType { get; set; }
        public IdentificationDocumentType identificationDocumentType { get; set; }
        public string identificationDocumentNumber { get; set; }
        public string traceNumber { get; set; }
        public long customerId { get; set; }


        public ForeignRealCustomer()
        {

        }
        public ForeignRealCustomer(string universalId, string firstName, string lastName, string latinFirstName, string latinLastName, string fatherName, string ancestorName, string birthCountry, string nationality, string birthCityName, string birthDate, GenderType genderType, IdentificationDocumentType identificationDocumentType, string identificationDocumentNumber, string traceNumber, long customerId)
        {
            this.universalId = universalId;
            this.firstName = firstName;
            this.lastName = lastName;
            this.latinFirstName = latinFirstName;
            this.latinLastName = latinLastName;
            this.fatherName = fatherName;
            this.ancestorName = ancestorName;
            this.birthCountry = birthCountry;
            this.nationality = nationality;
            this.birthCityName = birthCityName;
            this.birthDate = birthDate;
            this.genderType = genderType;
            this.identificationDocumentType = identificationDocumentType;
            this.identificationDocumentNumber = identificationDocumentNumber;
            this.traceNumber = traceNumber;
            this.customerId = customerId;
        }
    }
    public class ForeignLegalCustomer : Customer
    {
        public string universalId { get; set; }
        public string name { get; set; }
        public string latinName { get; set; }
        public string registerNumber { get; set; }
        public int registerDate { get; set; }
        public /*CountryID*/string registerCountry { get; set; }
        public string oldName { get; set; }
        public string oldLatinName { get; set; }
        public string shortName { get; set; }
        public string ibanNumber { get; set; }
        public long ownerId { get; set; }
        public CompanyType companyType { get; set; }
        public OwnershipType ownershipType { get; set; }
        public CompanyActivityType companyActivity { get; set; }
        public /*CountryID*/string country { get; set; }
        public string city { get; set; }
        public string address { get; set; }
        public string Telephone { get; set; }
        public string fax { get; set; }
        public string email { get; set; }
        public string addressZoneCode { get; set; }
        public string traceNumber { get; set; }
        public long customerId { get; set; }


        public ForeignLegalCustomer()
        {

        }
        public ForeignLegalCustomer(string universalId, string name, string latinName, string registerNumber, int registerDate, string registerCountry, string oldName, string oldLatinName, string shortName, string ibanNumber, long ownerId, CompanyType companyType, OwnershipType ownershipType, CompanyActivityType companyActivity, string country, string city, string address, string Telephone, string fax, string email, string addressZoneCode, string traceNumber, long customerId)
        {
            this.universalId = universalId;
            this.name = name;
            this.latinName = latinName;
            this.registerNumber = registerNumber;
            this.registerDate = registerDate;
            this.registerCountry = registerCountry;
            this.oldName = oldName;
            this.oldLatinName = oldLatinName;
            this.shortName = shortName;
            this.ibanNumber = ibanNumber;
            this.ownerId = ownerId;
            this.companyType = companyType;
            this.ownershipType = ownershipType;
            this.companyActivity = companyActivity;
            this.country = country;
            this.city = city;
            this.address = address;
            this.Telephone = Telephone;
            this.fax = fax;
            this.email = email;
            this.addressZoneCode = addressZoneCode;
            this.traceNumber = traceNumber;
            this.customerId = customerId;

        }
    }




    //<com.fanap.business.deposit.service.valueobjects.AddressVO>
    [XmlType("com.fanap.business.deposit.service.valueobjects.AddressVO")]
    public class Address
    {
        public string postalCode { get; set; }
        public AddressType addressType { get; set; }
        public long customerId { get; set; }
        public int provinceCode { get; set; }
        public int eparchyCode { get; set; }
        public string address { get; set; }
        public int countryCode { get; set; }
        public string cityName { get; set; }

        public Address(string postalCode, AddressType addressType, long customerId, int provinceCode, int eparchyCode, string address, int countryCode, string cityName)
        {
            this.postalCode = postalCode;
            this.addressType = addressType;
            this.customerId = customerId;
            this.provinceCode = provinceCode;
            this.eparchyCode = eparchyCode;
            this.address = address;
            this.countryCode = countryCode;
            this.cityName = cityName;
        }
        public Address()
        {

        }

    }

    public class AddressType
    {
        public string description { get; set; }
        public string name { get; set; }
        public int code { get; set; }
    }

    //<com.fanap.business.deposit.service.valueobjects.EmailVO>
    [XmlType("com.fanap.business.deposit.service.valueobjects.EmailVO")]
    public class Email
    {
        public long customerId { get; set; }
        public string email { get; set; }
        public EmailType emailType { get; set; }
        public Email()
        {

        }
        public Email(long customerId, string email, EmailType emailType)
        {
            this.customerId = customerId;
            this.email = email;
            this.emailType = emailType;
        }
    }
    //</com.fanap.business.deposit.service.valueobjects.EmailVO>



    //<com.fanap.business.deposit.service.valueobjects.MailboxVO>
    [XmlType("com.fanap.business.deposit.service.valueobjects.MailboxVO")]
    public class MailBox
    {
        public long customerId { get; set; }
        public string mailboxNumber { get; set; }
        public MailBoxType mailboxNumberType { get; set; }

        public MailBox()
        {

        }
        public MailBox(long customerId, string mailboxNumber, MailBoxType mailboxNumberType)
        {
            this.customerId = customerId;
            this.mailboxNumber = mailboxNumber;
            this.mailboxNumberType = mailboxNumberType;
        }

    }


    //<com.fanap.business.deposit.service.valueobjects.TelephoneVO>
    [XmlType("com.fanap.business.deposit.service.valueobjects.TelephoneVO")]
    public class Telephone
    {
        public long customerId { get; set; }
        public long telephoneNumber { get; set; }
        public TelephoneType telephoneType { get; set; }

        public Telephone()
        {

        }
        public Telephone(long customerId, long telephoneNumber, TelephoneType telephoneType)
        {
            this.customerId = customerId;
            this.telephoneNumber = telephoneNumber;
            this.telephoneType = telephoneType;


        }

    }


}



