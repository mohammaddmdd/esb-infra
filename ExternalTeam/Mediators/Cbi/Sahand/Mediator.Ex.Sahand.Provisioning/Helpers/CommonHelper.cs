
using Newtonsoft.Json;
using Microsoft.Extensions.Logging;
using Mediator.Ex.Sahand.Provisioning.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;

namespace Mediator.Ex.Sahand.Provisioning.Helpers
{
    public static class CommonHelper
    {
        public static string ConvertObjectToHex(object obj, ILogger logger)
        {
            try
            {
                var objTobytes = System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(obj);
                var hex = Convert.ToHexString(objTobytes);
                return hex;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw;
            }
            
        }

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
