
using Mediator.In.Core.GroupPaymentInquiryFromCore.Models;

namespace Mediator.In.Core.GroupPaymentInquiryFromCore.Commands
{
    public class Command
    {
        public static string CreateCommand(InputRequestModel inputRequestModel)
        {
            return inputRequestModel.LineNumber != null && inputRequestModel.LineNumber > 0 ?
               CreateCommandRequestForALine() :
               string.IsNullOrEmpty(inputRequestModel.FirstIndex) && string.IsNullOrEmpty(inputRequestModel.LastIndex) ?
               CreateCommandRequestForGroup() :
               CreateCommandRequestPaging();
        }
        public static string CreateCommandRequestForALine()
        {
            return $@"SELECT *  FROM  GROUP_PAYMENT_SERVICE  where FILE_IDENTIFIER = :p_transactionId and RowNumber =: p_lineNumber";
        }

        public static string CreateCommandRequestForGroup()
        {
            return $@"SELECT * FROM TABLE(GroupPaymentInquiry(:p_transactionId))";
        }

        public static string CreateCommandRequestPaging()
        {
            // return $@"SELECT *  FROM (select * from  GROUP_PAYMENT_SERVICE   where FILE_IDENTIFIER = :p_transactionId order by RowNumber) where  RowNum between :p_firstIndex and :p_lastIndex ";
            return $@"select * from (SELECT c.*,rownum r  FROM (select g.* from  GROUP_PAYMENT_SERVICE  g  where FILE_IDENTIFIER = :p_transactionId order by RowNumber)c ) where  r between :p_firstIndex and :p_lastIndex";
        }
    }
}
