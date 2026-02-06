//using FluentAssertions;
//using Microsoft.AspNetCore.Http;
//using Microsoft.Extensions.Logging;
//using Moq;
//using ServiceBus.ApiGateway.Core.Infra.RequestProcess;
//using ServiceBus.ApiGateway.NewWebApi.Middleware;
//using System;
//using System.Collections.Generic;
//using System.Text;
//using System.Threading.Tasks;
//using Xunit;

//namespace ServiceBus.ApiGateway.NewWebApi.Tests.Unit.RequestBufferMiddlewareTest
//{
//    public class RequestBufferMiddlewareTests
//    {

//        [Fact] 
//        public async Task Method()
//        {
//            RequestBufferMiddleware sut = BuildSut();

//            Func<Task> act = async () => await sut.Invoke(new DefaultHttpContext());

//        }

//        private static RequestBufferMiddleware BuildSut()
//        {
//            var logger = new Mock<ILogger<RequestBufferMiddleware>>().Object;
//            var requestDelegate = new RequestDelegate((innerContext) => Task.FromResult(0));
//            var sut = new RequestBufferMiddleware(requestDelegate, logger);
//            return sut;
//        }
//    }


//}
