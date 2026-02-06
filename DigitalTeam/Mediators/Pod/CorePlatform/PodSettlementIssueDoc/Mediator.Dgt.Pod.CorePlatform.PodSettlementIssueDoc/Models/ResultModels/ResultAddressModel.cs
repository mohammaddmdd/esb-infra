using Mediator.Dgt.Pod.CorePlatform.PodSettlementIssueDoc.Models.ResponseModels;

namespace Mediator.Dgt.Pod.CorePlatform.PodSettlementIssueDoc.Models.ResultModels
{
    public class ResultAddress
    {

        public long? Id { get; set; }

        public string Address { get; set; }

        public string City { get; set; }

        public string State { get; set; }

        public string Country { get; set; }

        public string Postalcode { get; set; }

        public decimal? Latitude { get; set; }

        public decimal? Longitude { get; set; }

        public string SimpleAddress { get; set; }


        public static ResultAddress Create(ResponseAddress data)
        {
            if (data == null)
                return null;

            return new ResultAddress()
            {
                Id = data.Id,
                Address = data.Address,
                City = data.City,
                Country = data.Country,
                Latitude = data.Latitude,
                Longitude = data.Longitude,
                SimpleAddress = data.SimpleAddress,
                State = data.State
            };
        }
    }
}
