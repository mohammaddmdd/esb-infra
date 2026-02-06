using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.GetPersonInfo
{
    public class GetPersonInfoRequest
    {
        public bool IsOnline { get; set; }
        public string NationalCode { get; set; }
        public string BirthDate { get; set; }        
        public string UserID { get; set; }
        public string UserName { get; set; }
        public string Name { get; set; }
        public string Family { get; set; }
    }
}
