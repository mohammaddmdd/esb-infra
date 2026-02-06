using System;
using System.Collections.Generic;
using System.Text;

namespace Simulator.Shared.Models.EncryptionModels
{
    public class OtpRequestV2
    {
        public DigitalEnvelope encOtpRequestData { get; set; }
    }

    public class OtpRequestV1
    {
        public DigitalEnvelope encCardInfo { get; set; }
    }
    public class ManaRequest
    {
        public DigitalEnvelope encCardInfo { get; set; }
    }
}
