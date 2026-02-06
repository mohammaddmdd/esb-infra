using Mediator.Dgt.Pod.CorePlatform.InquiryPodDeposit.Models.ResponseModels;

namespace Mediator.Dgt.Pod.CorePlatform.InquiryPodDeposit.Models.ResultDataModels
{
    public class ResultOwners
    {
        public string FirstName { get; set; }

        public string LastName { get; set; }

        public long? UserId { get; set; }

        public long? PersonType { get; set; }

        public string PersonCode { get; set; }

        public long? OwnerPercent { get; set; }

        public string State { get; set; }

        public static ResultOwners Create(ResponseOwners data)
        {
            if (data == null)
                return null;

            return new ResultOwners()
            {
                FirstName = data.FirstName,
                LastName = data.LastName,
                UserId = data.UserId,
                PersonType = data.PersonType,
                PersonCode = data.NationalCode,
                OwnerPercent = data.OwnerPercent,
                State = data.State
            };
        }
    }
}
