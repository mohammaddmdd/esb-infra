using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Ex.Ftp.UploadFile.Models
{
    public class ResultData
    {
        public string UploadPath { get; set; }
        public string UploadFileName { get; set; }
       
        public static ResultData Set(string path,string fileName)
        {
            return new ResultData
            {
                UploadPath = path,
                UploadFileName = fileName
            };
        }
    }
}
