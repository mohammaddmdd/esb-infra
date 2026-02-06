
using System.Collections.Generic;

namespace Mediator.Ex.IranianRanking.BlockedPerson.Models
{
    public class OutputRequest
    {
        public string BlockedDateFrom { get; set; }

        public string BlockedDateTo { get; set; }

        public string PersonType { get; set; }

        public string NationalCode { get; set; }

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

            if (!string.IsNullOrWhiteSpace(inputRequest.PersonType))
                outputDictionary.Add(nameof(PersonType), inputRequest.PersonType);

            if (!string.IsNullOrWhiteSpace(inputRequest.NationalCode))
                outputDictionary.Add(nameof(NationalCode), inputRequest.NationalCode);

            if (inputRequest.PageSize != null)
                outputDictionary.Add(nameof(PageSize), inputRequest.PageSize.ToString());

            if (inputRequest.Page != null)
                outputDictionary.Add(nameof(Page), inputRequest.Page.ToString());

            return outputDictionary;
        }
    }

}
