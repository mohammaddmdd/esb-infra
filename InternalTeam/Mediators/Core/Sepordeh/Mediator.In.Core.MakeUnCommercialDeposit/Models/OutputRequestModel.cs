namespace Mediator.In.Core.MakeUnCommercialDeposit.Models
{
    public class OutputRequestModel
    {
        public static string Create(string depositNumberOrIban, string username, string password, string ip, string currentBranch)
        {
            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                    <list version=""2"">
                        <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                            <usecase name=""make-unCommercial-deposit"">
                                    <parameter type=""constant"" key=""depositNumberOrIban"" value=""{depositNumberOrIban}""/>
                            </usecase>
                        </usecases>
                    </list>";
        }
    }
}
