using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Ex.Dgt.Ahkam.AccountInquiry.Result.Models
{
    public class OutputRequest
    {        
        public string Iban { get; set; }
        public string Offset { get; set; }
        public string Size { get; set; }

        internal static OutputRequest Create(InputRequest inputRequest,string offset,string size )
        {
            if (inputRequest == null) return null;

            return new OutputRequest
            {                
                Iban = inputRequest.AccountNumber,               
                Offset = offset,
                Size = size,
            };
        }
    }
}
