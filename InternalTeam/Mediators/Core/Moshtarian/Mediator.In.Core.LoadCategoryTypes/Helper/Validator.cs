using Mediator.In.Core.LoadCategoryTypes.Models;
using Microsoft.Extensions.Logging;
using Renci.SshNet.Security;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Security.Policy;

namespace Mediator.In.Core.LoadCategoryTypes.Helper
{
    internal class Validator
    {
        public static CategoryType ValidateRequest(InputRequestModel requestModel)
        {
            if (string.IsNullOrEmpty(requestModel.CategoryName))
                throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 2941, ParamName = "CategoryName" } });

            if (!Enum.TryParse(typeof(CategoryType), requestModel.CategoryName.ToUpper(), out object categoryName) || !Enum.IsDefined(typeof(CategoryType), categoryName))
                throw new MediatorException("Invalid enum", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, ParamName = "CategoryName" } });

            return (CategoryType)categoryName;
        }

        public static RequestParams GetKeyName(CategoryType categoryName, ILogger logger)
        {
            switch (categoryName)
            {
                case CategoryType.BASICJOBTYPES:
                    return new RequestParams { Pattern = "basic-info-job-types", Name = "load-basic-info-job-types", Key = "basicJobTypes", Value = "basicJobTypes" };

                case CategoryType.CITY:
                    return new RequestParams { Pattern = "city-types", Name = "load-city-types", Key = "cityName", Value = "CITY" };

                case CategoryType.COUNTRY:
                    return new RequestParams { Pattern = "country-types", Name = "load-country-types", Key = "countryName", Value = "COUNTRY" };

                case CategoryType.CUSTOMER_GROUP:
                    return new RequestParams { Pattern = "customer-group-types", Name = "load-customer-group-types", Key = "categoryName", Value = "CUSTOMER_GROUP" };

                case CategoryType.CUSTOMERLEVEL:
                    return new RequestParams { Pattern = "real-customer-level-types", Name = "load-real-customer-level-types", Key = "customerLevelName", Value = "CUSTOMERLEVEL" };

                case CategoryType.REAL_ACTIVITY_LEVEL:
                case CategoryType.CUSTOMERSALARYBASICINFO:
                    return new RequestParams { Pattern = "real-activity-level-for-service", Name = "load-real-activity-level-for-service", Key = "realActivityLevel", Value = "CustomerSalaryBasicInfo" };

                case CategoryType.CUSTOMERZONEACTIVITYTYPE:
                    return new RequestParams { Pattern = "real-customer-zone-Activity-type-types", Name = "load-real-customer-zone-Activity-type-types", Key = "realZoneActivity", Value = "CustomerZoneActivityType" };

                case CategoryType.EDUCATION:
                    return new RequestParams { Pattern = "education-types", Name = "load-education-types", Key = "categoryName", Value = "EDUCATION" };

                case CategoryType.FINANCIAL_ESTABLISH:
                    return new RequestParams { Pattern = "legal-financial-establishment-types", Name = "load-legal-financial-establishment-types", Key = "financialName", Value = "FINANCIALESTABLISH" };

                case CategoryType.IDENTIFICATION_DOCS_TYPES:
                    return new RequestParams { Pattern = "IdentificationDocs-types", Name = "load-IdentificationDocs-types", Key = "categoryName", Value = "IDENTIFICATION_DOCS_TYPES" };

                case CategoryType.JOB_TYPE:
                    return new RequestParams { Pattern = "jobType-types", Name = "load-jobType-types", Key = "categoryName", Value = "JOB_TYPE" };

                case CategoryType.LEGAL_ACTIVITY_LEVEL:
                    return new RequestParams { Pattern = "legal-activity-level-for-service", Name = "load-legal-activity-level-for-service", Key = "legalActivityLevel", Value = "CustomerSalaryBasicInfo" };

                case CategoryType.LEGAL_ADDRESS_TYPES:
                    return new RequestParams { Pattern = "legal-address-types", Name = "load-legal-address-types", Key = "categoryName", Value = "LEGAL_ADDRESS_TYPES" };

                case CategoryType.LEGAL_CUSTOMER_STOCK_STATUS:
                    return new RequestParams { Pattern = "legal-stockStatus-type", Name = "load-legal-stockStatus-type", Key = "categoryName", Value = "LEGAL_CUSTOMER_STOCK_STATUS" };

                case CategoryType.LEGAL_RELATION_TYPE:
                    return new RequestParams { Pattern = "legal-relation-types", Name = "load-legal-relation-types", Key = "categoryName", Value = "LEGAL_RELATION_TYPE" };

                case CategoryType.LEGALCUSTOMER_ESTABLISHMENT:
                    return new RequestParams { Pattern = "establishmentType-types", Name = "load-establishmentType-types", Key = "categoryName", Value = "LEGALCUSTOMER_ESTABLISHMENT" };

                case CategoryType.LOAD_INCAPABLE_PERSON_REFERENCE:
                    return new RequestParams { Pattern = "incapable-person-reference-reporter", Name = "load-incapable-person-reference-reporter", Key = "", Value = "" };

                case CategoryType.LOAD_INCAPABLE_PERSON_TYPE:
                    return new RequestParams { Pattern = "incapable-person-type", Name = "load-incapable-person-type", Key = "", Value = "" };

                case CategoryType.MARRIAGE:
                    return new RequestParams { Pattern = "marriage-types", Name = "load-marriage-types", Key = "categoryName", Value = "MARRIAGE" };

                case CategoryType.REAL_ADDRESS_TYPES:
                    return new RequestParams { Pattern = "typeAddress-types", Name = "load-typeAddress-types", Key = "categoryName", Value = "REAL_ADDRESS_TYPES" };

                case CategoryType.RELIGION:
                    return new RequestParams { Pattern = "religion-types", Name = "load-religion-types", Key = "categoryName", Value = "RELIGION" };

                case CategoryType.RESIDENTIAL_STATUS:
                    return new RequestParams { Pattern = "residentialStatus-types", Name = "load-residentialStatus-types", Key = "categoryName", Value = "RESIDENTIAL_STATUS" };

                case CategoryType.SERIAL_TYPE:
                    return new RequestParams { Pattern = "serial-types", Name = "load-serial-types", Key = "categoryName", Value = "SERIAL_TYPE" };

                case CategoryType.SEX:
                    return new RequestParams { Pattern = "sex-types", Name = "load-sex-types", Key = "categoryName", Value = "SEX" };

                case CategoryType.STATE:
                    return new RequestParams { Pattern = "state-types", Name = "load-state-types", Key = "stateName", Value = "STATE" };

                case CategoryType.SURNAME:
                    return new RequestParams { Pattern = "surname-types", Name = "load-surname-types", Key = "categoryName", Value = "SURNAME" };

                case CategoryType.TITLE:
                    return new RequestParams { Pattern = "title-types", Name = "load-title-types", Key = "categoryName", Value = "TITLE" };

                case CategoryType.FOREIGN_CUSTOMER_IDENTIFICATION_INFO:
                    return new RequestParams { Pattern = "foreign-identificationDocsInfo-types", Name = "load-foreign-identificationDocsInfo-types", Key = "categoryName", Value = "FOREIGN_CUSTOMER_IDENTIFICATION_INFO" };

                case CategoryType.LEGAL_ACTIVITY_SUBJECT:
                    return new RequestParams { Pattern = "legal-activity-subject-types", Name = "load-legal-activity-subject-types", Key = "categoryName", Value = "LEGAL_ACTIVITY_SUBJECT" };

                case CategoryType.LEGALCUSTOMERLEVEL:
                    return new RequestParams { Pattern = "legal-customer-level-types", Name = "load-legal-customer-level-types", Key = "customerLevelName", Value = "CUSTOMERLEVEL" };

                case CategoryType.REAL_RELATION_TYPE:
                    return new RequestParams { Pattern = "real-relation-types", Name = "load-real-relation-types", Key = "categoryName", Value = "REAL_RELATION_TYPE" };

                case CategoryType.INSTITUTION:
                    return new RequestParams { Pattern = "institution-types", Name = "load-institution-types", Key = "institutionName", Value = "INSTITUTION" };

                case CategoryType.REGISTER_UNIT:
                    return new RequestParams { Pattern = "register-unit-types", Name = "load-register-unit-types", Key = "registerUnitName", Value = "REGISTERUNIT" };

                case CategoryType.CUSTOMER_TYPE_VALUE:
                    return new RequestParams { Pattern = "customer-type-valueAble-types", Name = "load-customer-type-valueAble-types", Key = "", Value = "" };

                case CategoryType.LEGAL_OWNERSHIP_TYPE:
                    return new RequestParams { Pattern = "legal-owner-ship-type-types", Name = "legal-owner-ship-type", Key = "ownershipType", Value = "LegalOwnerShipType" };

                case CategoryType.LEGAL_ACTIVITY_TYPE:
                    return new RequestParams { Pattern = "legal-activity-type-types", Name = "load-activity-types", Key = "activityType", Value = "LegalActivityType" };

                case CategoryType.LEGAL_CUSTOMER_ZONE_ACTIVITY_TYPE:
                    return new RequestParams { Pattern = "legal-customer-zone-Activity-type-types", Name = "load-legal-customer-zone-Activity-type-types", Key = "legalZoneActivity", Value = "CustomerZoneActivityType" };

                case CategoryType.ECONOMICALSECTION:
                    return new RequestParams { Pattern = "economicalSection-types", Name = "load-economicalSection-types", Key = "economicalName", Value = "EconomicalSection" };

                default:
                    logger.LogInformation("CategoryType not found");
                    return new RequestParams { Pattern = "", Name = "", Key = "", Value = "" };
            }
        }

        public class RequestParams
        {
            public string Pattern { get; set; }
            public string Name { get; set; }
            public string Key { get; set; }
            public string Value { get; set; }
        }
    }
}