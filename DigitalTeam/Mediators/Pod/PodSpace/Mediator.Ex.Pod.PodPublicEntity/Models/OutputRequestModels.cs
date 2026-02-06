using System.Text;

namespace Mediator.Ex.Pod.PodPublicEntity.Models
{

    public class OutputRequest
    {
        public static string CreateUrl(InputRequest inputRequest)
        {
            var sb = new StringBuilder($"/{inputRequest.Hash}/public?expiration={inputRequest.Expiration}&");

            if (!string.IsNullOrEmpty(inputRequest.Password))
                sb.Append($"password={inputRequest.Password}&");
            if (inputRequest.UniqueLink != null)
                sb.Append($"uniqueLink={inputRequest.UniqueLink}&");

            return sb.ToString().TrimEnd('&');
        }
    }
}
