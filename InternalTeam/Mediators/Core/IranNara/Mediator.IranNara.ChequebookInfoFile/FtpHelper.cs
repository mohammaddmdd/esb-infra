using System;
using System.IO;
using System.Net;

namespace Mediator.IranNara.ChequebookInfoFile
{
    public class FtpHelper
    {
        public static bool UploadFile(IFtpModel model)
        {
            
            bool result=false;
            var request = (FtpWebRequest)WebRequest.Create(model.Host);
            request.Method = WebRequestMethods.Ftp.UploadFile;
            request.Credentials = new NetworkCredential(model.UserName, model.Password);
            request.ContentLength = model.Content.Length;
            try
            {
                using (Stream requestStream = request.GetRequestStream())
                {
                    requestStream.Write(model.Content, 0, model.Content.Length);
                }
                using (var response = (FtpWebResponse)request.GetResponse())
                {
                    result = response.StatusCode == FtpStatusCode.ClosingData;
                }
            }
            catch (Exception ex)
            {
                throw;
            }
            return result;
        }
    }

}
