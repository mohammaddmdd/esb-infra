namespace Mediator.In.CCA.GetByCustomerParamter.Models
{
    public class ResultDataModel
    {
        public string Status { get; set; }
        public string Report { get; set; }

        public static ResultDataModel Create(ResponseModel responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                Status = responseModel.Status,
                Report = responseModel.Report
            };
        }
    }
}
