using System.Text;

namespace Mediator.Ex.PodIpg.LoanPlanList.Models
{
    public class OutputRequest
    {
        public static string CreateUrl(InputRequest inputRequest)
        {
            var sb = new StringBuilder();

            if (!string.IsNullOrEmpty(inputRequest.Id))
                sb.Append($"id={inputRequest.Id}&");

            if (!string.IsNullOrEmpty(inputRequest.Name))
                sb.Append($"name={inputRequest.Name}&");

            if (!string.IsNullOrEmpty(inputRequest.Active))
                sb.Append($"active={inputRequest.Active}&");

            if (!string.IsNullOrEmpty(inputRequest.CreateDateFrom))
                sb.Append($"createDateFrom={inputRequest.CreateDateFrom}&");

            if (!string.IsNullOrEmpty(inputRequest.CreateDateTo))
                sb.Append($"createDateTo={inputRequest.CreateDateTo}&");

            if (!string.IsNullOrEmpty(inputRequest.Creator))
                sb.Append($"creator={inputRequest.Creator}&");

            if (!string.IsNullOrEmpty(inputRequest.GrantorId))
                sb.Append($"grantorId={inputRequest.GrantorId}&");

            if (!string.IsNullOrEmpty(inputRequest.ContractId))
                sb.Append($"contractId={inputRequest.ContractId}&");

            if (!string.IsNullOrEmpty(inputRequest.InterestRate))
                sb.Append($"interestRate={inputRequest.InterestRate}&");

            if (!string.IsNullOrEmpty(inputRequest.Useable))
                sb.Append($"useable={inputRequest.Useable}&");

            if (!string.IsNullOrEmpty(inputRequest.CardAccountGroupCode))
                sb.Append($"cardAccountGroupCode={inputRequest.CardAccountGroupCode}&");

            sb.Append($"offset={inputRequest.Offset}&");
            sb.Append($"size={inputRequest.Size}&");

            return sb.ToString().TrimEnd('&');
        }
    }
}
