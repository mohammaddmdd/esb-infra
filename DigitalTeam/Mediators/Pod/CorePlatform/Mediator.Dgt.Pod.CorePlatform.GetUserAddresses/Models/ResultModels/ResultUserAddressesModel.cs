using Mediator.Dgt.Pod.CorePlatform.GetUserAddresses.Models.ResponseModels;

namespace Mediator.Dgt.Pod.CorePlatform.GetUserAddresses.Models.ResultModels
{
    public class ResultUserAddresses
    {
        public long? Id { get; set; }

        public string Address { get; set; }

        public string City { get; set; }

        public string State { get; set; }

        public string Country { get; set; }

        public string PhoneNumber { get; set; }

        public string FaxNumber { get; set; }

        public string PostalCode { get; set; }

        public decimal? Latitude { get; set; }

        public decimal? Longitude { get; set; }

        public string SimpleAddress { get; set; }

        public string Type { get; set; }

        public ResultUser User { get; set; }

        public ResultCountry CountryModel { get; set; }

        public ResultState StateModel { get; set; }

        public ResultCity CityModel { get; set; }


        public bool? Default { get; set; }

        public static ResultUserAddresses Create(ResponseUserAddresses data)
        {
            if (data == null)
                return null;

            return new ResultUserAddresses()
            {
                Id = data.Id,
                Address = data.Address,
                City = data.City,
                State = data.State,
                Country = data.Country,
                PhoneNumber = data.PhoneNumber,
                FaxNumber = data.FaxNumber,
                PostalCode = data.PostalCode,
                Latitude = data.Latitude,
                Longitude = data.Longitude,
                SimpleAddress = data.SimpleAddress,
                Type = data.Type,
                User = ResultUser.Create(data.User),
                CountryModel = ResultCountry.Create(data.CountrySrv),
                StateModel = ResultState.Create(data.StateSrv),
                CityModel = ResultCity.Create(data.CitySrv),
                Default = data.Default,
            };
        }
    }
}
