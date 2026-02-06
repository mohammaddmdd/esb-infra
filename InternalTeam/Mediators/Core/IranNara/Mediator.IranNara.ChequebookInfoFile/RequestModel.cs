using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.IranNara.ChequebookInfoFile
{
    public class RequestModel
    {
        public string branchCode { get; set; }
        public List<ChequeBookInfo> chequeBookInfos { get; set; }
    }   
    public class ChequeBookInfo
    {
        public string requestCode { get; set; }
        public List<ChequeSheet> chequeSheets { get; set; }
    }
    public class ChequeSheet
    {
        public string seri { get; set; }
        public string serial { get; set; }
        public string sayadSerial { get; set; }
    }
}
