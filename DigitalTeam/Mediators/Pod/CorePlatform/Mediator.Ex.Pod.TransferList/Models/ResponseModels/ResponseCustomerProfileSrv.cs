using Newtonsoft.Json;

namespace Mediator.Ex.Pod.TransferList.Models.ResponseModels
{
    public class ResponseCustomerProfileSrv
    {
        [JsonProperty("firstName")]
        public string FirstName { get; set; }

        [JsonProperty("lastName")]
        public string LastName { get; set; }

        [JsonProperty("nickName")]
        public string NickName { get; set; }

        [JsonProperty("joinDate")]
        public long? JoinDate { get; set; }

        [JsonProperty("userId")]
        public long? UserId { get; set; }

        [JsonProperty("username")]
        public string UserName { get; set; }

        [JsonProperty("ssoId")]
        public string SsoId { get; set; }

        [JsonProperty("registeredInSayyah")]
        public bool? RegisteredInSayyah { get; set; }
    }
}
