
namespace Mediator.Ex.Mana.CardEnrollment.Models.SubModels
{
    public class ResultData
    {
        public string Trace { get; set; }        

        internal static ResultData Set(SuccessResponse successResponse)
        {
            if (successResponse?.Result == null)
                return null;

            return new ResultData
            {
                Trace = successResponse.Result.Trace
            };
        }            
    }    
}
