using System.Text;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Mediator.Core.GetPayaTransferList;
using MediatorTests.Shared;
using System.Collections.Generic;
 

namespace MediatorTests.Public.Core.GetPayaTransferList
{
    internal class RequestModelBuilder
    {
        #region properties & constructors
        private int? _firstResult = Faker.RandomNumber.Next(0, 1000);

        public RequestModelBuilder WithNullFirstResult()
        {
            _firstResult = null;
            return this;
        }

        #endregion

        public RequestModel BuildValidModel()
        {
            var model = BuildARandomModel();
            model.FromDate = ValidTestData.ShamsiFromDate;
            model.ToDate = ValidTestData.ShamsiToDate;

            return model;
        }

        public RequestModel BuildInvalidModel()
        {
            var model = BuildARandomModel();
            model.FromDate = InvalidTestData.InvalidShamsiDate;
            model.ToDate = InvalidTestData.InvalidShamsiDate;

            return model;
        }

        public byte[] BuildValidModelAsJsonAndInBytesFormat()
        {
            return Encoding.UTF8.GetBytes(BuildValidModel().ToJson());
        }

        public Dictionary<string, string> BuildOutPutDictoryFromRequestmodel(RequestModel requestModel)
        {
            
            return new Dictionary<string, string>
            {
                {"username","admin"},
                {"password","abcd1234"},
                {"endNew",requestModel.TransactionNumber},
                {"fromDate",requestModel.FromDate},
                {"toDate",requestModel.ToDate},
                {"status",requestModel.Status ?? ""},
                {"amountFrom",requestModel.AmountFrom.ToString() ?? ""},
                {"amountTo",requestModel.AmountTo.ToString() ?? ""},
                {"branchCode","100"},
                {"ACHCT","SEARCH"},
                {"depositNumber",requestModel.DepositNumber},
                {"firstIndex",requestModel.FirstResult.ToString() ?? "0"},
                {"maxCount",requestModel.MaxResult.ToString()},
                {"accsheb",requestModel.DestinationIban.ToString()??""},
            };
        }

        #region private methods
        private RequestModel BuildARandomModel()
        {
            var amountFrom = Faker.RandomNumber.Next(0, 999999);

            return new RequestModel
            {
                MaxResult = Faker.RandomNumber.Next(1, 5000),
                FirstResult = _firstResult,
                AmountFrom = amountFrom,
                AmountTo = Faker.RandomNumber.Next(amountFrom, 999999),
                TransactionNumber = ValidTestData.TransactionIdWithFourPart,
                DepositNumber = ValidTestData.DepositNumber,
                Status = Faker.Enum.Random<StatusType>().ToString(),
                DestinationIban = ValidTestData.IbanWithIR
            };

        }
        #endregion
    }
}
