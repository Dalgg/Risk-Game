using System;

namespace RiskGame.Server.Tests.Builders
{
    public sealed class InvalidDatabaseConfigurationBuilder : IDisposable
    {
        private const string ConnectionVariableName = "RISKGAME_DB_CONNECTION";
        private const string InvalidConnectionString = "UnsupportedRiskGameSetting=invalid";
        private readonly string? originalConnectionString;

        public InvalidDatabaseConfigurationBuilder()
        {
            originalConnectionString = Environment.GetEnvironmentVariable(ConnectionVariableName);
            Environment.SetEnvironmentVariable(ConnectionVariableName, InvalidConnectionString);
        }

        public void Dispose()
        {
            Environment.SetEnvironmentVariable(ConnectionVariableName, originalConnectionString);
        }
    }
}
