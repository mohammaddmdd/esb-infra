using System.Collections.Generic;

namespace Mediator.Ex.Sahand.CardUpdate.Models
{

    public class ResultDataBase
    {
        public int Trace { get; set; }
    }

    public class SuccessResultData : ResultDataBase
    {
        public long TokenRequestorId { get; set; }
        public List<string> TokenUniqueReference { get; set; }

        internal static SuccessResultData Set(SahandSuccesResult succesResult)
        {
            if (succesResult == null)
                return null;

            return new SuccessResultData
            {
                Trace = succesResult.Trace,
                TokenRequestorId = succesResult.TokenRequestorId,
                TokenUniqueReference = succesResult.TokenUniqueReference
            };
        }
    }

    public class FailedResultData : ResultDataBase
    {
        internal static FailedResultData Set(int trace)
        {
            return new FailedResultData()
            {
                Trace = trace
            };
        }
    }


}
