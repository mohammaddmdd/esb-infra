using System;
using System.IO;
using Newtonsoft.Json;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using Mediator.Ex.Sahand.TokenKeyReplenishment.Models.SubModels;

namespace Mediator.Ex.Sahand.TokenKeyReplenishment.Helpers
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
