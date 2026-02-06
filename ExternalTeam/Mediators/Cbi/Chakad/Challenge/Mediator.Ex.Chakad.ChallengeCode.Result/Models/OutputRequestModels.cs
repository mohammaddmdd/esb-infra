namespace Mediator.Ex.Chakad.ChallengeCode.Result.Models
{
    public class OutputRequest
    {
        public string RequestId { get; set; }
        public string Owner { get; set; }
        public string Holder { get; set; }
        public string CertificateProfileTypeId { get; set; }
        public string ClientId { get; set; }
        public string CertificateAlias { get; set; }
        public string DataToBeSigned { get; set; }
        public string DataToBeDisplayed { get; set; }
        public string CallbackUrl { get; set; }
        /// <summary>
        ///  if the value of this field set "true" and the value of sign exist ==> sign send to "calbackurl"
        /// </summary>
        public bool InstantCallback { get; set; }

        internal static OutputRequest Create(InputRequest inputRequest, string tbs, string displayData, string callbackUrl)
        {
            if (inputRequest == null) return null;
            var hasOrganization = !string.IsNullOrWhiteSpace(inputRequest.OrganizationNationalCode);
            return new OutputRequest
            {
                CallbackUrl = callbackUrl,
                CertificateProfileTypeId = hasOrganization ? "2" : "1",
                ClientId= inputRequest.ClientId,
                DataToBeDisplayed = displayData,
                DataToBeSigned = tbs,
                Holder = inputRequest.CustomerNationalCode,
                Owner = hasOrganization ? inputRequest.OrganizationNationalCode : inputRequest.CustomerNationalCode,
                RequestId = inputRequest.RequestId,
                InstantCallback = true
            };
        }
    }

}
