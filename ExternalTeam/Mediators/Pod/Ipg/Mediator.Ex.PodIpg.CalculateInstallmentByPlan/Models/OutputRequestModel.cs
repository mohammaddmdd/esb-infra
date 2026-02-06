using System.Collections.Generic;
namespace Mediator.Ex.PodIpg.CalculateInstallmentByPlan.Models
{
    public class OutputRequest
    {
        public static Dictionary<string, string> CreateRequest(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var dictionary = new Dictionary<string, string>();

            if (!string.IsNullOrWhiteSpace(inputRequest.Id))
                dictionary.Add("id", inputRequest.Id);




            if (!string.IsNullOrWhiteSpace(inputRequest.ContractId))
                dictionary.Add("contractId", inputRequest.ContractId);

            if (!string.IsNullOrWhiteSpace(inputRequest.PrimaryAmount))
                dictionary.Add("primaryAmount", inputRequest.PrimaryAmount);

            if (!string.IsNullOrWhiteSpace(inputRequest.TotalAmount))
                dictionary.Add("totalAmount", inputRequest.TotalAmount);

            if (!string.IsNullOrWhiteSpace(inputRequest.UserId))
                dictionary.Add("userId", inputRequest.UserId);

            if (!string.IsNullOrWhiteSpace(inputRequest.BreathingPeriodType))
                dictionary.Add("breathingPeriodType", inputRequest.BreathingPeriodType);

            if (!string.IsNullOrWhiteSpace(inputRequest.BreathingPeriodCount))
                dictionary.Add("breathingPeriodCount", inputRequest.BreathingPeriodCount);

            return dictionary;
        }
    }
}
