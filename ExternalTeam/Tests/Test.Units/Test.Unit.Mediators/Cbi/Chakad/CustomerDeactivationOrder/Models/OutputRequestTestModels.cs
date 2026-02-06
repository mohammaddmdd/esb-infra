
namespace Test.Unit.Mediators.Cbi.Chakad.CustomerDeactivationOrder.Models
{
    public class OutputRequestTest
    {
        public string NationalCode { get; set; }
        public static OutputRequestTest Create(string nationalCode)
        {
            if (nationalCode == null) return null;
            return new OutputRequestTest
            {
                NationalCode = nationalCode,
            };
        }
    }
}
