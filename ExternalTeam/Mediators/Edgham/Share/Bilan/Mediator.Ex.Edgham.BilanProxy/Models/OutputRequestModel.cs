using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.Edgham.BilanProxy.Models
{
    public class OutputRequestModel
    {
        public string Ip { get; set; }
        public List<FilteredBilan> Bilans { get; set; }
        public string BranchCode { get; set; }
        public string DateBilan { get; set; }

        internal static OutputRequestModel SetByBankCode(InputRequest inputRequest, int bankCode)
        {
            if (inputRequest == null)
                return null;

            return new OutputRequestModel
            {
                Ip = inputRequest.Ip,
                BranchCode = inputRequest.BranchCode,
                DateBilan = inputRequest.DateBilan,
                Bilans = inputRequest.Bilans.Where(b => b.BankCode == bankCode).Select(FilteredBilan.Set).ToList()
            };
        }
    }

    public class FilteredBilan
    {
        public string BilanCode { get; set; }
        public string Amount { get; set; }
        public string Arz { get; set; }

        internal static FilteredBilan Set(Bilan model)
        {
            return model == null ? null : new FilteredBilan { BilanCode = model.BilanCode, Amount = model.Amount, Arz = model.Arz };
        }
    }
}
