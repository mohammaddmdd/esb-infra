namespace Mediator.In.Core.AddContractAssurance.Models
{
    public class OutputRequestModel
    {
        public static string Create(string username, string password, string ip, string currentBranch, InputRequestModel inputRequestModel)
        {
            var attCode = string.Empty;
            var attValue = string.Empty;
            if (inputRequestModel.AttCode != null && inputRequestModel.AttCode.Any())
            {
                attCode = string.Join("#", inputRequestModel.AttCode);
            }
            if (inputRequestModel.AttValue != null && inputRequestModel.AttValue.Any())
            {
                attValue = string.Join("#", inputRequestModel.AttValue);
            }

            if (!string.IsNullOrWhiteSpace(inputRequestModel.CurrentBranch))
            {
                currentBranch = inputRequestModel.CurrentBranch;
            }

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
<list version=""2"">
<usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
<usecase name=""add-contract-assurance"">
<parameter key=""customerNo"" value=""{inputRequestModel.CustomerNumber}""/>
<parameter key=""assuranceTypeCode"" value=""{inputRequestModel.AssuranceTypeCode}""/>
<parameter key=""price"" value=""{inputRequestModel.Price}""/>
<parameter key=""mortgageDuration"" value=""{inputRequestModel.MortgageDuration}""/>
<parameter key=""mortgageStartDate"" value=""{inputRequestModel.MortgageStartDate}""/>
<parameter key=""attCode"" value=""{attCode}""/>
<parameter key=""attValue"" value=""{attValue}""/>
{GenerateUniqueTrackingCode(inputRequestModel.UniqueTrackingCode)}
</usecase>
</usecases>
</list>";
        }

        private static string GenerateUniqueTrackingCode(string UniqueTrackingCode)
        {
            if (string.IsNullOrEmpty(UniqueTrackingCode))
                return string.Empty;
            return $@"<parameter key=""uniqueTrackingCode"" value=""{UniqueTrackingCode}""/>";
        }
    }
}
