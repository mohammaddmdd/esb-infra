namespace Mediator.In.SSO.SearchDigitalSignature.Models
{
    public class ResultDataModel
    {
        public string Signature { get; set; }

        public List<ResulSigner> Signs { get; set; }


        public static ResultDataModel Create(ResponseModel response)
        {
            if (response == null)
                return null;

            return new ResultDataModel
            {
                Signature = response.Signature,
                Signs = response.Signs?.Select(x => new ResulSigner
                {
                    RequestId = x.RequestId,
                    Owner = x.Owner,
                    Holder = x.Holder,
                    Provider = x.Provider,
                    CertificateProfileTypeId = x.CertificateProfileTypeId,
                    CertificateAlias = x.CertificateAlias,
                    MobileNumber = x.MobileNumber,
                    CertificateType = x.CertificateType,
                    Required = x.Required,
                    SignState = x.SignState,
                    CreateDate = x.CreateDate,
                    LastStateDate = x.LastStateDate,
                    DataToBeSigned = x.DataToBeSigned,
                    DataToBeDisplayed = x.DataToBeDisplayed,
                    CmsMode = x.CmsMode,
                    HashAlgorithm = x.HashAlgorithm,
                    MediaType = x.MediaType,
                    RazProfile = x.RazProfile,
                    Params = x.Params
                }).ToList()
            };
        }

        public class ResulSigner
        {
            public string RequestId { get; set; }
            public string Owner { get; set; }
            public string Holder { get; set; }
            public string Provider { get; set; }
            public string CertificateProfileTypeId { get; set; }
            public string CertificateAlias { get; set; }
            public string MobileNumber { get; set; }
            public string CertificateType { get; set; }
            public bool? Required { get; set; }
            public string SignState { get; set; }
            public string CreateDate { get; set; }
            public string LastStateDate { get; set; }
            public string DataToBeSigned { get; set; }
            public string DataToBeDisplayed { get; set; }
            public string CmsMode { get; set; }
            public string HashAlgorithm { get; set; }
            public string MediaType { get; set; }
            public string RazProfile { get; set; }
            public Dictionary<string, string> Params { get; set; }
        }
    }
}