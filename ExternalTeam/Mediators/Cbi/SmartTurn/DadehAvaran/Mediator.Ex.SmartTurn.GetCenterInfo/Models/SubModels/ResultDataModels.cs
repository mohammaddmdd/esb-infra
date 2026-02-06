namespace Mediator.Ex.SmartTurn.GetCenterInfo.Models.SubModels
{
    public class ResultData
    {
        public string CenterId { get; set; }
       
        public string CenterName { get; set; }
        
        public string State { get; set; }
       
        public string City { get; set; }

        public string Address { get; set; }

        public string Tel { get; set; }

        public string Latitude { get; set; }

        public string Longitude { get; set; }

        public static ResultData Set(Response response)
        {
            if (response?.Data is null) 
                return null;

            return new ResultData
            {
                Address = response.Data.Address,
                CenterId = response.Data.CenterId,
                CenterName  = response.Data.CenterName,
                City = response.Data.City,
                Latitude= response.Data.Latitude,
                Longitude = response.Data.Longitude,
                State = response.Data.State,
                Tel = response.Data.Tel
            };
        }
    }
}
