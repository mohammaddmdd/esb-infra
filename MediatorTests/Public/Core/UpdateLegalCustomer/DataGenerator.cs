using Mediator.In.Core.UpdateLegalCustomer.Models;
using Xunit;

namespace MediatorTests.Public.Core.UpdateLegalCustomer
{
    internal class DataGenerator
    {
        public static TheoryData<RequestModel> ExceptionInFlowData
        {
            get
            {
                var data = new TheoryData<RequestModel>()
                {
                   AddEmptyModel(),
                   AddEmptyCustomerNumber(),
                   AddNonNumericCustomerNumber(),
                   AddInvalidAdvertisementDate(),
                   AddInvalidOfficialPaperDate(),
                   AddNonNumericAdvertisingNumber(),
                   AddNonNumericOfficialPaperNumber(),
                   AddInvalidExpirationDate(),
                   AddNonNumericCustomerGroup(),
                   AddNonNumericRegistrationLocation(),
                   AddNonNumericEconomicalSection(),
                   AddNonNumericEconomicalCode(),
                   AddNonNumericResidentialStatus(),
                   AddInvalidContactNumber(),
                   AddInvalidMobileNumber(),
                   AddNonNumericRegisteredCapital(),
                   AddNonNumericAssets(),
                   AddNonNumericEmployedCount(),
                   AddNonNumericSalesAmount(),
                   AddInvalidLegalPresenceFromDate(),
                   AddInvalidLegalPresenceToDate(),
                   AddNonNumericNewCustomerLevel(),
                   AddNonNumericEstablishmentType(),
                   AddNonNumericFinancialEstablishmentType(),
                   AddNonNumericStockStatus(),
                   AddNonNumericYearlySalary(),
                   AddNonNumericActivityLevelValue(),
                   AddNonNumericActivityLevelSelect(),
                   AddNonNumericCardNumber(),
                   AddInvalidEndDate(),
                   AddNonNumericCardRegisterLocation(),
                   AddNonNumericRelatedCustomerNumber()
                };
                return data;
            }
        }

        private static RequestModel AddEmptyModel()
        {
            return new RequestModel { };
        }

        private static RequestModel AddEmptyCustomerNumber()
        {
            return new RequestModel
            {
                CustomerNumber = ""
            };
        }

        private static RequestModel AddNonNumericCustomerNumber()
        {
            return new RequestModel
            {
                CustomerNumber = "abcd"
            };
        }

        private static RequestModel AddInvalidAdvertisementDate()
        {
            return new RequestModel
            {
                CustomerNumber = "1",
                AdvertisementDate = "14000101"
            };
        }

        private static RequestModel AddInvalidOfficialPaperDate()
        {
            return new RequestModel
            {
                CustomerNumber = "1",
                OfficialPaperDate = "14000101"
            };
        }

        private static RequestModel AddNonNumericAdvertisingNumber()
        {
            return new RequestModel
            {
                CustomerNumber = "1",
                AdvertisingNumber = "abcd"
            };
        }

        private static RequestModel AddNonNumericOfficialPaperNumber()
        {
            return new RequestModel
            {
                CustomerNumber = "1",
                OfficialPaperNumber = "abcd"
            };
        }

        private static RequestModel AddInvalidExpirationDate()
        {
            return new RequestModel
            {
                CustomerNumber = "1",
                ExpirationDate = "14000101"
            };
        }

        private static RequestModel AddNonNumericCustomerGroup()
        {
            return new RequestModel
            {
                CustomerNumber = "1",
                CustomerGroup = "abcd"
            };
        }

        private static RequestModel AddNonNumericRegistrationLocation()
        {
            return new RequestModel
            {
                CustomerNumber = "1",
                RegistrationLocation = "abcd"
            };
        }

        private static RequestModel AddNonNumericEconomicalSection()
        {
            return new RequestModel
            {
                CustomerNumber = "1",
                EconomicalSection = "abcd"
            };
        }

        private static RequestModel AddNonNumericEconomicalCode()
        {
            return new RequestModel
            {
                CustomerNumber = "1",
                EconomicalCode = "abcd"
            };
        }

        private static RequestModel AddNonNumericResidentialStatus()
        {
            return new RequestModel
            {
                CustomerNumber = "1",
                ResidentialStatus = "abcd"
            };
        }

        private static RequestModel AddInvalidContactNumber()
        {
            return new RequestModel
            {
                CustomerNumber = "1",
                ContactNumber = "1234"
            };
        }

        private static RequestModel AddInvalidMobileNumber()
        {
            return new RequestModel
            {
                CustomerNumber = "1",
                MobileNumber = "1234"
            };
        }

        private static RequestModel AddNonNumericRegisteredCapital()
        {
            return new RequestModel
            {
                CustomerNumber = "1",
                RegisteredCapital = "abcd"
            };
        }

        private static RequestModel AddNonNumericAssets()
        {
            return new RequestModel
            {
                CustomerNumber = "1",
                Assets = "abcd"
            };
        }

        private static RequestModel AddNonNumericEmployedCount()
        {
            return new RequestModel
            {
                CustomerNumber = "1",
                EmployedCount = "abcd"
            };
        }

        private static RequestModel AddNonNumericSalesAmount()
        {
            return new RequestModel
            {
                CustomerNumber = "1",
                SalesAmount = "abcd"
            };
        }

        private static RequestModel AddInvalidLegalPresenceFromDate()
        {
            return new RequestModel
            {
                CustomerNumber = "1",
                LegalPresenceFromDate = "14000101"
            };
        }

        private static RequestModel AddInvalidLegalPresenceToDate()
        {
            return new RequestModel
            {
                CustomerNumber = "1",
                LegalPresenceToDate = "14000101"
            };
        }

        private static RequestModel AddNonNumericNewCustomerLevel()
        {
            return new RequestModel
            {
                CustomerNumber = "1",
                NewCustomerLevel = "abcd"
            };
        }

        private static RequestModel AddNonNumericEstablishmentType()
        {
            return new RequestModel
            {
                CustomerNumber = "1",
                EstablishmentType = "abcd"
            };
        }

        private static RequestModel AddNonNumericFinancialEstablishmentType()
        {
            return new RequestModel
            {
                CustomerNumber = "1",
                FinancialEstablishmentType = "abcd"
            };
        }

        private static RequestModel AddNonNumericStockStatus()
        {
            return new RequestModel
            {
                CustomerNumber = "1",
                StockStatus = "abcd"
            };
        }

        private static RequestModel AddNonNumericYearlySalary()
        {
            return new RequestModel
            {
                CustomerNumber = "1",
                YearlySalary = "abcd"
            };
        }

        private static RequestModel AddNonNumericActivityLevelValue()
        {
            return new RequestModel
            {
                CustomerNumber = "1",
                ActivityLevelValue = "abcd"
            };
        }

        private static RequestModel AddNonNumericActivityLevelSelect()
        {
            return new RequestModel
            {
                CustomerNumber = "1",
                ActivityLevelSelect = "abcd"
            };
        }

        private static RequestModel AddNonNumericCardNumber()
        {
            return new RequestModel
            {
                CustomerNumber = "1",
                CardNumber = "abcd"
            };
        }

        private static RequestModel AddInvalidEndDate()
        {
            return new RequestModel
            {
                CustomerNumber = "1",
                EndDate = "14000101"
            };
        }

        private static RequestModel AddNonNumericCardRegisterLocation()
        {
            return new RequestModel
            {
                CustomerNumber = "1",
                CardRegisterLocation = "abcd"
            };
        }

        private static RequestModel AddNonNumericRelatedCustomerNumber()
        {
            return new RequestModel
            {
                CustomerNumber = "1",
                RelatedCustomerNumber = "abcd"
            };
        }
    }
}
