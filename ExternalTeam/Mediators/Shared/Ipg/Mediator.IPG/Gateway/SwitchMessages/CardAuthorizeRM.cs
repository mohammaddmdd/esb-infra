using IPG.CommonLibrary;
using System;

namespace IPG.Gateway.SwitchMessages
{
    public class CardAuthorizeRM :ReturnMessage
    {
        public new static ReturnMessage FromXML(string value)
        {
            try
            {
                CardAuthorizeRM result = Serializer.DeserializeObject<CardAuthorizeRM>(value);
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