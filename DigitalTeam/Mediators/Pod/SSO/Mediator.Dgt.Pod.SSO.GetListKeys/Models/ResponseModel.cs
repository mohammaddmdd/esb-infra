
using Newtonsoft.Json;
using Mediator.Dgt.Pod.SSO.GetListKeys.Models.ResponseModels;

namespace Mediator.Dgt.Pod.SSO.GetListKeys.Models;

public class Response
{

    [JsonProperty("error")]
    public string Error { get; set; }

    [JsonProperty("error_description")]
    public string ErrorDescription { get; set; }

    [JsonProperty("handshakeId")]
    public long? HandshakeId { get; set; }

    // کلید ارسالی برای دریافت اطلاعات رمزنگاری
    [JsonProperty("keyId")]
    public string KeyId { get; set; }

    //  ارسالی در سرویس تولید کلید identifier 
    [JsonProperty("identifier")]
    public string Identifier { get; set; }

    //  الگوریتم رمز نگاری کلید
    [JsonProperty("algorithm")]
    public string Algorithm { get; set; }

    // شناسه کلاینتی که کلید بر روی آن تولید شده است
    [JsonProperty("clientId")]
    public string ClientId { get; set; }

    // مشخصات کاربری که کلید تولید شده متعلق به آن است
    [JsonProperty("user")]
    public ResponseUser User { get; set; }

    // (کلید خصوصی کاربر (در صورتی قابل نمایش در خروجی میباشد که کلاینت کلید را به اشتراک بگذارد
    [JsonProperty("privateKey")]
    public string PrivateKey { get; set; }

    // کلید عمومی کاربر
    [JsonProperty("publicKey")]
    public string PublicKey { get; set; }

    //  سکرت کی کلید تولید شده کاربر
    [JsonProperty("secretKey")]
    public string SecretKey { get; set; }

    // مشخصه کاربر
    [JsonProperty("userIdentity")]
    public string UserIdentity { get; set; }

    // فرمت کلید ارسالی برای دریافت اطلاعات رمزنگاری
    [JsonProperty("keyFormat")]
    public string KeyFormat { get; set; }

    // زمان انقضاء کلید به صورت تایم استمپ(میلی ثانیه ) می باشد
    [JsonProperty("expireTime")]
    public long? ExpireTime { get; set; }

    // اطلاعات کلاینتی که کلید با آن به اشتراک گذاشته شده است
    [JsonProperty("shareClients")]
    public List<ResponseShareClient> ShareClients { get; set; }


    public string ReferenceNumber { get; set; }
}