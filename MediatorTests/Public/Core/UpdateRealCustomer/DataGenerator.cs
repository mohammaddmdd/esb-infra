using Mediator.In.Core.UpdateRealCustomer.Models;
using Xunit;

namespace MediatorTests.Public.Core.UpdateRealCustomer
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
                   AddNonNumericRegisterZoneNumber(),
                   AddNonNumericTitle(),
                   AddNonNumericMarriage(),
                   AddNonNumericRegisterLocation(),
                   AddNonNumericCustomerGroup(),
                   AddNonNumericResidentialStatus(),
                   AddNonNumericReligion(),
                   AddNonNumericEducation(),
                   AddNonNumericSurname(),
                   AddNonNumericEconomicalCode(),
                   AddNonNumericYearlySalary(),
                   AddNonNumericActivityLevelValue(),
                   AddNonNumericActivityLevelSelect(),
                   AddNonNumericCardNumber(),
                   AddNonNumericCardRegisterLocation(),
                   AddNonNumericIdentificationInfoNumber()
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

        private static RequestModel AddNonNumericRegisterZoneNumber()
        {
            return new RequestModel
            {
                CustomerNumber = "1",
                RegisterZoneNumber = "abcd"
            };
        }

        private static RequestModel AddNonNumericTitle()
        {
            return new RequestModel
            {
                CustomerNumber = "1",
                Title = "abcd"
            };
        }

        private static RequestModel AddNonNumericMarriage()
        {
            return new RequestModel
            {
                CustomerNumber = "1",
                Marriage = "abcd"
            };
        }

        private static RequestModel AddNonNumericRegisterLocation()
        {
            return new RequestModel
            {
                CustomerNumber = "1",
                RegisterLocation = "abcd"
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

        private static RequestModel AddNonNumericResidentialStatus()
        {
            return new RequestModel
            {
                CustomerNumber = "1",
                ResidentialStatus = "abcd"
            };
        }

        private static RequestModel AddNonNumericReligion()
        {
            return new RequestModel
            {
                CustomerNumber = "1",
                Religion = "abcd"
            };
        }

        private static RequestModel AddNonNumericEducation()
        {
            return new RequestModel
            {
                CustomerNumber = "1",
                Education = "abcd"
            };
        }

        private static RequestModel AddNonNumericSurname()
        {
            return new RequestModel
            {
                CustomerNumber = "1",
                Surname = "abcd"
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

        private static RequestModel AddNonNumericCardRegisterLocation()
        {
            return new RequestModel
            {
                CustomerNumber = "1",
                CardRegisterLocation = "abcd"
            };
        }

        private static RequestModel AddNonNumericIdentificationInfoNumber()
        {
            return new RequestModel
            {
                CustomerNumber = "1",
                IdentificationInfoNumber = "abcd"
            };
        }
    }
}
