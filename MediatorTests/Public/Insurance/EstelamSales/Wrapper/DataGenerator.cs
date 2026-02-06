using Mediator.In.Insurance.EstelamSales.Request.Models;
using Xunit;

namespace MediatorTests.Public.Insurance.EstelamSales.Request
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
                     AddEmptyUniqueCode(),
                     AddEmptyStartDate(),
                     AddNotDateFormatStartDate(),
                     AddEmptyEndDate(),
                     AddNotDateFormatEndDate(),
                     AddEmptyCommitmentAmount(),
                     AddNonNumericCommitmentAmount(),
                     AddEmptyTypeId(),
                     AddNonNumericTypeId(),
                     AddNonNumericTruckId(),
                     AddEmptyPlaqueType(),
                     AddNonNumericPlaqueType(),
                     AddEmptyUsageCode(),
                     AddNonNumericUsageCode()
             };
                return data;
            }
        }
        private static RequestModel AddEmptyModel()
        {
            return new RequestModel
            {
            };
        }
        private static RequestModel AddEmptyUniqueCode()
        {
            return new RequestModel
            {
                UniqueCode = "",
                StartDate = "1400/10/30 12:00:00:000",
                EndDate = "1400/10/30 12:00:00:000",
                CommitmentAmount = "25",
                TypeId = "158",
                TruckId = "1",
                PlaqueType = "1",
                UsageCode = "1",


            };
        }

        private static RequestModel AddEmptyStartDate()
        {
            return new RequestModel
            {
                UniqueCode = "1",
                StartDate = "",
                EndDate = "1400/10/30 12:00:00:000",
                CommitmentAmount = "25",
                TypeId = "158",
                TruckId = "1",
                PlaqueType = "1",
                UsageCode = "1",
            };
        }
        private static RequestModel AddNotDateFormatStartDate()
        {
            return new RequestModel
            {
                UniqueCode = "1",
                StartDate = "1400/20/30",
                EndDate = "1400/10/30 12:00:00:000",
                CommitmentAmount = "25",
                TypeId = "158",
                TruckId = "1",
                PlaqueType = "1",
                UsageCode = "1",
            };
        }

        private static RequestModel AddEmptyEndDate()
        {
            return new RequestModel
            {
                UniqueCode = "1",
                StartDate = "1400/10/30 12:00:00:000",
                EndDate = "",
                CommitmentAmount = "25",
                TypeId = "158",
                TruckId = "1",
                PlaqueType = "1",
                UsageCode = "1",
            };
        }
        private static RequestModel AddNotDateFormatEndDate()
        {
            return new RequestModel
            {
                UniqueCode = "1",
                StartDate = "1400/10/30 12:00:00:000",
                EndDate = "1400/20/30",
                CommitmentAmount = "25",
                TypeId = "158",
                TruckId = "1",
                PlaqueType = "1",
                UsageCode = "1",
            };
        }

        private static RequestModel AddEmptyCommitmentAmount()
        {
            return new RequestModel
            {
                UniqueCode = "1",
                StartDate = "1400/10/30 12:00:00:000",
                EndDate = "1400/10/30 12:00:00:000",
                CommitmentAmount = "",
                TypeId = "158",
                TruckId = "1",
                PlaqueType = "1",
                UsageCode = "1",
            };
        }

        private static RequestModel AddNonNumericCommitmentAmount()
        {
            return new RequestModel
            {
                UniqueCode = "1",
                StartDate = "1400/10/30 12:00:00:000",
                EndDate = "1400/10/30 12:00:00:000",
                CommitmentAmount = "a",
                TypeId = "158",
                TruckId = "1",
                PlaqueType = "1",
                UsageCode = "1",
            };
        }

        private static RequestModel AddEmptyTypeId()
        {
            return new RequestModel
            {
                UniqueCode = "1",
                StartDate = "1400/10/30 12:00:00:000",
                EndDate = "1400/10/30 12:00:00:000",
                CommitmentAmount = "25",
                TypeId = "",
                TruckId = "1",
                PlaqueType = "1",
                UsageCode = "1",
            };
        }
        private static RequestModel AddNonNumericTypeId()
        {
            return new RequestModel
            {
                UniqueCode = "1",
                StartDate = "1400/10/30 12:00:00:000",
                EndDate = "1400/10/30 12:00:00:000",
                CommitmentAmount = "25",
                TypeId = "a",
                TruckId = "1",
                PlaqueType = "1",
                UsageCode = "1",
            };
        }

        private static RequestModel AddNonNumericTruckId()
        {
            return new RequestModel
            {
                UniqueCode = "1",
                StartDate = "1400/10/30 12:00:00:000",
                EndDate = "1400/10/30 12:00:00:000",
                CommitmentAmount = "25",
                TypeId = "1",
                TruckId = "a",
                PlaqueType = "1",
                UsageCode = "1",
            };
        }

        private static RequestModel AddEmptyPlaqueType()
        {
            return new RequestModel
            {
                UniqueCode = "1",
                StartDate = "1400/10/30 12:00:00:000",
                EndDate = "1400/10/30 12:00:00:000",
                CommitmentAmount = "25",
                TypeId = "1",
                TruckId = "1",
                PlaqueType = "",
                UsageCode = "1",
            };
        }
        private static RequestModel AddNonNumericPlaqueType()
        {
            return new RequestModel
            {
                UniqueCode = "1",
                StartDate = "1400/10/30 12:00:00:000",
                EndDate = "1400/10/30 12:00:00:000",
                CommitmentAmount = "25",
                TypeId = "1",
                TruckId = "1",
                PlaqueType = "a",
                UsageCode = "1",
            };
        }

        private static RequestModel AddEmptyUsageCode()
        {
            return new RequestModel
            {
                UniqueCode = "1",
                StartDate = "1400/10/30 12:00:00:000",
                EndDate = "1400/10/30 12:00:00:000",
                CommitmentAmount = "25",
                TypeId = "1",
                TruckId = "1",
                PlaqueType = "1",
                UsageCode = "",
            };
        }
        private static RequestModel AddNonNumericUsageCode()
        {
            return new RequestModel
            {
                UniqueCode = "1",
                StartDate = "1400/10/30 12:00:00:000",
                EndDate = "1400/10/30 12:00:00:000",
                CommitmentAmount = "25",
                TypeId = "1",
                TruckId = "1",
                PlaqueType = "1",
                UsageCode = "a",
            };
        }
    }
}
