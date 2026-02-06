using System;
using System.Collections.Generic;
using Fanap.IPG.Common.IPGApplication;


namespace Fanap.IPG.Common.Models.Common
{
    public interface IJsonResult
    {
    }

    public interface IJsonActionResult
    {
        bool IsSuccess { get; set; }
        string Message { get; }
        int RsCode { get; set; }
        object ResultData { get; set; }
        List<string> ExtraData { get; set; }
        int? SeqNumber { get; set; }
        long? RefNumber { get; set; }
        long? UniqRefNumber { get; set; }
        string TransDate { get; set; }
        IIPGMessage IPGMessage { get; set; }
    }
    public class JsonServiceResult<TResultDataType> : IJsonActionResult
    {
        public bool IsSuccess { get; set; }
        public string Message => IPGMessage.Message;
        public int RsCode { get;  set; }
        public TResultDataType ResultData { get; set; }
        object IJsonActionResult.ResultData
        {
            get { return ResultData; }
            set { ResultData = (TResultDataType)value; }
        }
        public List<string> ExtraData { get; set; } = new List<string>();
        public int? SeqNumber { get; set; }
        public long? RefNumber { get; set; }
        public long? UniqRefNumber { get; set; }
        public string TransDate { get; set; }

        public IIPGMessage IPGMessage { get; set; }
    }
    public class JsonActionResult<TResultDataType> : IJsonActionResult
    {
        public bool IsSuccess { get; set; }
        public string Message => IPGMessage.Message;
        public int RsCode
        {
            get
            {
                return IPGMessage.RsCode;
            } 
            set
            {
                IPGMessage = Messages.GetIPGMessageByRsCode(value);
            }
        }
        public TResultDataType ResultData { get; set; }
        object IJsonActionResult.ResultData
        {
            get
            {
                return ResultData;
            }
            set { ResultData = (TResultDataType) value; }
        }
        public List<string> ExtraData { get; set; } = new List<string>();
        public int? SeqNumber { get; set; }
        public long? RefNumber { get; set; }
        public long? UniqRefNumber { get; set; }
        public string TransDate { get; set; }

        public IIPGMessage IPGMessage { get; set; }

        public JsonActionResult() : this(false, Messages.UnknownError) { }

        public JsonActionResult(bool isSuccess, IIPGMessage ipgMessage)
        {
            IsSuccess = isSuccess;
            IPGMessage = ipgMessage;
        }
    }
    public class JsonActionResult: JsonActionResult<object>
    {

    }
    public class ResponseActionResult<TResultDataType> : IJsonActionResult
    {
        public bool IsSuccess { get; set; }
        public string Message  { get; set; }
        public int RsCode
        {
            get
            {
                return IPGMessage.RsCode;
            } 
            set
            {
                IPGMessage = Messages.GetIPGMessageByRsCode(value);
            }
        }
        public TResultDataType ResultData { get; set; }
        object IJsonActionResult.ResultData
        {
            get
            {
                return ResultData;
            }
            set { ResultData = (TResultDataType) value; }
        }
        public List<string> ExtraData { get; set; } = new List<string>();
        public int? SeqNumber { get; set; }
        public long? RefNumber { get; set; }
        public long? UniqRefNumber { get; set; }
        public string TransDate { get; set; }

        public IIPGMessage IPGMessage { get; set; }

        public ResponseActionResult() : this(false, Messages.UnknownError) { }

        public ResponseActionResult(bool isSuccess, IIPGMessage ipgMessage)
        {
            IsSuccess = isSuccess;
            IPGMessage = ipgMessage;
        }
    }  
    public class ResponseActionResult: JsonActionResult<object>
    {

    }

}
