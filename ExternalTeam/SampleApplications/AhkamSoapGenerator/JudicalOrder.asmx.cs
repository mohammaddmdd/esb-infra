using AhkamSoapGenerator.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Services;
using System.Xml;
using System.Xml.Serialization;

namespace AhkamSoapGenerator
{
    /// <summary>
    /// Summary description for JudicalOrder
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    // [System.Web.Script.Services.ScriptService]
    public class JudicalOrder : WebService
    {

        [WebMethod]
        public AccountInquiryResult AccountInquiry(int Organization, string LetterNumber, string AccountNumber, int PersonType, string PersonCode, bool IsReal)
        {
            return new AccountInquiryResult();
        }

        [WebMethod]
        public void AccountBlock(int Organization, string LetterNumber, string AccountNumber, int PersonType, string PersonCode, decimal BlockAmount, string DueDate, bool IsReal)
        {
            try
            {
                throw new Exception();
            }
            catch (Exception ex)
            {                
                Context.Response.Write(FailedResult.CreateSOAP());
                Context.Response.ContentType = "text/xml";
                Context.Response.StatusCode = 400;               
            }
        }

        [WebMethod]
        public void AccountUnBlock(int Organization, string LetterNumber, string AccountNumber, int PersonType, string PersonCode, bool IsReal)
        {
            try
            {
                throw new Exception();
            }
            catch (Exception ex)
            {
                Context.Response.Write(FailedResult.CreateSOAP());
                Context.Response.ContentType = "text/xml";
                Context.Response.StatusCode = 400;
            }
        }

        [WebMethod]
        public FailedResult FailedJudicalOrder()
        {
            return new FailedResult();
        }
    }
}
