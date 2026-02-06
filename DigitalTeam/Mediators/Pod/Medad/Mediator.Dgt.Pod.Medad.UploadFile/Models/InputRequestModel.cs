

namespace Mediator.Dgt.Pod.Medad.UploadFile.Models;

public class InputRequest
{
    /// <summary>
    /// نوع خروجی
    /// </summary>
    public string Output { get; set; }

    /// <summary>
    /// فایل
    /// </summary>
    //[JsonProperty(Required = Required.Always)]
    public byte[] File { get; set; }

}
