using System.Collections.Generic;

namespace Mediator.Ex.IranianRanking.BlockedContract.Models
{
    public class OutputRequest
    {
        public string BlockedDateFrom { get; set; }

        public string BlockedDateTo { get; set; }

        public string TypeOfFinancing { get; set; }

        public string ContractNumber { get; set; }

        public int? PageSize { get; set; }

        public int? Page { get; set; }

        public static Dictionary<string, string> Create(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var outputDictionary = new Dictionary<string, string>();

            if (!string.IsNullOrWhiteSpace(inputRequest.BlockedDateFrom))
                outputDictionary.Add(nameof(BlockedDateFrom), inputRequest.BlockedDateFrom);

            if (!string.IsNullOrWhiteSpace(inputRequest.BlockedDateTo))
                outputDictionary.Add(nameof(BlockedDateTo), inputRequest.BlockedDateTo);

            if (!string.IsNullOrWhiteSpace(inputRequest.TypeOfFinancing))
                outputDictionary.Add(nameof(TypeOfFinancing), inputRequest.TypeOfFinancing);

            if (!string.IsNullOrWhiteSpace(inputRequest.ContractNumber))
                outputDictionary.Add(nameof(ContractNumber), inputRequest.ContractNumber);

            if (inputRequest.PageSize != null)
                outputDictionary.Add(nameof(PageSize), inputRequest.PageSize.ToString());

            if (inputRequest.Page != null)
                outputDictionary.Add(nameof(Page), inputRequest.Page.ToString());

            return outputDictionary;
        }
    }

}