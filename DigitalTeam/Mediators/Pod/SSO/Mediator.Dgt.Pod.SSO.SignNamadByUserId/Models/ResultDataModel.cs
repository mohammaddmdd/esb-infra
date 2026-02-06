namespace Mediator.Dgt.Pod.SSO.SignNamadByUserId.Models
{
    public class ResultData
    {
        public string ReferenceNumber { get; set; }

        public string KeyId { get; set; }

        public string Identifier { get; set; }

        public string Signature { get; set; }

        public string SignAlgorithm { get; set; }

        public string ExpireTime { get; set; }

        public static ResultData Create(Response response, string referenceNumber)
        {
            if (response == null && referenceNumber == null)
                return null;

            return new ResultData()
            {
                ReferenceNumber = referenceNumber,
                ExpireTime = response.ExpireTime,
                Identifier = response.Identifier,
                KeyId = response.KeyId,
                SignAlgorithm = response.SignAlgorithm,
                Signature = response.Signature
            };
        }
    }
}