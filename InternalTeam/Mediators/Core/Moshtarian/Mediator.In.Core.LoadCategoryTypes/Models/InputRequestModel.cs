namespace Mediator.In.Core.LoadCategoryTypes.Models
{
    public interface IRequestBody { }

    public class InputRequestModel: IRequestBody
    {
        public string CategoryName { get; set; }

    }

    public enum CategoryType
    {
        EDUCATION = 1,
        SEX = 2,
        CUSTOMERLEVEL = 3,
        SURNAME = 4,
        TITLE = 5,
        CITY = 6,
        RELIGION = 7,
        STATE = 8,
        REAL_ADDRESS_TYPES = 9,
        JOB_TYPE = 10,
        SERIAL_TYPE = 11,
        RESIDENTIAL_STATUS = 12,
        MARRIAGE = 13,
        COUNTRY = 14,
        CUSTOMER_GROUP = 15,
        IDENTIFICATION_DOCS_TYPES = 16,
        LEGAL_ACTIVITY_SUBJECT = 17,
        LEGAL_ACTIVITY_LEVEL = 18,
        REAL_ACTIVITY_LEVEL = 19,
        LEGAL_RELATION_TYPE = 20,
        REAL_RELATION_TYPE = 21,
        LEGAL_CUSTOMER_STOCK_STATUS = 22,
        LEGALCUSTOMER_ESTABLISHMENT = 23,
        LEGALCUSTOMERLEVEL = 24,
        FINANCIAL_ESTABLISH = 25,
        LEGAL_ADDRESS_TYPES = 26,
        BASICJOBTYPES = 27,
        CUSTOMERSALARYBASICINFO = 28,
        FOREIGN_CUSTOMER_IDENTIFICATION_INFO = 29,
        CUSTOMERZONEACTIVITYTYPE = 30,
        LOAD_INCAPABLE_PERSON_TYPE = 31,
        LOAD_INCAPABLE_PERSON_REFERENCE = 32,
        INSTITUTION = 33,
        REGISTER_UNIT = 34,
        CUSTOMER_TYPE_VALUE = 35,
        LEGAL_OWNERSHIP_TYPE = 36,
        LEGAL_ACTIVITY_TYPE = 37,
        LEGAL_CUSTOMER_ZONE_ACTIVITY_TYPE = 38,
        ECONOMICALSECTION = 39, 
    }
}