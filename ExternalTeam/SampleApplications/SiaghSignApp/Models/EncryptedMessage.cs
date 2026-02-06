using System;
using System.Collections.Generic;
using System.Text;

namespace SiaghSignApp.Models
{
    public class EncryptedMessage
    {
        public byte[] EncryptedData;
        public byte[] EncryptedAesKey;
        public byte[] AesIv;
    }
}
