using System.Text;

namespace Mediator.ShahkarPlus.Models
{
    public class OutputRequest
    {
        public static string Set(InputRequest request)
        {
            if (request == null)
                return null;

            var builder = new StringBuilder("{");

            if (request.RequestId == null)
                builder.Append("\"requestId\":null,");
            else
                builder.Append($"\"requestId\":\"{request.RequestId}\",");

            if (request.ServiceNumber == null)
                builder.Append("\"serviceNumber\":null,");
            else
                builder.Append($"\"serviceNumber\":\"{request.ServiceNumber}\",");

            builder.Append($"\"serviceType\":{request.ServiceType},");
            builder.Append($"\"identificationType\":{request.IdentificationType},");

            if (request.IdentificationNo == null)
                builder.Append("\"identificationNo\":null,");
            else
                builder.Append($"\"identificationNo\":\"{request.IdentificationNo}\",");

            if (request.Value1 == null)
                builder.Append("\"Value1\":null,");
            else
                builder.Append($"\"Value1\":\"{request.Value1}\",");

            if (request.Value2 == null)
                builder.Append("\"Value1\":null,");
            else
                builder.Append($"\"Value1\":\"{request.Value2}\",");

            if (request.Value3 == null)
                builder.Append("\"Value1\":null,");
            else
                builder.Append($"\"Value1\":\"{request.Value3}\",");

            if (request.Value4 == null)
                builder.Append("\"Value1\":null,");
            else
                builder.Append($"\"Value1\":\"{request.Value4}\",");

            if (request.Value5 == null)
                builder.Append("\"Value1\":null,");
            else
                builder.Append($"\"Value1\":\"{request.Value5}\",");

            if (request.Value6 == null)
                builder.Append("\"Value1\":null");
            else
                builder.Append($"\"Value1\":\"{request.Value6}\"");

            builder.Append("}");

            return builder.ToString();
        }
    }
}
