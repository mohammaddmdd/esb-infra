using System;
using IPG.CommonLibrary;

namespace IPG.Gateway.SwitchMessages
{
    public class DeactivatePin2RM : ReturnMessage
    {
        public new static ReturnMessage FromXML(string value)
        {
            try
            {
                DeactivatePin2RM result = Serializer.DeserializeObject<DeactivatePin2RM>(value);
                return result;
            }
            catch (Exception ex)
            {              
                return null;
            }
        }

        public new static ReturnMessage FromISO(string value)
        {
            throw new NotImplementedException();
        }

        public new static ReturnMessage FromIFX(string value)
        {
            throw new NotImplementedException();
        }       
    }
}