namespace Mediator.In.Core.RejectInquiryForDigitalCheque.Models
{
    public class OutputRequest
    {
        public static string Create(string requestCode, string username, string password, string ip, string currentBranch)
        {
            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
<list>
    <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"" addressmode=""relative""
              basedir=""/resources/service_patterns/v1"">
        <usecase name=""update-reject-inquiry-for-digitalCheque"" subsystem=""cheque""
                 pattern=""update-reject-inquiry-for-digitalCheque.txt"">
            <request no=""1"">
                <parameter type=""constant"" key=""requestCode"" value=""{requestCode}""/>
            </request>
        </usecase>
    </usecases>
</list>";
        }
    }
}
