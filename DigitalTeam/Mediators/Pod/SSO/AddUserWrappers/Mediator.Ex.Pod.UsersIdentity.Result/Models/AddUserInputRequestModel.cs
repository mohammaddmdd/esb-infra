namespace Mediator.Ex.Pod.UsersIdentity.Result.Models
{
    public class AddUserInputRequest
    {
        public string PreferredUsername { get; set; }

        public string GivenName { get; set; }

        public string FamilyName { get; set; }

        public string Email { get; set; }

        public string PhoneNumber { get; set; }

        public string Referrer { get; set; }

        public string ReferrerType { get; set; }

        public string ClientMetadata { get; set; }

        public string UserMetadata { get; set; }

        public string Verify { get; set; }

        public string CreatorIdentity { get; set; }

        public string CreatorType { get; set; }

        public string NationalCode { get; set; }

        public static AddUserInputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            return new AddUserInputRequest()
            {
                Verify = inputRequest.Verify,
                ClientMetadata = inputRequest.ClientMetadata,
                CreatorIdentity = inputRequest.CreatorIdentity,
                CreatorType = inputRequest.CreatorType,
                Email = inputRequest.Email,
                FamilyName = inputRequest.FamilyName,
                GivenName = inputRequest.GivenName,
                NationalCode = inputRequest.NationalCode,
                PhoneNumber = inputRequest.PhoneNumber,
                PreferredUsername = inputRequest.PreferredUsername,
                Referrer = inputRequest.Referrer,
                ReferrerType = inputRequest.ReferrerType,
                UserMetadata = inputRequest.UserMetadata
            };
        }
    }
}