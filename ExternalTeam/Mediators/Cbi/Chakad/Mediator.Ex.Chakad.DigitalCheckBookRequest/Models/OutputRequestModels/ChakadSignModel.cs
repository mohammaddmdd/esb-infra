using Mediator.Ex.Chakad.DigitalCheckBookRequest.Models.InputRequestModels;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Ex.Chakad.DigitalCheckBookRequest.Models.OutputRequestModels
{
    public class ChakadSign
    {
        [JsonProperty("cms")]
        public string Cms { get; set; }

        [JsonProperty("signingStatus")]
        public int SigningStatus { get; set; }

        [JsonProperty("signerShahabId")]
        public string SignerShahabId { get; set; }

        [JsonProperty("tokenType")]
        public int TokenType { get; set; }

        [JsonProperty("signerOrganizationShahabId")]
        public string SignerOrganizationShahabId { get; set; }

        [JsonProperty("legalStamp")]
        public int LegalStamp { get; set; }

        [JsonProperty("signDate")]
        public string SignDate { get; set; }

        internal static ChakadSign Set(Sign sign)
        {
            if (sign == null)
                return null;

            return new ChakadSign()
            {
                Cms = sign.Cms,
                LegalStamp = sign.LegalStamp,
                SignDate = sign.SignDate,
                SignerOrganizationShahabId = sign.SignerOrganizationShahabId,
                SignerShahabId = sign.SignerShahabId,
                SigningStatus = sign.SigningStatus,
                TokenType = sign.TokenType
            };
        }
    }
}
