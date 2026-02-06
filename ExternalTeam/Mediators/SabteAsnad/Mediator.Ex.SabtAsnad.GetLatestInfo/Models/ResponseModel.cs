using Mediator.Ex.SabtAsnad.GetLatestInfo.Models.SubModels;

namespace Mediator.Ex.SabtAsnad.GetLatestInfo.Models
{
    public class Response
    {
        public ResponseResult Result { get; set; }

        public TheCCompanyResponse TheCCompany { get; set; }
    }
}
