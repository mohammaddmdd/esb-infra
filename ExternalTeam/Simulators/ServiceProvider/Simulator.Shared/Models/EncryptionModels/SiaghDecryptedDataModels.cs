

namespace Simulator.Shared.Models.EncryptionModels
{
    public class SiaghDecryptedData
    {
        public TransferMessageForEncrypt EncryptedData { get; set; }
        public string PublicKey { get; set; }
        public string PrivateKey { get; set; }
    }
}
