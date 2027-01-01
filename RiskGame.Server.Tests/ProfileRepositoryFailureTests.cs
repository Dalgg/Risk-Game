using System;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using RiskGame.Exceptions;
using RiskGame.Server.Services;
using RiskGame.Server.Tests.Builders;
using Xunit;

namespace RiskGame.Server.Tests
{
    public sealed class ProfileRepositoryFailureTests
    {
        private const int MissingUserId = 999;
        private const string NewNickname = "Updated Profile";
        private const string NewPassword = "ChangedProfile2@";
        private const string NewAvatar = ProfileCustomizationRules.CrownAvatarReference;

        [Fact]
        public void GetProfile_DatabaseUnavailable_ThrowsDataOperationException()
        {
            using ProfileRepositoryFailureBuilder setup = new ProfileRepositoryFailureBuilder();
            setup.DropUsersTable();

            Assert.Throws<DataOperationException>(
                () => setup.Repository.GetProfile(ProfileRepositoryFailureBuilder.UserId));
        }

        [Fact]
        public void GetProfile_DatabaseUnavailable_PreservesDatabaseException()
        {
            using ProfileRepositoryFailureBuilder setup = new ProfileRepositoryFailureBuilder();
            setup.DropUsersTable();

            Exception? operationException = Record.Exception(() =>
                setup.Repository.GetProfile(ProfileRepositoryFailureBuilder.UserId));
            DataOperationException databaseFailure = (DataOperationException)operationException!;

            Assert.IsType<SqliteException>(databaseFailure.InnerException);
        }

        [Fact]
        public void UpdateNickname_DatabaseUnavailable_ThrowsDataOperationException()
        {
            using ProfileRepositoryFailureBuilder setup = new ProfileRepositoryFailureBuilder();
            setup.DropUsersTable();

            Assert.Throws<DataOperationException>(() =>
                setup.Repository.UpdateNickname(ProfileRepositoryFailureBuilder.UserId, NewNickname));
        }

        [Fact]
        public void UpdateNickname_DatabaseUnavailable_PreservesDatabaseException()
        {
            using ProfileRepositoryFailureBuilder setup = new ProfileRepositoryFailureBuilder();
            setup.DropUsersTable();

            Exception? operationException = Record.Exception(() =>
                setup.Repository.UpdateNickname(ProfileRepositoryFailureBuilder.UserId, NewNickname));
            DataOperationException databaseFailure = (DataOperationException)operationException!;

            Assert.IsType<SqliteException>(databaseFailure.InnerException);
        }

        [Fact]
        public void UpdateAvatar_DatabaseUnavailable_ThrowsDataOperationException()
        {
            using ProfileRepositoryFailureBuilder setup = new ProfileRepositoryFailureBuilder();
            setup.DropUsersTable();

            Assert.Throws<DataOperationException>(() =>
                setup.Repository.UpdateAvatar(ProfileRepositoryFailureBuilder.UserId, NewAvatar));
        }

        [Fact]
        public void UpdateAvatar_DatabaseUnavailable_PreservesDatabaseException()
        {
            using ProfileRepositoryFailureBuilder setup = new ProfileRepositoryFailureBuilder();
            setup.DropUsersTable();

            Exception? operationException = Record.Exception(() =>
                setup.Repository.UpdateAvatar(ProfileRepositoryFailureBuilder.UserId, NewAvatar));
            DataOperationException databaseFailure = (DataOperationException)operationException!;

            Assert.IsType<SqliteException>(databaseFailure.InnerException);
        }

        [Fact]
        public void UpdatePassword_DatabaseUnavailable_ThrowsDataOperationException()
        {
            using ProfileRepositoryFailureBuilder setup = new ProfileRepositoryFailureBuilder();
            setup.DropUsersTable();

            Assert.Throws<DataOperationException>(() => setup.Repository.UpdatePassword(
                ProfileRepositoryFailureBuilder.UserId, ProfileRepositoryFailureBuilder.CurrentPassword, NewPassword));
        }

        [Fact]
        public void UpdatePassword_DatabaseUnavailable_PreservesDatabaseException()
        {
            using ProfileRepositoryFailureBuilder setup = new ProfileRepositoryFailureBuilder();
            setup.DropUsersTable();

            Exception? operationException = Record.Exception(() => setup.Repository.UpdatePassword(
                ProfileRepositoryFailureBuilder.UserId, ProfileRepositoryFailureBuilder.CurrentPassword, NewPassword));
            DataOperationException databaseFailure = (DataOperationException)operationException!;

            Assert.IsType<SqliteException>(databaseFailure.InnerException);
        }

        [Fact]
        public void UpdateNickname_SaveFailure_ThrowsDataOperationException()
        {
            using ProfileRepositoryFailureBuilder setup = new ProfileRepositoryFailureBuilder();
            setup.FailWrites = true;

            Assert.Throws<DataOperationException>(() =>
                setup.Repository.UpdateNickname(ProfileRepositoryFailureBuilder.UserId, NewNickname));
        }

        [Fact]
        public void UpdateNickname_SaveFailure_PreservesUpdateException()
        {
            using ProfileRepositoryFailureBuilder setup = new ProfileRepositoryFailureBuilder();
            setup.FailWrites = true;

            Exception? operationException = Record.Exception(() =>
                setup.Repository.UpdateNickname(ProfileRepositoryFailureBuilder.UserId, NewNickname));
            DataOperationException databaseFailure = (DataOperationException)operationException!;

            Assert.IsType<DbUpdateException>(databaseFailure.InnerException);
        }

        [Fact]
        public void UpdateNickname_SaveFailure_PreservesStoredNickname()
        {
            using ProfileRepositoryFailureBuilder setup = new ProfileRepositoryFailureBuilder();
            setup.FailWrites = true;

            Record.Exception(
                () => setup.Repository.UpdateNickname(ProfileRepositoryFailureBuilder.UserId, NewNickname));

            Assert.Equal(ProfileRepositoryFailureBuilder.OriginalNickname, setup.ReadUser().Nickname);
        }

        [Fact]
        public void UpdateAvatar_SaveFailure_ThrowsDataOperationException()
        {
            using ProfileRepositoryFailureBuilder setup = new ProfileRepositoryFailureBuilder();
            setup.FailWrites = true;

            Assert.Throws<DataOperationException>(() =>
                setup.Repository.UpdateAvatar(ProfileRepositoryFailureBuilder.UserId, NewAvatar));
        }

        [Fact]
        public void UpdateAvatar_SaveFailure_PreservesUpdateException()
        {
            using ProfileRepositoryFailureBuilder setup = new ProfileRepositoryFailureBuilder();
            setup.FailWrites = true;

            Exception? operationException = Record.Exception(() =>
                setup.Repository.UpdateAvatar(ProfileRepositoryFailureBuilder.UserId, NewAvatar));
            DataOperationException databaseFailure = (DataOperationException)operationException!;

            Assert.IsType<DbUpdateException>(databaseFailure.InnerException);
        }

        [Fact]
        public void UpdateAvatar_SaveFailure_PreservesStoredAvatar()
        {
            using ProfileRepositoryFailureBuilder setup = new ProfileRepositoryFailureBuilder();
            setup.FailWrites = true;

            Record.Exception(() => setup.Repository.UpdateAvatar(ProfileRepositoryFailureBuilder.UserId, NewAvatar));

            Assert.Equal(ProfileCustomizationRules.DefaultAvatarReference, setup.ReadUser().AvatarReference);
        }

        [Fact]
        public void UpdatePassword_SaveFailure_ThrowsDataOperationException()
        {
            using ProfileRepositoryFailureBuilder setup = new ProfileRepositoryFailureBuilder();
            setup.FailWrites = true;

            Assert.Throws<DataOperationException>(() => setup.Repository.UpdatePassword(
                ProfileRepositoryFailureBuilder.UserId, ProfileRepositoryFailureBuilder.CurrentPassword, NewPassword));
        }

        [Fact]
        public void UpdatePassword_SaveFailure_PreservesUpdateException()
        {
            using ProfileRepositoryFailureBuilder setup = new ProfileRepositoryFailureBuilder();
            setup.FailWrites = true;

            Exception? operationException = Record.Exception(() => setup.Repository.UpdatePassword(
                ProfileRepositoryFailureBuilder.UserId, ProfileRepositoryFailureBuilder.CurrentPassword, NewPassword));
            DataOperationException databaseFailure = (DataOperationException)operationException!;

            Assert.IsType<DbUpdateException>(databaseFailure.InnerException);
        }

        [Fact]
        public void UpdatePassword_SaveFailure_PreservesStoredPassword()
        {
            using ProfileRepositoryFailureBuilder setup = new ProfileRepositoryFailureBuilder();
            string originalHash = setup.ReadUser().PasswordHash;
            setup.FailWrites = true;

            Record.Exception(() => setup.Repository.UpdatePassword(ProfileRepositoryFailureBuilder.UserId,
                ProfileRepositoryFailureBuilder.CurrentPassword, NewPassword));

            Assert.Equal(originalHash, setup.ReadUser().PasswordHash);
        }

        [Fact]
        public void GetProfile_UnknownUser_ThrowsProfileNotFound()
        {
            using ProfileRepositoryFailureBuilder setup = new ProfileRepositoryFailureBuilder();

            Assert.Throws<ProfileNotFoundException>(() => setup.Repository.GetProfile(MissingUserId));
        }

        [Fact]
        public void UpdateNickname_UnknownUser_ThrowsProfileNotFound()
        {
            using ProfileRepositoryFailureBuilder setup = new ProfileRepositoryFailureBuilder();

            Assert.Throws<ProfileNotFoundException>(() => setup.Repository.UpdateNickname(MissingUserId, NewNickname));
        }

        [Fact]
        public void UpdateAvatar_UnknownUser_ThrowsProfileNotFound()
        {
            using ProfileRepositoryFailureBuilder setup = new ProfileRepositoryFailureBuilder();

            Assert.Throws<ProfileNotFoundException>(() => setup.Repository.UpdateAvatar(MissingUserId, NewAvatar));
        }

        [Fact]
        public void UpdatePassword_UnknownUser_ThrowsProfileNotFound()
        {
            using ProfileRepositoryFailureBuilder setup = new ProfileRepositoryFailureBuilder();

            Assert.Throws<ProfileNotFoundException>(() => setup.Repository.UpdatePassword(
                MissingUserId, ProfileRepositoryFailureBuilder.CurrentPassword, NewPassword));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        public void UpdatePassword_MissingCurrentPassword_ThrowsArgumentException(string? currentPassword)
        {
            using ProfileRepositoryFailureBuilder setup = new ProfileRepositoryFailureBuilder();

            Assert.Throws<ArgumentException>(() => setup.Repository.UpdatePassword(
                ProfileRepositoryFailureBuilder.UserId, currentPassword!, NewPassword));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        public void UpdatePassword_MissingNewPassword_ThrowsArgumentException(string? newPassword)
        {
            using ProfileRepositoryFailureBuilder setup = new ProfileRepositoryFailureBuilder();

            Assert.Throws<ArgumentException>(() => setup.Repository.UpdatePassword(
                ProfileRepositoryFailureBuilder.UserId, ProfileRepositoryFailureBuilder.CurrentPassword, newPassword!));
        }
    }
}
