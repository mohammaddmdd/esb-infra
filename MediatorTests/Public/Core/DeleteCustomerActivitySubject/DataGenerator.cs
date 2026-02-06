using Mediator.In.Core.DeleteCustomerActivitySubject.Models;
using Xunit;

namespace MediatorTests.Public.Core.DeleteCustomerActivitySubject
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
                   AddEmptyActivitySubjectTypes(),
                   AddNonNumericActivitySubjectTypes(),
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
                CustomerNumber = "",
                ActivitySubjectTypes = "18616979024",
            };
        }

        private static RequestModel AddNonNumericCustomerNumber()
        {
            return new RequestModel
            {
                CustomerNumber = "a",
                ActivitySubjectTypes = "18616979024",
            };
        }

        private static RequestModel AddEmptyActivitySubjectTypes()
        {
            return new RequestModel
            {
                CustomerNumber = "273145",
                ActivitySubjectTypes = "",
            };
        }

        private static RequestModel AddNonNumericActivitySubjectTypes()
        {
            return new RequestModel
            {
                CustomerNumber = "273145",
                ActivitySubjectTypes = "a",
            };
        }

    }
}
