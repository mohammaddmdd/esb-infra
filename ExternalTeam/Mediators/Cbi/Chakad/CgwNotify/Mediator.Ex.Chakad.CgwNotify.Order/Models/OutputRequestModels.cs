

namespace Mediator.Ex.Chakad.CgwNotify.Order.Models
{
    public class OutputRequest
    {
        public string NationalCode { get; set; }

        public string SayadNumber { get; set; }

        public string Message { get; set; }

        public int? RsCode { get; set; }

        public static OutputRequest CreateFromCgwNotif(InputRequest inputRequest)
        {
            if (string.IsNullOrWhiteSpace(inputRequest.NationalCode) || string.IsNullOrWhiteSpace(inputRequest.SayadNumber))
                return null;

            return new OutputRequest
            {
                NationalCode = inputRequest.NationalCode,
                SayadNumber = inputRequest.SayadNumber,
                Message = inputRequest.Message,
                RsCode = inputRequest.RsCode,
            };
        }

        public static OutputRequest CreateFromCoreNotif(string nationalCode, string sayadNumber)
        {
            if (string.IsNullOrWhiteSpace(nationalCode) || string.IsNullOrWhiteSpace(sayadNumber))
                return null;

            return new OutputRequest
            {
                NationalCode = nationalCode,
                SayadNumber = sayadNumber
            };
        }
    }
}
