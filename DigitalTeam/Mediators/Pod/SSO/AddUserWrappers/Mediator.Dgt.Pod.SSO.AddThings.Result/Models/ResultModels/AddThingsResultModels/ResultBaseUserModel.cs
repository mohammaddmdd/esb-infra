namespace Mediator.Dgt.Pod.SSO.AddThings.Result.Models.ResultModels.AddThingsResultModels
{
    public abstract class ResultBaseUser
    {
        public string PreferredUsername { get; set; }

        public string GivenName { get; set; }

        public string FamilyName { get; set; }

        public bool? PhoneNumberVerified { get; set; }

        public string Id { get; set; }

        public string Picture { get; set; }

        public bool? EmailVerified { get; set; }

        public bool? NationalCodeVerified { get; set; }

        public bool? SerialVerified { get; set; }

        public bool? PhysicalVerified { get; set; }

        public bool? HasPassword { get; set; }
    }
}