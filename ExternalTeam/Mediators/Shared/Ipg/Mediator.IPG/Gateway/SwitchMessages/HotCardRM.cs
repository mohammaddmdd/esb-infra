using System;
using IPG.CommonLibrary;

namespace IPG.Gateway.SwitchMessages
{
    public class HotCardRM : ReturnMessage
    {
        public new static ReturnMessage FromXML(string value)
        {
            try
            {
                HotCardRM result = Serializer.DeserializeObject<HotCardRM>(value);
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
