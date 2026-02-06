using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.IranNara.ChequebookInfoFile
{
    public interface IFtpModel
    {
        string Host { get; set; }
        string UserName { get; set; }
        string Password { get; set; }
        string FileName { get; set; }
        byte[] Content { get; set; }
    }
    public class FtpSendModel : IFtpModel
    {
        public string Host { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string FileName { get; set; }
        public byte[] Content { get; set; }

        public FtpSendModel()
        {
        }
        public FtpSendModel(Dictionary<string, string> mediatorOptions, byte[] body)
        {
            FileName = DateTime.Now.ToString("yyyyMMddHHmmssfff") + ".json";
            Host = mediatorOptions["FtpHostPathChequeInfoFile"]+ FileName;
            UserName = mediatorOptions["FtpUserNameChequeInfoFile"];
            Password = mediatorOptions["FtpPasswordChequeInfoFile"];
           
            Content = body;
        }
    }
}
