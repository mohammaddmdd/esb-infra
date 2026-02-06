using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.In.BCP.InquiryTypeList.Models
{
    internal class OutputRequestModel
    {
        public List<string> Iban { get; set; }


        public static OutputRequestModel Create(List<string> iban)
        {
            return new OutputRequestModel()
            {
                Iban = iban
            }; 
        }

    }
}
