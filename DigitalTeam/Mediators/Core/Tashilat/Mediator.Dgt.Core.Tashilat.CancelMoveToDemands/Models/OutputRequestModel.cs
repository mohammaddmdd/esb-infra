namespace Mediator.Dgt.Core.Tashilat.CancelMoveToDemands.Models
{
    internal class OutputRequest
    {
        public static string Create(InputRequest inputRequest, string username, string password, string ip, string currentBranch)
        {
            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                        <list version=""2"">
                            <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                <usecase name=""cancel-move-to-demands-until-last-receive-installment"">
                                    <parameter key=""fileNumber"" value=""{inputRequest.FileNumber}"" type=""constant""/>
                                    <parameter key=""location"" value=""{inputRequest.Location}"" type=""constant""/>
                                </usecase>
                            </usecases>
                        </list>";
        }
    }
}
           