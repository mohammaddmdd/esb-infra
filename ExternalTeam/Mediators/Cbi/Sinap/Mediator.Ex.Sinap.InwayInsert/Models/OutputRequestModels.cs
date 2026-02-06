using Newtonsoft.Json.Linq;
using Mediator.Ex.Sinap.InwayInsert.Helpers;

namespace Mediator.Ex.Sinap.InwayInsert.Models
{
    public class OutputRequest
    {
        public static string Create(string body, InputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;

            var jsonObject =  JObject.Parse(body.ToLower());
            var sinapXml = Generator.GenerateXml(jsonObject, inputRequest);

            return sinapXml;
        }
    }
}
