using Mediator.Ex.Sahand.TokenEnrollment.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace Mediator.Ex.Sahand.TokenEnrollment.Helpers
{
    public class CommonHelper
    {

        public static DigitalEnvelope DeSerializeByteToObject(byte[] param, ILogger logger)
        {
            try
            {
                using (StreamReader sr = new StreamReader(new MemoryStream(param)))
                {
                    var deserializedObj = JsonConvert.DeserializeObject(sr.ReadToEnd(), typeof(DigitalEnvelope));
                    return (DigitalEnvelope)deserializedObj;
                }
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw;
            }
        }
    }
}
