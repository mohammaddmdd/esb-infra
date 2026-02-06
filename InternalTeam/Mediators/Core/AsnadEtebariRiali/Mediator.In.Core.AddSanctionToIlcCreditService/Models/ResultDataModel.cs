namespace Mediator.In.Core.AddSanctionToIlcCreditService.Models
{
    public class ResultDataModel
    {
        public string SanctionSerial { get; set; }

        public static ResultDataModel Create(string sanctionserial)
        {

            return string.IsNullOrEmpty(sanctionserial) ? null : new ResultDataModel()
            {
                SanctionSerial = sanctionserial
            };
        }
    }
}
