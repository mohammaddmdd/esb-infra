namespace Mediator.Dgt.Core.Tashilat.InquiryDemandDates.Models
{
    internal class OutputRequest
    {
        public static string Create(InputRequest inputRequest, string username, string password, string ip, string currentBranch)
        {
            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                        <list version=""2"">
                            <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                <usecase name=""get-all-move-to-demands-dates"">
                                    <parameter key=""fileNumber"" value=""{inputRequest.FileNumber}"" type=""constant""/>
                                </usecase>
                            </usecases>
                        </list>";
        }
    }
}
