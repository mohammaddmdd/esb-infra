namespace Mediator.In.Core.InquiryClientInfoDbRequest.Commands
{
    public class Command
    {
        public static string CreateOracleCommandRequest()
        {
            return
                $@"SELECT Name FROM DBO.CLIENTS WHERE ApiKey = :ApiKey";
        }
    }
}