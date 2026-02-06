using System;
using IPG.CommonLibrary;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace IPG.Gateway.SwitchMessages
{
    public class PreferredAccountRM : ReturnMessage
    {

        public new static ReturnMessage FromXML(string value)
        {
            try
            {
                PreferredAccountRM result = Serializer.DeserializeObject<PreferredAccountRM>(value);
                return result;
            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Error(ex, "Deserilizing Object");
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
