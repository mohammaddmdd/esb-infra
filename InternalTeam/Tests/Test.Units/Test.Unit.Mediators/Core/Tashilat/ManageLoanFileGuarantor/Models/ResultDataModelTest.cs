using System;
using System.Collections.Generic;
using System.Text;

namespace Test.Unit.Mediators.Core.Tashilat.ManageLoanFileGuarantor.Models
{

    public class Result
    {
        public string GuarantorName { get; set; }
        public string GuarantorNumber { get; set; }
        public string GuarantorPercent { get; set; }
        public string FileNumber { get; set; }

    }

    public class ResultDataModelTest
    {
        public List<Result> Result { get; set; }
    }
}
