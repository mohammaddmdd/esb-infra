using Newtonsoft.Json;

namespace Mediator.Edgham.TosanValidatePin.Models
{
    public class OutputRequest
    {
        [JsonProperty("encryptedPan")]
        public string EncryptedPan { get; set; }

        [JsonProperty("pinblockInfo")]
        public TosanPinblockInfo PinblockInfo { get; set; }

        [JsonProperty("pinOffset")]
        public string PinOffset { get; set; }

        [JsonProperty("cardCIIN")]
        public string CardCIIN { get; set; }

        [JsonProperty("cardCRNO")]
        public string CardCRNO { get; set; }

        public static OutputRequest Set(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            return new OutputRequest()
            {
                CardCIIN = inputRequest.CardCIIN,
                CardCRNO = inputRequest.CardCRNO,
                EncryptedPan = inputRequest.EncryptedPan,
                PinblockInfo = TosanPinblockInfo.Set(inputRequest.PinblockInfo),
                PinOffset = inputRequest.PinOffset
            };
        }
    }

    public class TosanPinblockInfo
    {
        [JsonProperty("encryptedPinBlock")]
        public string EncryptedPinBlock { get; set; }

        [JsonProperty("pinBlockSize")]
        public int PinBlockSize { get; set; }

        [JsonProperty("pinBlockFormat")]
        public string PinBlockFormat { get; set; }

        [JsonProperty("cipherPadding")]
        public string CipherPadding { get; set; }

        [JsonProperty("cipherMode")]
        public string CipherMode { get; set; }

        [JsonProperty("cipherAlgorithm")]
        public string CipherAlgorithm { get; set; }

        public static TosanPinblockInfo Set(PinblockInfo pinblockInfo)
        {
            if (pinblockInfo == null)
                return null;

            return new TosanPinblockInfo()
            {
                CipherAlgorithm = pinblockInfo.CipherAlgorithm,
                CipherMode = pinblockInfo.CipherMode,
                CipherPadding = pinblockInfo.CipherPadding,
                EncryptedPinBlock = pinblockInfo.EncryptedPinBlock,
                PinBlockFormat = pinblockInfo.PinBlockFormat,
                PinBlockSize = pinblockInfo.PinBlockSize
            };
        }
    }
}
