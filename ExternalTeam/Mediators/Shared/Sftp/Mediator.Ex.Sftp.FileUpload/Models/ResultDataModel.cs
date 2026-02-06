using System;
using System.Text;
using System.Collections.Generic;

namespace Mediator.Ex.Sftp.FileUpload.Models
{
    public class ResultData
    {
        public string UploadPath { get; set; }
        public List<string> UploadFileNames { get; set; }

        public static ResultData Set(string path, List<string> fileNames)
        {
            return new ResultData
            {
                UploadPath = path,
                UploadFileNames = fileNames
            };
        }
    }
}
