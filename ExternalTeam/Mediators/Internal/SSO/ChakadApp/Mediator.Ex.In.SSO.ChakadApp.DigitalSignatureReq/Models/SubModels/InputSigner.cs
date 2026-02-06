namespace Mediator.Ex.In.SSO.ChakadApp.DigitalSignatureReq.Models.SubModels
{
    public class InputSigner
    {
        public string Owner { get; set; }

        public string Holder { get; set; }

        public string Provider { get; set; }

        public string CertificateProfileTypeId { get; set; }

        public string CertificateAlias { get; set; }

        public string MobileNumber { get; set; }

        public string CertificateType { get; set; }

        public bool? Required { get; set; }
    }
}
