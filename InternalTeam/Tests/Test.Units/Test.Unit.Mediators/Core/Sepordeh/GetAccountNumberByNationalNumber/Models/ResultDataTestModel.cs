using System;
using System.Collections.Generic;
using System.Text;

namespace Test.Unit.Mediators.Core.Sepordeh.GetAccountNumberByNationalNumber.Models
{
    public class DepositListTest
    {
        public List<string> String { get; set; }

        public static DepositListTest Create(CustomerDepositListVO response)
        {
            return new DepositListTest()
            {
                String = response.DepositList.String,
            };
        }
    }
}
