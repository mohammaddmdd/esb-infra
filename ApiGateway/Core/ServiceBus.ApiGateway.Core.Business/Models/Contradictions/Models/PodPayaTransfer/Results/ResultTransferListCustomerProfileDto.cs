namespace ServiceBus.ApiGateway.Core.Business.Models.Contradictions.Models.PodPayaTransfer.Results
{
    public class ResultTransferListCustomerProfileDto
    {
        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string NickName { get; set; }

        public string JoinDate { get; set; }

        public long? UserId { get; set; }

        public string UserName { get; set; }

        public string SsoId { get; set; }

        public bool? RegisteredInSayyah { get; set; }
    }
}