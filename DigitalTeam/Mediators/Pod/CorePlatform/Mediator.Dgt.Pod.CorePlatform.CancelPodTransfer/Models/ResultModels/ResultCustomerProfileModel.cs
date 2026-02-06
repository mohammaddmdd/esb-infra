using Mediator.Dgt.Pod.CorePlatform.CancelPodTransfer.Models.ResponseModels;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Dgt.Pod.CorePlatform.CancelPodTransfer.Models.ResultModels
{
    public class ResultCustomerProfile
    {
        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string NickName { get; set; }

        public long? JoinDate { get; set; }

        public long? UserId { get; set; }

        public string Username { get; set; }

        public string SsoId { get; set; }

        public bool? RegisteredInSayyah { get; set; }


        public static ResultCustomerProfile Create(ResponseCustomerProfile data)
        {
            if (data == null)
                return null;

            return new ResultCustomerProfile
            {
                FirstName = data.FirstName,
                LastName = data.LastName,
                NickName = data.NickName,
                JoinDate = data.JoinDate,
                UserId = data.UserId,
                Username = data.Username,
                SsoId = data.SsoId,
                RegisteredInSayyah = data.RegisteredInSayyah

            };
        }

    }
}
