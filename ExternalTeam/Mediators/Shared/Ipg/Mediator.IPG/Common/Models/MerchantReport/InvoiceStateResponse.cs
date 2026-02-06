using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fanap.IPG.Common.Models.MerchantReport
{
    public class InvoiceStateResponse
    {
        public string InvoiceState   {get;set;}
        public string InvoiceNumber  {get;set;}
        public string InvoiceDate    {get;set;}
        public string MerchantCode   {get;set;}
        public string TerminalCode   {get;set;}
    }
}
