using Test.Unit.Mediators.Cbi.Samat.GetTraceCD.Models.SubModels;

namespace Test.Unit.Mediators.Cbi.Samat.GetTraceCD.Models
{
    public class InputRequestTest
    {
        public string bankCode { get; set; }
        public string shobeCode { get; set; }
        public Customer customer { get; set; }
        public string exceptionFlag { get; set; }
        public string maliatEstNo { get; set; }
        public string orginalAmount { get; set; }
        public string nerkhArz { get; set; }
    }    
}
