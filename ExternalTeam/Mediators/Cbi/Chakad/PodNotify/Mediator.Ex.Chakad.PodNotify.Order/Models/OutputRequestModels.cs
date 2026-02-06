namespace Mediator.Ex.Chakad.PodNotify.Order.Models
{
    public class OutputRequest
    {
        public string NationalCode { get; set; }

        public string SayadNumber { get; set; }

        public static OutputRequest Create(string nationalCode, string sayadNumber)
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
