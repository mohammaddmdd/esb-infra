using Mediator.In.Core.GetDeadRealCustomer.Helpers;

namespace Mediator.In.Core.GetDeadRealCustomer.Models
{
    public class ResultData
    {
        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string NationalCode { get; set; }

        public string BirthCertificateNumber { get; set; }

        public bool? IsLiveStatus { get; set; }

        public static ResultData Create(Response response)
        {
            if (response == null)
                return null;

            return new ResultData()
            {
                FirstName = response.FirstName,
                LastName = response.LastName,
                NationalCode = response.NationalCode,
                BirthCertificateNumber = response.BirthCertificateNumber,
                IsLiveStatus = response.IsLiveStatus.ToNullableBool()
            };
        }
    }
}
