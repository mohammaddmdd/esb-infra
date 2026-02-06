using System;

namespace Fanap.IPG.Common.InfoObject
{
    public class RedisGateway
    {
        public string ClientName { get; set; }//مقدار این رو میتونیم از خود کلید هم جدا کنیم ولی اینجا هم بی ضرر و ساده تر و مشخص تره که اضافه بشه
        public string IpPortUri { get; set; }

        /// <summary>
        /// mainly updated by Redis heartbeat and one time by registration
        /// </summary>
        public DateTime UpdateTime { get; set; }

        ///// <summary>
        ///// only updated during app startup
        ///// </summary>
        //public DateTime? RegistrationTime { get; set; }
 
        public string RedisTicksPrefix { get; set; }
    }
}