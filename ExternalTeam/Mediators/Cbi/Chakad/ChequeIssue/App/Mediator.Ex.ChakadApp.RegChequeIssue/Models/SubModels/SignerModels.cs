using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Mediator.Ex.ChakadApp.RegChequeIssue.Shared;
using Mediator.Ex.ChakadApp.RegChequeIssue.Helpers;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Ex.ChakadApp.RegChequeIssue.Models.SubModels
{
    public class InputSigner
    {
        public InputChequeSigner Signer { get; set; }

        public InputSignGrantor SignGrantor { get; set; }

        public int LegalStamp { get; set; }
    }

    public class SignersNationalCodelist
    {
        public string SignerNationalCode { get; set; }
        public string SignGrantorNationalCode { get; set; }
        public int LegalStamp { get; set; }
        public string Idcode { get; set; }
    }

    public class Signers
    {
        [JsonProperty(Required = Newtonsoft.Json.Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;NumericString=>1194")]
        public string Owner { get; set; }

        [JsonProperty(Required = Newtonsoft.Json.Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;NumericString=>1194")]
        public string Holder { get; set; }

        public string Provider { get; set; }

        public string CertificateProfileTypeId { get; set; }

        public string CertificateAlias { get; set; }

        public string MobileNumber { get; set; }

        public string CertificateType { get; set; }

        public bool Required { get; set; }

        public static List<Signers> Set(DispatcherMessage dispatcherMessage, Cheque cheque, List<SignersNationalCodelist> signersNationalCodelists)
        {
            if (cheque == null)
                return null;

            return signersNationalCodelists.Select(s =>
            {
                bool isLegal = s.LegalStamp == 1;

                var cer = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.CertificateType).ToSafeString();
                var provider = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.Provider).ToSafeString();
                var legal = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.Legal).ToSafeString();
                var real = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.Real).ToSafeString();
                var certificateAlias = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.CertificateAlias).ToSafeString();

                return new Signers
                {
                    Owner = cheque.Owner,
                    Holder = cheque.Holder,

                    CertificateType = cer,
                    Required = true,
                    Provider = provider,//"hamoon",//isLegal ? "hamoon" : "internal",
                    CertificateProfileTypeId = isLegal ? legal : real,// "2" : "1",
                    CertificateAlias = certificateAlias,//"hamoon",
                    MobileNumber = null,

                };
            }).ToList();

        }
    }

    public class OutputSigner
    {
        public OutputChequeSigner Signer { get; set; }

        public OutputSignGrantor SignGrantor { get; set; }

        public int LegalStamp { get; set; }

        public static OutputSigner Set(InputSigner inputSigner)
        {
            if (inputSigner == null)
                return null;

            return new OutputSigner()
            {
                Signer = OutputChequeSigner.Set(inputSigner.Signer),
                SignGrantor = OutputSignGrantor.Set(inputSigner.SignGrantor),
                LegalStamp = inputSigner.LegalStamp
            };
        }
    }

    public class InputChequeSigner
    {
        public string Name { get; set; }

        public string IdCode { get; set; }

        public int IdType { get; set; }

        public string ShahabId { get; set; }
    }

    public class InputSignGrantor
    {
        public string Name { get; set; }

        public string IdCode { get; set; }

        public int IdType { get; set; }

        public string ShahabId { get; set; }
    }

    public class OutputChequeSigner
    {
        public string Name { get; set; }

        public string IdCode { get; set; }

        public int IdType { get; set; }

        public string ShahabId { get; set; }

        public static OutputChequeSigner Set(InputChequeSigner inputChequeSigner)
        {
            if (inputChequeSigner == null)
                return null;

            return new OutputChequeSigner()
            {
                Name = inputChequeSigner.Name,
                IdCode = inputChequeSigner.IdCode,
                IdType = inputChequeSigner.IdType,
                ShahabId = inputChequeSigner.ShahabId
            };
        }
    }

    public class OutputSignGrantor
    {
        public string Name { get; set; }

        public string IdCode { get; set; }

        public int IdType { get; set; }

        public string ShahabId { get; set; }

        public static OutputSignGrantor Set(InputSignGrantor inputSignGrantor)
        {
            if (inputSignGrantor == null)
                return null;

            return new OutputSignGrantor()
            {
                Name = inputSignGrantor.Name,
                IdCode = inputSignGrantor.IdCode,
                IdType = inputSignGrantor.IdType,
                ShahabId = inputSignGrantor.ShahabId
            };
        }
    }
}
