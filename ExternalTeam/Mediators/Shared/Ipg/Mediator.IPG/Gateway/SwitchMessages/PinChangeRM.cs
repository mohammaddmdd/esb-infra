using System;
using IPG.CommonLibrary;

namespace IPG.Gateway.SwitchMessages
{
    public class PINChangeRM : ReturnMessage
    {
        public new static ReturnMessage FromXML(string value)
        {
            try 
            {
                PINChangeRM result = Serializer.DeserializeObject<PINChangeRM>(value);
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
