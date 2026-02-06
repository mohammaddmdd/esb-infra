using Mediator.Ex.PodIpg.ApplyVoucher.Models.ResponseModels;
namespace Mediator.Ex.PodIpg.ApplyVoucher.Models.ResultModels
{
    public class ResultAddress
    {
        public long? Id { get; set; }

        public string Address { get; set; }

        public string City { get; set; }

        public string State { get; set; }

        public string Country { get; set; }

        public string PhoneNumber { get; set; }

        public string FaxNumber { get; set; }

        public string Postalcode { get; set; }

        public decimal? Latitude { get; set; }

        public decimal? Longitude { get; set; }

        public string SimpleAddress { get; set; }

        public string Type { get; set; }

        public string MainStreet { get; set; }

        public string Alley { get; set; }

        public string Floor { get; set; }

        public string Unit { get; set; }

        public string Plaque { get; set; }

        public string Title { get; set; }

        public bool? Default { get; set; }

        public static ResultAddress Create(ResponseAddressSrv data)
        {
            if (data == null)
                return null;

            return new ResultAddress()
            {
                Id = data.Id,
                Address = data.Address,
                Alley = data.Alley,
                City = data.City,
                Country = data.Country,
                Floor = data.Floor,
                FaxNumber = data.FaxNumber,
                Default = data.Default,
                Type = data.Type,
                Latitude = data.Latitude,
                Longitude = data.Longitude,
                SimpleAddress = data.SimpleAddress,
                MainStreet = data.MainStreet,
                PhoneNumber = data.PhoneNumber,
                Plaque = data.Plaque,
                Postalcode = data.Postalcode,
                State = data.State,
                Title = data.Title,
                Unit = data.Unit,
            };
        }
    }
}
