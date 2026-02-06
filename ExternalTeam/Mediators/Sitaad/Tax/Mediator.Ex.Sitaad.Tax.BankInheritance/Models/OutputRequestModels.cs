using ServiceBus.ApiGateway.Core.Business.Mediator;
using Mediator.Ex.Sitaad.Tax.BankInheritance.Models.SubModels;

namespace Mediator.Ex.Sitaad.Tax.BankInheritance.Models
{
    public class OutputRequest
    {
        public string SourceId { get; set; }

        public string Name { get; set; }

        public string Family { get; set; }

        public string NationalId { get; set; }

        public int PersonType { get; set; }

        public string StateName { get; set; }

        public string StateCode { get; set; }

        public string CityName { get; set; }

        public string CityCode { get; set; }

        public string PostCode { get; set; }

        public string BirthDate { get; set; }

        public string DeathDate { get; set; }

        public string CertificateNumber { get; set; }

        public int MartyrCertificationStatus { get; set; }

        public List<InheritanceInfoOutputRequest> InheritanceInfos { get; set; }

        public static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;
            return new OutputRequest 
            {
                Name = inputRequest.Name,
                Family = inputRequest.Family,
                CityName = inputRequest.CityName,
                CityCode = inputRequest.CityCode,
                PostCode = inputRequest.PostCode,
                SourceId = inputRequest.SourceId,
                StateName = inputRequest.StateName,
                StateCode = inputRequest.StateCode,
                BirthDate = inputRequest.BirthDate,
                DeathDate = inputRequest.DeathDate,
                NationalId = inputRequest.NationalId,
                PersonType = inputRequest.PersonType,
                CertificateNumber = inputRequest.CertificateNumber,
                MartyrCertificationStatus = inputRequest.MartyrCertificationStatus,
                InheritanceInfos = inputRequest.InheritanceInfos.AnyNotNull() ? inputRequest.InheritanceInfos.Select(InheritanceInfoOutputRequest.Create).ToList() : null,
            };
        }

    }
}
