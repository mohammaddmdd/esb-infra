using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Fanap.IPG.Common.InfoObject
{
    public class CardAction
    {
        public string CardNumber { get; set; }
        public string MaskedCardNumber { get; set; }
        public ActionOnCard ActionOnCard { get; set; }
        public string InvoiceUID { get; set; }
        public string Captcha { get; set; }
        //public string QueryString { get; set; }
    }
}

