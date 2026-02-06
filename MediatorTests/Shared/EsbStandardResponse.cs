using System.Collections.Generic;

namespace MediatorTests.Shared
{
    //todo: move to infrastructure or other appropriate place

    public abstract class EsbStandardResponse
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
    }
    public class EsbStandardSuccessResponse<T> : EsbStandardResponse
    {
        public T ResultData { get; set; }
    }

    public class EsbStandardUnsuccessResponse : EsbStandardResponse 
    { }


}