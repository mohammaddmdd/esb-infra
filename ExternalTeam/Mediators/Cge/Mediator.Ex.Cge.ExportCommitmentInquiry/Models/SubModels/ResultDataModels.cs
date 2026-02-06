

namespace Mediator.Ex.Cge.ExportCommitmentInquiry.Models.SubModels
{
    public class ResultData
    {
        public string NationalId { get; set; }

        public string Detail { get; set; }

        public float? CommitmentPercentage { get; set; }

        public bool? GrantingFacilityTypes { get; set; }

        public bool? CommitmentCreation { get; set; }

        public bool? OperationsRelatedToCurrencyAllocation { get; set; }

        public static ResultData Create(Response response)
        {
            if(response is null)
                return null;

            return new ResultData
            {
                NationalId = response.NationalId,
                CommitmentCreation = response.CommitmentCreation,
                CommitmentPercentage = response.CommitmentPercentage,
                GrantingFacilityTypes = response.GrantingFacilityTypes,
                OperationsRelatedToCurrencyAllocation = response.OperationsRelatedToCurrencyAllocation,
                Detail = response.Detail
            };
        }
    }
}
