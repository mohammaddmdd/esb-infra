namespace Mediator.NewGenHarim.Issuer.v2.Models.SubModels
{
    public class MediatorConfiguration
    {                
        public string CmsUrl { get; set; }
        public string PodCmsUrl { get; set; }
        public string BankName { get; set; }
        public string CMSHttpUsername { get; set; }
        public string CMSHttpPassword { get; set; }               
        public List<string> PodProductList { get; set; }

        public static MediatorConfiguration Create(Dictionary<string, string> apiOptions)
        {
            if (apiOptions == null)
                return null;
            
            return new MediatorConfiguration
            {                             
                CmsUrl = apiOptions["CmsUrl"],
                PodCmsUrl = apiOptions["PodCmsUrl"],
                BankName = apiOptions["BankName"],
                CMSHttpUsername = apiOptions["CMSHttpUsername"],
                CMSHttpPassword = apiOptions["CMSHttpPassword"],                           
                PodProductList = apiOptions["PodProductList"].Split(',').ToList()
            };
        }
    }
}
