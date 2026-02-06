using System.Collections.Generic;

namespace Test.Unit.Mediators.Cbi.Mana.CardModify.Models.SubModels
{
    public class SuccessResultResponseTest
    {
        public string Trace { get; set; }
    }
    public class UnsuccessResultResponseTest
    {
        public string Code { get; set; }
        public string Param { get; set; }
        public List<object> Values { get; set; }
        public string Description { get; set; }
    }
}
