using ServiceBus.Dashboard.Api.SharedModel.Feature.Clients.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Clients.Commands
{
    public class ClientIpCommand
    {
        public int Id { get; set; }

        [Display(Name = "ClientId")]
        [Required(ErrorMessage = "وارد کردن کد کلاینت الزامی است")]
        public int ClientId { get; set; }

        [Display(Name = "IpAddress")]
        [Required(ErrorMessage = "وارد کردن آی پی الزامی است")]
        [StringLength(25, ErrorMessage = "MaxLength")]
        public string IpAddress { get; set; }
		public DateTime? ActiveFrom { get; set; }
		public DateTime? ActiveUntil { get; set; }
	}

    public class ClientIpAddCommand
    {
        [Display(Name = "ClientId")]
        [Required(ErrorMessage = "وارد کردن کد کلاینت الزامی است.")]
        public int ClientId { get; set; }

        //[Display(Name = "IpAddress")]
        //[Required(ErrorMessage = "وارد کردن آی پی الزامی است")]
        //[StringLength(25, ErrorMessage = "MaxLength")]
        public IEnumerable<ClientIpDTO> IpInfo { get; set; }
    }
}
