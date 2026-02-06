namespace Mediator.In.Samsonite.SearchCustomer.Models
{
    public class ResultDataModel
    {
        public CustomerContent ResultData { get; set; }


        public static CustomerContent Set(ResponseModel responseModel)
        {
            if (responseModel == null 
                || responseModel?.Data == null 
                || responseModel?.Data.Content == null 
                || !responseModel.Data.Content.Any())
            {
                return null;
            }
            return responseModel.Data.Content.FirstOrDefault();
        }
    }
}


