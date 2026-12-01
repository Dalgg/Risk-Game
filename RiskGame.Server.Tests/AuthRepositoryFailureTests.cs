using System;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using RiskGame.Exceptions;
using RiskGame.Models;
using RiskGame.Server.Tests.Builders;
using RiskGame.Services;
using Xunit;

namespace RiskGame.Server.Tests
{
    public sealed class AuthRepositoryFailureTests
    {
        [Fact]
        public void AuthenticateUser_DatabaseUnavailable_ThrowsDataOperationException()
        {
            using AuthRepositoryBuilder setup = new AuthRepositoryBuilder();
            setup.DropUsersTable();

            Assert.Throws<DataOperationException>(() => setup.Repository.AuthenticateUser(
                setup.Username, setup.Password));
        }

        [Fact]
        public void FindUserByEmail_DatabaseUnavailable_ThrowsDataOperationException()
        {
            using AuthRepositoryBuilder setup = new AuthRepositoryBuilder();
            setup.DropUsersTable();

            Assert.Throws<DataOperationException>(() => setup.Repository.FindUserByEmail(setup.Email));
        }

        [Fact]
        public void FindUserByEmail_DatabaseUnavailable_PreservesDatabaseException()
        {
            using AuthRepositoryBuilder setup = new AuthRepositoryBuilder();
            setup.DropUsersTable();

            Exception? operationException = Record.Exception(
                () => setup.Repository.FindUserByEmail(setup.Email));

            Assert.IsType<SqliteException>(operationException!.InnerException);
        }

        [Fact]
        public void UpdatePasswordHash_DatabaseUnavailable_ThrowsDataOperationException()
        {
            using AuthRepositoryBuilder setup = new AuthRepositoryBuilder();
            string replacementHash = PasswordHasher.Hash(setup.ReplacementPassword);
            setup.DropUsersTable();

            Assert.Throws<DataOperationException>(() => setup.Repository.UpdatePasswordHash(
                setup.UserId, replacementHash));
        }

        [Fact]
        public void ValidateRegistration_DatabaseUnavailable_ThrowsDataOperationException()
        {
            using AuthRepositoryBuilder setup = new AuthRepositoryBuilder();
            User candidate = setup.BuildVerifiedUser();
            setup.DropUsersTable();

            Assert.Throws<DataOperationException>(() => setup.Repository.ValidateRegistration(
                candidate.Email, candidate.Username, setup.Password));
        }

        [Fact]
        public void CreateVerifiedUser_DatabaseUnavailable_ThrowsDataOperationException()
        {
            using AuthRepositoryBuilder setup = new AuthRepositoryBuilder();
            User candidate = setup.BuildVerifiedUser();
            setup.DropUsersTable();

            Assert.Throws<DataOperationException>(() => setup.Repository.CreateVerifiedUser(candidate));
        }

        [Fact]
        public void CreateVerifiedUser_SaveFailure_ThrowsDataOperationException()
        {
            using AuthRepositoryBuilder setup = new AuthRepositoryBuilder();
            User candidate = setup.BuildVerifiedUser();
            setup.FailWrites = true;

            Assert.Throws<DataOperationException>(() => setup.Repository.CreateVerifiedUser(candidate));
        }

        [Fact]
        public void CreateVerifiedUser_SaveFailure_PreservesUpdateException()
        {
            using AuthRepositoryBuilder setup = new AuthRepositoryBuilder();
            User candidate = setup.BuildVerifiedUser();
            setup.FailWrites = true;

            Exception? operationException = Record.Exception(
                () => setup.Repository.CreateVerifiedUser(candidate));

            Assert.IsType<DbUpdateException>(operationException!.InnerException);
        }

        [Fact]
        public void CreateVerifiedUser_SaveFailure_DoesNotInsertAccount()
        {
            using AuthRepositoryBuilder setup = new AuthRepositoryBuilder();
            User candidate = setup.BuildVerifiedUser();
            int originalAccountCount = setup.CountUsers();
            setup.FailWrites = true;

            Record.Exception(() => setup.Repository.CreateVerifiedUser(candidate));

            Assert.Equal(originalAccountCount, setup.CountUsers());
        }

        [Fact]
        public void UpdatePasswordHash_SaveFailure_ThrowsDataOperationException()
        {
            using AuthRepositoryBuilder setup = new AuthRepositoryBuilder();
            string replacementHash = PasswordHasher.Hash(setup.ReplacementPassword);
            setup.FailWrites = true;

            Assert.Throws<DataOperationException>(() => setup.Repository.UpdatePasswordHash(
                setup.UserId, replacementHash));
        }

        [Fact]
        public void UpdatePasswordHash_SaveFailure_PreservesStoredHash()
        {
            using AuthRepositoryBuilder setup = new AuthRepositoryBuilder();
            string originalHash = setup.ReadUser(setup.UserId).PasswordHash;
            string replacementHash = PasswordHasher.Hash(setup.ReplacementPassword);
            setup.FailWrites = true;

            Record.Exception(() => setup.Repository.UpdatePasswordHash(setup.UserId, replacementHash));

            Assert.Equal(originalHash, setup.ReadUser(setup.UserId).PasswordHash);
        }

        [Fact]
        public void AuthenticateUser_LegacyHashSaveFailure_ThrowsDataOperationException()
        {
            using AuthRepositoryBuilder setup = new AuthRepositoryBuilder();
            setup.UseLegacyHash(false);
            setup.FailWrites = true;

            Assert.Throws<DataOperationException>(() => setup.Repository.AuthenticateUser(
                setup.Username, setup.Password));
        }

        [Fact]
        public void AuthenticateUser_LegacyHashSaveFailure_PreservesStoredHash()
        {
            using AuthRepositoryBuilder setup = new AuthRepositoryBuilder();
            string originalHash = setup.UseLegacyHash(false);
            setup.FailWrites = true;

            Record.Exception(() => setup.Repository.AuthenticateUser(setup.Username, setup.Password));

            Assert.Equal(originalHash, setup.ReadUser(setup.UserId).PasswordHash);
        }
    }
}
