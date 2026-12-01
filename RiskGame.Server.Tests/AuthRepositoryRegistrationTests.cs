using System;
using RiskGame.Models;
using RiskGame.Server.Tests.Builders;
using Xunit;

namespace RiskGame.Server.Tests
{
    public sealed class AuthRepositoryRegistrationTests
    {
        private const int InitialUserCount = 1;
        private const int RegisteredUserCount = 2;
        private const int UnassignedUserIdentifier = 0;
        private const string WhitespacePadding = "  ";

        [Fact]
        public void ValidateRegistration_AvailableAccount_ReturnsSuccess()
        {
            using AuthRepositoryBuilder setup = new AuthRepositoryBuilder();
            User verifiedUser = setup.BuildVerifiedUser();

            RegisterResult result = setup.Repository.ValidateRegistration(
                verifiedUser.Email, verifiedUser.Username, setup.Password);

            Assert.Equal(RegisterResult.Success, result);
        }

        [Fact]
        public void ValidateRegistration_AvailableAccount_DoesNotInsertUser()
        {
            using AuthRepositoryBuilder setup = new AuthRepositoryBuilder();
            User verifiedUser = setup.BuildVerifiedUser();

            setup.Repository.ValidateRegistration(verifiedUser.Email, verifiedUser.Username, setup.Password);

            Assert.Equal(InitialUserCount, setup.CountUsers());
        }

        [Fact]
        public void ValidateRegistration_ExistingUsername_ReturnsUsernameExists()
        {
            using AuthRepositoryBuilder setup = new AuthRepositoryBuilder();
            User verifiedUser = setup.BuildVerifiedUser();

            RegisterResult result = setup.Repository.ValidateRegistration(
                verifiedUser.Email, setup.Username, setup.Password);

            Assert.Equal(RegisterResult.UsernameExists, result);
        }

        [Fact]
        public void ValidateRegistration_ExistingEmail_ReturnsEmailExists()
        {
            using AuthRepositoryBuilder setup = new AuthRepositoryBuilder();
            User verifiedUser = setup.BuildVerifiedUser();

            RegisterResult result = setup.Repository.ValidateRegistration(
                setup.Email, verifiedUser.Username, setup.Password);

            Assert.Equal(RegisterResult.EmailExists, result);
        }

        [Fact]
        public void ValidateRegistration_PaddedExistingUsername_DetectsDuplicate()
        {
            using AuthRepositoryBuilder setup = new AuthRepositoryBuilder();
            User verifiedUser = setup.BuildVerifiedUser();
            string paddedUsername = WhitespacePadding + setup.Username + WhitespacePadding;

            RegisterResult result = setup.Repository.ValidateRegistration(
                verifiedUser.Email, paddedUsername, setup.Password);

            Assert.Equal(RegisterResult.UsernameExists, result);
        }

        [Fact]
        public void ValidateRegistration_PaddedExistingEmail_DetectsDuplicate()
        {
            using AuthRepositoryBuilder setup = new AuthRepositoryBuilder();
            User verifiedUser = setup.BuildVerifiedUser();
            string paddedEmail = WhitespacePadding + setup.Email + WhitespacePadding;

            RegisterResult result = setup.Repository.ValidateRegistration(
                paddedEmail, verifiedUser.Username, setup.Password);

            Assert.Equal(RegisterResult.EmailExists, result);
        }

        [Fact]
        public void ValidateRegistration_PaddedAvailableAccount_ReturnsSuccess()
        {
            using AuthRepositoryBuilder setup = new AuthRepositoryBuilder();
            User verifiedUser = setup.BuildVerifiedUser();
            string paddedEmail = WhitespacePadding + verifiedUser.Email + WhitespacePadding;
            string paddedUsername = WhitespacePadding + verifiedUser.Username + WhitespacePadding;

            RegisterResult result = setup.Repository.ValidateRegistration(
                paddedEmail, paddedUsername, setup.Password);

            Assert.Equal(RegisterResult.Success, result);
        }

        [Fact]
        public void ValidateRegistration_UsernameAndEmailAlreadyExist_PrioritizesUsername()
        {
            using AuthRepositoryBuilder setup = new AuthRepositoryBuilder();

            RegisterResult result = setup.Repository.ValidateRegistration(setup.Email, setup.Username, setup.Password);

            Assert.Equal(RegisterResult.UsernameExists, result);
        }

        [Fact]
        public void CreateVerifiedUser_AvailableAccount_ReturnsSuccess()
        {
            using AuthRepositoryBuilder setup = new AuthRepositoryBuilder();
            User verifiedUser = setup.BuildVerifiedUser();

            RegisterResult result = setup.Repository.CreateVerifiedUser(verifiedUser);

            Assert.Equal(RegisterResult.Success, result);
        }

        [Fact]
        public void CreateVerifiedUser_AvailableAccount_InsertsOneUser()
        {
            using AuthRepositoryBuilder setup = new AuthRepositoryBuilder();
            User verifiedUser = setup.BuildVerifiedUser();

            setup.Repository.CreateVerifiedUser(verifiedUser);

            Assert.Equal(RegisteredUserCount, setup.CountUsers());
        }

        [Fact]
        public void CreateVerifiedUser_AvailableAccount_AssignsIdentifier()
        {
            using AuthRepositoryBuilder setup = new AuthRepositoryBuilder();
            User verifiedUser = setup.BuildVerifiedUser();

            setup.Repository.CreateVerifiedUser(verifiedUser);

            Assert.NotEqual(UnassignedUserIdentifier, verifiedUser.IdUser);
        }

        [Fact]
        public void CreateVerifiedUser_AvailableAccount_PersistsAccountFields()
        {
            using AuthRepositoryBuilder setup = new AuthRepositoryBuilder();
            User verifiedUser = setup.BuildVerifiedUser();
            string?[] expectedFields = GetAccountFields(verifiedUser);

            setup.Repository.CreateVerifiedUser(verifiedUser);

            Assert.Equal(expectedFields, GetAccountFields(setup.ReadUser(verifiedUser.IdUser)));
        }

        [Fact]
        public void CreateVerifiedUser_AvailableAccount_PreservesRegistrationDate()
        {
            using AuthRepositoryBuilder setup = new AuthRepositoryBuilder();
            User verifiedUser = setup.BuildVerifiedUser();
            DateTime expectedRegistrationDate = verifiedUser.RegistrationDate;

            setup.Repository.CreateVerifiedUser(verifiedUser);

            Assert.Equal(expectedRegistrationDate, setup.ReadUser(verifiedUser.IdUser).RegistrationDate);
        }

        [Fact]
        public void CreateVerifiedUser_ExistingUsername_ReturnsUsernameExists()
        {
            using AuthRepositoryBuilder setup = new AuthRepositoryBuilder();
            User verifiedUser = setup.BuildVerifiedUser();
            verifiedUser.Username = setup.Username;

            RegisterResult result = setup.Repository.CreateVerifiedUser(verifiedUser);

            Assert.Equal(RegisterResult.UsernameExists, result);
        }

        [Fact]
        public void CreateVerifiedUser_ExistingEmail_ReturnsEmailExists()
        {
            using AuthRepositoryBuilder setup = new AuthRepositoryBuilder();
            User verifiedUser = setup.BuildVerifiedUser();
            verifiedUser.Email = setup.Email;

            RegisterResult result = setup.Repository.CreateVerifiedUser(verifiedUser);

            Assert.Equal(RegisterResult.EmailExists, result);
        }

        [Fact]
        public void CreateVerifiedUser_UsernameAndEmailAlreadyExist_PrioritizesUsername()
        {
            using AuthRepositoryBuilder setup = new AuthRepositoryBuilder();
            User verifiedUser = setup.BuildVerifiedUser();
            verifiedUser.Username = setup.Username;
            verifiedUser.Email = setup.Email;

            RegisterResult result = setup.Repository.CreateVerifiedUser(verifiedUser);

            Assert.Equal(RegisterResult.UsernameExists, result);
        }

        [Fact]
        public void CreateVerifiedUser_ExistingUsername_DoesNotInsertUser()
        {
            using AuthRepositoryBuilder setup = new AuthRepositoryBuilder();
            User verifiedUser = setup.BuildVerifiedUser();
            verifiedUser.Username = setup.Username;

            setup.Repository.CreateVerifiedUser(verifiedUser);

            Assert.Equal(InitialUserCount, setup.CountUsers());
        }

        [Fact]
        public void CreateVerifiedUser_ExistingEmail_DoesNotInsertUser()
        {
            using AuthRepositoryBuilder setup = new AuthRepositoryBuilder();
            User verifiedUser = setup.BuildVerifiedUser();
            verifiedUser.Email = setup.Email;

            setup.Repository.CreateVerifiedUser(verifiedUser);

            Assert.Equal(InitialUserCount, setup.CountUsers());
        }

        [Fact]
        public void CreateVerifiedUser_ExistingUsername_PreservesStoredAccount()
        {
            using AuthRepositoryBuilder setup = new AuthRepositoryBuilder();
            User verifiedUser = setup.BuildVerifiedUser();
            verifiedUser.Username = setup.Username;
            string?[] originalFields = GetAccountFields(setup.ReadUser(setup.UserId));

            setup.Repository.CreateVerifiedUser(verifiedUser);

            Assert.Equal(originalFields, GetAccountFields(setup.ReadUser(setup.UserId)));
        }

        [Fact]
        public void CreateVerifiedUser_ExistingEmail_PreservesStoredAccount()
        {
            using AuthRepositoryBuilder setup = new AuthRepositoryBuilder();
            User verifiedUser = setup.BuildVerifiedUser();
            verifiedUser.Email = setup.Email;
            string?[] originalFields = GetAccountFields(setup.ReadUser(setup.UserId));

            setup.Repository.CreateVerifiedUser(verifiedUser);

            Assert.Equal(originalFields, GetAccountFields(setup.ReadUser(setup.UserId)));
        }

        private static string?[] GetAccountFields(User user)
        {
            return new string?[]
            {
                user.Username, user.Email, user.Nickname, user.AvatarReference, user.PasswordHash
            };
        }
    }
}
