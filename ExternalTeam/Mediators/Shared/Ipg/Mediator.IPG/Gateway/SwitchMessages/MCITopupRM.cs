using System;
using IPG.CommonLibrary;

namespace IPG.Gateway.SwitchMessages
{
    public class MCITopupRM :ReturnMessage
    {
        public new static ReturnMessage FromXML(string value)
        {
            try
            {
                MCITopupRM result = Serializer.DeserializeObject<MCITopupRM>(value);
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
