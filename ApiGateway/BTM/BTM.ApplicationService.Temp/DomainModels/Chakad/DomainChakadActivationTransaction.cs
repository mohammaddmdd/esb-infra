using System.Collections.Generic;

namespace BTM.ApplicationService.Temp.DomainModels.Chakad
{
    public class DomainChakadActivationTransaction
    {
        public string MobileNumber { get; set; }

        public string ChallengeCode { get; set; }

        public string ActivationTicketId { get; set; }

        public string ShahabId { get; set; }

        public string IdCode { get; set; }

        public int IdType { get; set; }

        public bool IsSuccess { get; set; }

        public string ErrorCode { get; set; }

        public string Message { get; set; }

        public List<DomainChakadCustomerDetail> ChakadCustomerDetails { get; set; }
    }
}
