namespace Mediator.Proxy.Post.GetAddressByPostCodeV02.Models
{
    public class SubResult
    {
        public long? TraceID { get; set; }

        public long? ErrorCode { get; set; }

        public string Province { get; set; }

        public string TownShip { get; set; }

        public string Zone { get; set; }

        public string Village { get; set; }

        public string LocalityType { get; set; }

        public string LocalityName { get; set; }

        public long? LocalityCode { get; set; }

        public string SubLocality { get; set; }

        //public string MainAvenue { get; set; }

        public string Street { get; set; }

        public string Street2 { get; set; }

        public decimal? HouseNumber { get; set; }

        public string Floor { get; set; }

        public string SideFloor { get; set; }

        public string BuildingName { get; set; }

        public string Description { get; set; }

        public string PostCode { get; set; }        
    }
}
