namespace Mediator.Dgt.Pod.SSO.PodBusiness.Models
{
    public class AddThingsInputRequest
    {
        public string Name { get; set; }

        public string Type { get; set; }

        public string Owner { get; set; }

        public string OwnerType { get; set; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="inputRequest"></param>
        /// <param name="type">نوع موجودیت</param>
        /// <param name="ownerType">نوع مشخصه کاربر مالک موجودیت</param>
        /// <param name="ssoId"></param>
        /// <returns></returns>
        public static AddThingsInputRequest Create(InputRequest inputRequest, string type, string ownerType, string ssoId)
        {
            if (inputRequest == null)
                return null;

            return new AddThingsInputRequest
            {
                Name = inputRequest.PreferredUsername,
                Type = type,
                Owner = ssoId,
                OwnerType = ownerType
            };
        }
    }
}