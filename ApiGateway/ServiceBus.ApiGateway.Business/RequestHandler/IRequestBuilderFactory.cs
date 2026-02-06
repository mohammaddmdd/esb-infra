//using System;
//using System.Collections.Generic;
//using System.Text;

//namespace ServiceBus.ApiGateway.Business.RequestHandler
//{
//  public  interface IRequestBuilderFactory
//    {
//        IRequestBuilder GetService(string contentType); 
//    }

//    public class RequestBuilderFactory : IRequestBuilderFactory
//    {
//        private readonly IUrlEncodedRequestBuilder _urlEncodedRequestBuilder;
//        private readonly IJsonRequestBuilder _jsonRequestBuilder;

//        public RequestBuilderFactory(IUrlEncodedRequestBuilder urlEncodedRequestBuilder, IJsonRequestBuilder jsonRequestBuilder)
//        {
//            _urlEncodedRequestBuilder = urlEncodedRequestBuilder;
//            _jsonRequestBuilder = jsonRequestBuilder;
//        }
//        public IRequestBuilder GetService(string contentType)
//        {
//            switch (contentType)
//            {
//                case "application/x-www-form-urlencoded":
//                    return _urlEncodedRequestBuilder;
//                default:
//                    return _jsonRequestBuilder;
//            }
//        }
//    }

//}
