using System;
using IPG.CommonLibrary;

namespace IPG.Gateway.SwitchMessages
{
    public class Pin1ChangeWithPhysicalCardRM : ReturnMessage
    {
        public new static ReturnMessage FromXML(string value)
        {
            try
            {
                Pin1ChangeWithPhysicalCardRM result = Serializer.DeserializeObject<Pin1ChangeWithPhysicalCardRM>(value);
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
