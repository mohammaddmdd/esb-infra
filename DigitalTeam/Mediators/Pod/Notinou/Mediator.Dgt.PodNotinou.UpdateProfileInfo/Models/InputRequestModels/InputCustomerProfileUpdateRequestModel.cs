using System.Collections.Generic;

namespace Mediator.Dgt.PodNotinou.UpdateProfileInfo.Models.InputRequestModels
{
    internal class InputCustomerProfileUpdateRequest
    {
        /// <summary>
        /// لیست نقش های کاربری 
        /// </summary>
        public List<string> Roles { get; set; }
    }
}
