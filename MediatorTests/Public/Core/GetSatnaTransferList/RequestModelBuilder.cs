using System;
using System.Text;
using Mediator.Core.GetSatnaTransferList;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using MediatorTests.Shared;

namespace MediatorTests.Public.Core.GetSatnaTransferList
{
    internal class RequestModelBuilder
    {
        private int? _firstResult = Faker.RandomNumber.Next(0, 1000);

        public RequestModelBuilder WithNullFirstResult()
        {
            _firstResult = null;
            return this;
        }

        public RequestModel BuildInvalidModel()
        {
            var model = BuildARandomModel();
            model.ReceiverFirstName = "علی";
            model.ReceiverLastName = "";
            model.RequestFromDate = InvalidTestData.InvalidShamsiDate;
            model.RequestToDate = InvalidTestData.InvalidShamsiDate;

            return model;
        }

        public RequestModel BuildValidModel()
        {
            var model = BuildARandomModel();
            model.RequestFromDate = ValidTestData.ShamsiFromDate;
            model.RequestToDate = ValidTestData.ShamsiToDate;

            return model;
        }

        public byte[] BuildValidModelAsJsonAndInBytesFormat()
        {
            return Encoding.UTF8.GetBytes(BuildValidModel().ToJson());
        }

        private RequestModel BuildARandomModel()
        {
            var costFrom = Faker.RandomNumber.Next(0, 999999);
            return new RequestModel
            {
                FirstResult = _firstResult,
                MaxResult = Faker.RandomNumber.Next(1, 5000),
                
                CostFrom = costFrom,
                CostTo = Faker.RandomNumber.Next(costFrom, 999999),
                TransactionNumber = ValidTestData.TransactionIdWithFourPart,
                CustomerNumber = ValidTestData.CustomerNumber,
                BranchCode = ValidTestData.BranchCode,
                StatusId = Faker.Enum.Random<StatusType>(),
                ReferenceNumber = ValidTestData.ReferenceNumber,
                DesIban = ValidTestData.IbanWithIR
            };
        }

    }
}