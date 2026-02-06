using Newtonsoft.Json.Linq;
using System.Collections.Generic;

namespace Mediator.Post.GetAddessByPostCodeVer02.Models
{
    public class Response
    {
        public bool? Issuccess { get; set; }
        public int ResCode { get; set; }
        public string ResMsg { get; set; }
        public List<JObject> Data { get; set; }
    }

    #region Comments

    //public class Data
    //{
    //    public int ClientRowID { get; set; }
    //    public string Postcode { get; set; }
    //    public bool Succ { get; set; }
    //    public Result Result { get; set; }
    //    public string Errors { get; set; }
    //}


    //public class Result
    //{
    //    public int TraceID { get; set; }
    //    public int ErrorCode { get; set; }
    //    public string Province { get; set; }
    //    public string TownShip { get; set; }
    //    public string Zone { get; set; }
    //    public string Village { get; set; }
    //    public string LocalityType { get; set; }
    //    public string LocalityName { get; set; }
    //    public string LocalityCode { get; set; }
    //    public string SubLocality { get; set; }
    //    public string Street { get; set; }
    //    public string Street2 { get; set; }
    //    public string HouseNumber { get; set; }
    //    public string Floor { get; set; }
    //    public string SideFloor { get; set; }
    //    public string BuildingName { get; set; }
    //    public string Description { get; set; }
    //    public string PostCode { get; set; }
    //}

    #endregion

}
