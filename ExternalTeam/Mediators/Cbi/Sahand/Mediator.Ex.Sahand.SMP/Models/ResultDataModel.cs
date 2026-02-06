
namespace Mediator.Ex.Sahand.SMP.Models
{
    public class ResultDataModel
    {
        public string SmpResBody { get; set; }

        public static ResultDataModel Set(string response)
        {
            return new ResultDataModel { SmpResBody = response };
        }
    }
}
