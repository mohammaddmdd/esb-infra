using System;
using IPG.CommonLibrary;

namespace IPG.Gateway.SwitchMessages
{
    public class TransferToAccountRM:ReturnMessage
    {
        public new static TransferToAccountRM FromXML(string value)
        {
            try
            {
                TransferToAccountRM result = Serializer.DeserializeObject<TransferToAccountRM>(value);
                return result;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public new static ReturnMessage FromISO(string value)
        {
            throw new System.NotImplementedException();
        }

        public new static ReturnMessage FromIFX(string value)
        {
            throw new System.NotImplementedException();
        }
    }
}
