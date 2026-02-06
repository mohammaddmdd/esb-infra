using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Core.Ftp.SamBankBajeList.Models
{
    public class OutputRequest
    {
        public string ConnectionName { get; set; }
        public string Host { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string Path { get; set; }
        public string FileName { get; set; }
        public string Content { get; set; }
        public bool? KeepAlive { get; set; }
        public int? ConnectionLimit { get; set; }
        public double? ReadWriteTimeout { get; set; }

        public static OutputRequest Create(string connectionName, string path,string fileName, double readWriteTimeout, string content)
        {
            return new OutputRequest
            {
                ConnectionName = connectionName,
                Path = path,
                FileName=fileName,
                Content = content,
                ReadWriteTimeout = readWriteTimeout
            };
        }
    }
}
