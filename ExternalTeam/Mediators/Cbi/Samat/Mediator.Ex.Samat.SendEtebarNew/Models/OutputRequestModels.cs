
using Newtonsoft.Json.Linq;
using Mediator.Ex.Samat.SendEtebarNew.Helpers;

namespace Mediator.Ex.Samat.SendEtebarNew.Models
{
    public class OutputRequest
    {
        public static string Create(string body, InputRequest inputRequest)
        {
            if (inputRequest is null && !string.IsNullOrWhiteSpace(body))
                return null;

            var jsonObject = !string.IsNullOrWhiteSpace(body) ? JObject.Parse(body.ToLower()) : null;

            var samatXml = Generator.GenerateXml(jsonObject, inputRequest);

            return samatXml;
        }
    }
}
