namespace Simulator.Shared.Interfaces
{
    public interface ISwitchTripleDesCryptography
    {
        byte[] Encrypt(byte[] dataToEncrypt);
        string Decrypt(byte[] dataToDecrypt);
    }
}
