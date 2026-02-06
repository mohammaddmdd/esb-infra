using System.Data;
using Fanap.IPG.Common;

namespace IPG.CommonLibrary.InfoObject
{
    public class ActionResult
    {
        public bool IsSuccess { get; set; }
        public object ResultData { get; set; }
        public object[] ObjArray { get; set; }
        public string Message { get; set; }
        public int SeqNumber { get; set; }
        public long RefrenceNumber { get; set; }
        public string TransDate { get; set; }
        public MessageResult Result { get; set; }
        public DataSet ResultLists { get; set; }
        public ActionResult()
        {
            IsSuccess = false;
            Message = "";
        }
    }

   
}
