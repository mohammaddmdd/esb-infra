
namespace Test.Unit.Mediators.Core.PayaSatna.SearchGroupPayaDetails.Builders.RequestModelBuilders
{
    internal class OutputRequest
    {
        public static string Create(InputRequest inputRequest, string currentBranch, string username, string password, string ip)
        {
            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                        <list version=""2"">
                            <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                <usecase name=""search-async-group-ct-service"">
                                        <parameter key=""fromTXDate"" value=""{inputRequest.FromTransactionDate}"" type=""constant""/>
                                        <parameter key=""toTXDate"" value=""{inputRequest.ToTransactionDate}"" type=""constant""/>
                                        <parameter key=""asyncTrackerId"" value=""{inputRequest.AsyncTrackerId}"" type=""constant""/>
                                </usecase>
                            </usecases>
                        </list>";
        }
    }
}