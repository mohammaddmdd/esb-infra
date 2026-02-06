using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.In.Core.SendDigitalChequeBookRequest.Models
{
    public class OutputRequest
    {
        public static string Create(string requestCode, string signature, string username, string password, string ip, string currentBranch)
        {
            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
<list>
    <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"" addressmode=""relative"" basedir=""/resources/service_patterns/v1"">
        <usecase name=""send-digital-cheque-book-request"" subsystem=""cheque"" pattern=""send-digital-cheque-book-request.txt"">
            <request no=""1"">
                <parameter type=""constant"" key=""requestCode"" value=""{requestCode}""/>
                <parameter type=""constant"" key=""sign"" value=""{signature}""/>
            </request>
        </usecase>
    </usecases>
</list>";
        }
    }
}

