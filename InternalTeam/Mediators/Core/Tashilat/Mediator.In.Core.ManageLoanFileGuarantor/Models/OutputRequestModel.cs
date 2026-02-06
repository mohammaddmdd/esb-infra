using System.Linq;

namespace Mediator.In.Core.ManageLoanFileGuarantor.Models
{
    public class OutputRequestModel
    {
        public static string Create(InputRequest inputRequest, string username, string password, string ip, string currentBranch)
        {
            string guarantor = inputRequest.Guarantor != null ? string.Join("#", inputRequest.Guarantor) : string.Empty;
            string guarantorPercent = inputRequest.GuarantorPercent != null ? string.Join("#", inputRequest.GuarantorPercent) : string.Empty;

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
<list version=""2"">
    <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
        <usecase name= ""manage-loanFile-guarantor"">
            <parameter key=""fileNumber"" value=""{inputRequest.FileNumber}""/>
            <parameter key=""guarantor"" value=""{guarantor}""/>
<parameter key=""guaranteePercent"" value=""{guarantorPercent}""/>
        </usecase>
    </usecases>
</list>";
        }
    }
}