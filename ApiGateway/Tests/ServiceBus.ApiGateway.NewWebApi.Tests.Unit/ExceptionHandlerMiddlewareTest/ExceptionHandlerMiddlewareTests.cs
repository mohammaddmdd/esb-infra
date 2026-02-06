//using FluentAssertions;
//using Microsoft.Extensions.Logging;
//using Moq;
//using ServiceBus.ApiGateway.Core.Business.ExceptionHandler.Interface;
//using ServiceBus.ApiGateway.Core.Infra.RequestProcess;
//using ServiceBus.ApiGateway.NewWebApi.Middleware;
//using ServiceBus.ApiGateway.NewWebApi.Tests.Infrastructure;
//using System;
//using System.Collections.Generic;
//using System.Text;
//using System.Threading.Tasks;
//using Xunit;

//namespace ServiceBus.ApiGateway.NewWebApi.Tests.Unit.ExceptionHandlerMiddlewareTest
//{
//    public class ExceptionHandlerMiddlewareTests
//    {
//        [Fact]
//        public async Task If_Any_Exception_Has_Happened_Throgh_Running_Middlewares_Then_It_Should_Set_Exception()
//        {
//            ExceptionHandlerMiddleware sut = BuildSut();
//            var requestContext = new RequestContextBuilder().BuildRaw();
//            var exceptionHandlerFactory = new Mock<IExceptionHandlerFactory>().Object;

//            Func<Task> act = async () => await sut.InvokeAsync(requestContext, exceptionHandlerFactory);

//            await act.Should().ThrowAsync<Exception>();
//        }

//        private static ExceptionHandlerMiddleware BuildSut()
//        {
//            var requestDelegate = new EsbRequestDelegate((innerContext) =>
//            {
//                throw new Exception();
//            });
//            var sut = new ExceptionHandlerMiddleware(requestDelegate);
//            return sut;
//        }
//    }
//}
