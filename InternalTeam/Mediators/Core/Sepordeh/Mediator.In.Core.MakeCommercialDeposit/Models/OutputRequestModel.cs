namespace Mediator.In.Core.MakeCommercialDeposit.Models
{
    public class OutputRequestModel
    {
        public static string Create(string depositNumberOrIban, string username, string password, string ip, string currentBranch)
        {
            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
<list version=""2"">
    <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
        <usecase name=""make-commercial-deposit"">
            <parameter key=""depositNumberOrIban"" value=""{depositNumberOrIban}"" type=""constant""/>
        </usecase>
    </usecases>
</list>";
        }
    }
}
