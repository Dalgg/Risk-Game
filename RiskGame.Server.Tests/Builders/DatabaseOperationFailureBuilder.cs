using System;
using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using RiskGame.Models;

namespace RiskGame.Server.Tests.Builders
{
    public sealed class DatabaseOperationFailureBuilder
    {
        private const string ConnectionString = "Data Source=:memory:";
        private const string FailureMessage = "Simulated database connection operation failure.";
        private readonly DbContextOptions<RiskGameContext> options;

        public DatabaseOperationFailureBuilder()
        {
            Failure = new InvalidOperationException(FailureMessage);
            options = new DbContextOptionsBuilder<RiskGameContext>().UseSqlite(ConnectionString)
                .AddInterceptors(new FailingConnectionInterceptor(Failure)).Options;
        }

        public InvalidOperationException Failure { get; }

        public RiskGameContext CreateContext()
        {
            return new RiskGameContext(options);
        }

        private sealed class FailingConnectionInterceptor : DbConnectionInterceptor
        {
            private readonly InvalidOperationException failure;

            public FailingConnectionInterceptor(InvalidOperationException failure)
            {
                this.failure = failure;
            }

            public override InterceptionResult ConnectionOpening(DbConnection connection,
                ConnectionEventData eventData, InterceptionResult result)
            {
                throw failure;
            }
        }
    }
}
