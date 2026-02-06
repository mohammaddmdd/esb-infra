using Microsoft.EntityFrameworkCore;
using Moq;
using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Infra.DataContext.EF;
using System;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.NewWebApi.Tests.Infrastructure.Fixtures.Fresh
{
    public class InMemoryDbContextProvider : ServiceBusContext
    {
        private InMemoryDbContextProvider(ICurrentUser currentUser) : base(currentUser, null)
        { }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseInMemoryDatabase($"Test_Database-{Guid.NewGuid()}");
        }

        public static InMemoryDbContextProvider createMock()
        {
            var currentUser = new Mock<ICurrentUser>();
            currentUser.Setup(user => user.GetUserId()).Returns(1);
            return new InMemoryDbContextProvider(currentUser.Object);
        }

        public Task CommitTransactionAsync()
        {
            return Task.CompletedTask;
        }

    }
}
