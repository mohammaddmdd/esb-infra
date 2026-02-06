using Mediator.In.Core.GetRequestTransactionId.Models;
using Xunit;

namespace MediatorTests.Public.Core.GetRequestTransactionId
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
                   AddEmptyTransactionId(),
                   AddNonNumericTransactionKind()
                 };
                return data;
            }
        }

        private static RequestModel AddEmptyModel()
        {
            return new RequestModel();
        }

        private static RequestModel AddEmptyTransactionId()
        {
            return new RequestModel
            {
                TransactionId = string.Empty
            };
        }

        private static RequestModel AddNonNumericTransactionKind()
        {
            return new RequestModel
            {
                TransactionId = "C5222-E031a073e3b2d47adbe89ecacd54b8fd0-2759",
                TransactionKind = "a"
            };
        }
    }
}
