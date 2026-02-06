using System.Text;

namespace Mediator.In.Core.SearchLoanIB1.Models
{
    public class OutputRequestModel
    {
        public static string Create(InputRequestModel inputRequest, string username, string password, string ip, string currentBranch)
        {
            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
<list version=""2"">
<usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
<usecase name=""search-loan-ib-1"">
<parameter key=""customerNumber"" value=""{inputRequest.CustomerNumber}"" type=""constant""/>
<parameter key=""fromDate"" value=""{inputRequest.FromDate}"" type=""constant""/>
<parameter key=""toDate"" value=""{inputRequest.ToDate}"" type=""constant"" />
<parameter key=""fileNumber"" value=""{inputRequest.FileNumber}"" type=""constant""/>
<parameter key=""firstIndex"" value=""{inputRequest.FirstIndex}"" type=""constant""/>
<parameter key=""maxCount"" value=""{inputRequest.MaxCount}"" type=""constant""/>
<parameter key=""userGroup"" value = ""{(inputRequest.UserGroup != null ? inputRequest.UserGroup.ToString() : "")}""/>
<parameter key=""loanTypeCode"" value=""{inputRequest.LoanTypeCode}"" type=""constant""/>
<parameter key=""statusCode"" value=""{inputRequest.StatusId}"" type=""constant""/>
<parameter key=""effectiveDate"" value=""{inputRequest.EffectiveDate}"" type=""constant""/>
<parameter key=""manualId"" value=""{inputRequest.ManualId}"" type=""constant""/>
{AddBranchGroupCode(inputRequest.BranchGroupCode)}
</usecase>
</usecases>
</list>";
        }
        private static string AddBranchGroupCode(string branchGroupCode)
        {
            var optionalTags = new StringBuilder();

            if (!string.IsNullOrWhiteSpace(branchGroupCode))
                optionalTags.Append($@"<parameter key=""branchGroupCode"" value=""{branchGroupCode}"" type=""constant""/>");

            return optionalTags.ToString();
        }
    }
}
