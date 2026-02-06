using Mediator.Ex.Pod.InquiryPodAccount.Result.Models.ResultInquiryPodAccountModels;

namespace Mediator.Ex.Pod.InquiryPodAccount.Result.Models.ResultModels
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

        public string PostalCode { get; set; }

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

        public static ResultAddress Create(ResultInquiryAccount data)
        {
            if (data == null)
                return null;

            return new ResultAddress() { };
        }
    }
}