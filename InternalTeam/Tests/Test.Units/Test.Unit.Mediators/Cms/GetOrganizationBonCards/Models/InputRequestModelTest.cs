using System;
using System.Collections.Generic;
using System.Text;

namespace Test.Unit.Mediators.Cms.GetOrganizationBonCards.Models
{
    public class InputRequestModelTest
    {
        public string CustomerNumber { get; set; }
        public long? OrganizationId { get; set; }
        public string CardNumber { get; set; }
        public string IssueDateFrom { get; set; }
        public string IssueDateTo { get; set; }
        public int? CardState { get; set; }
        public int? FirstResult { get; set; }
        public int? MaxResult { get; set; }
    }
}
