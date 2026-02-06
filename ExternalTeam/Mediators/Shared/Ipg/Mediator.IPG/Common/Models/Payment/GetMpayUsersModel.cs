using System;

namespace Fanap.IPG.Common.Models.Payment
{
    public class GetMpayUsersModel
    {
        public string Mobile { get; set; }
        public string UserName { get; set; }
        public DateTime RegistrationDate { get; set; }
        public string State { get; set; }
        public string UDID { get; set; }
    }
}
