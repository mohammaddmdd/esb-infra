using System.Collections.Generic;

namespace Mediator.In.Core.CloseCurrentSavingDeposits.Models
{
    public class OutputRequestModel
    {
        public static string Create(List<string> depositNumbers, string username, string password, string ip, string currentBranch)
        {
            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                    <list version=""2"">
                        <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                            <usecase name=""close-current-saving-deposits"">
                                    <parameter type=""constant"" key=""depositNumber"" value=""{string.Join("#", depositNumbers)}""/>
                            </usecase>
                        </usecases>
                    </list>";
        }
    }
}
