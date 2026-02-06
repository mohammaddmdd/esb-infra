namespace Test.Unit.Mediators.Core.AsnadEtebariRiali.AddSanctionToIlcCreditService.Models
{
    public class ResultDataModelTest
    {
        public string SanctionSerial { get; set; }

        public static ResultDataModelTest Create(string sanctionserial)
        {

            return string.IsNullOrEmpty(sanctionserial) ? null : new ResultDataModelTest()
            {
                SanctionSerial = sanctionserial
            };
        }
    }
}
