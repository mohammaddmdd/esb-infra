using Newtonsoft.Json;
using ServiceBus.Dashboard.Core.Business.Entities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ServiceBus.Dashboard.Core.Business.Services
{
    public class SuperAdmin
    {

        //public bool IsUpdated { get; set; } = false;
        public string Access { get; set; }
        public bool IsSuperAdmin { get; set; }
        public List<string> ActionIds { get; set; } = new List<string>();
        public List<string> ControllerIds { get; set; } = new List<string>();
        public const string Encryptionkey = "ThisIsSomeTextForEncryption";

        public SuperAdmin() 
        { 
        }

        public SuperAdmin(string userNames, string access, string userName)
        {
            SetSuperAdmin(userNames, access, userName);
        }


        public void SetSuperAdmin(string userNames, string access, string userName)
        {

            IsSuperAdmin = false;
            Access = null;
            ControllerIds = new List<string>();
            ActionIds = new List<string>();

            if (string.IsNullOrEmpty(userNames)) return;

            IsSuperAdmin = userNames.Replace(" ", "").Split(',').Contains(userName);

            Access = access;
            if (!IsSuperAdmin && !string.IsNullOrEmpty(Access))
            {
                var whiteList = JsonConvert.DeserializeObject<List<ControllerInfo>>(Access);
                ControllerIds = whiteList.Select(x => x.Id).ToList();
                ActionIds = whiteList.ToList().Select(x => x.Actions).SelectMany(x => x).Select(x => x.Id).ToList();
            }

        }

    }

}
