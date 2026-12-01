using RiskGame.Exceptions;
using RiskGame.Models;
using RiskGame.Server.Services;
using RiskGame.Server.Tests.Builders;
using RiskGame.Services;
using Xunit;

namespace RiskGame.Server.Tests
{
    public sealed class AuthRepositoryTests
    {
        private const int MissingUserId = 999;
        private const int MaximumEmailLength = 100;
        private const int AdditionalCharacterCount = 1;
        private const char EmailFiller = 'a';
        private const string ValidEmail = "auth.valid@example.com";
        private const string PaddedEmail = "  auth.valid@example.com  ";
        private const string EmailDomain = "@example.com";
        private const string EmptyInput = "";
        private const string WhitespaceInput = "   ";
        private const string InvalidEmail = "not-an-email";
        private const string EmailWithoutDomain = "player@";
        private const string EmailWithoutTopLevelDomain = "player@example";
        private const string MissingUsername = "auth.missing";
        private const string MissingEmail = "auth.missing@example.com";
        private const string MalformedHash = "PBKDF2-SHA256$600000$only-three-segments";

        [Theory]
        [InlineData(ValidEmail, true)]
        [InlineData(PaddedEmail, true)]
        [InlineData(EmptyInput, false)]
        [InlineData(WhitespaceInput, false)]
        [InlineData(InvalidEmail, false)]
        [InlineData(EmailWithoutDomain, false)]
        [InlineData(EmailWithoutTopLevelDomain, false)]
        public void IsValidEmail_EmailInput_ReturnsExpectedResult(string email, bool expectedResult)
        {
            AuthRepositoryService repository = new AuthRepositoryService();

            bool result = repository.IsValidEmail(email);

            Assert.Equal(expectedResult, result);
        }

        [Fact]
        public void IsValidEmail_MaximumLength_ReturnsTrue()
        {
            AuthRepositoryService repository = new AuthRepositoryService();
            string email = new string(EmailFiller, MaximumEmailLength - EmailDomain.Length) + EmailDomain;

            bool result = repository.IsValidEmail(email);

            Assert.True(result);
        }

        [Fact]
        public void IsValidEmail_ExcessiveLength_ReturnsFalse()
        {
            AuthRepositoryService repository = new AuthRepositoryService();
            int localPartLength = MaximumEmailLength - EmailDomain.Length + AdditionalCharacterCount;
            string email = new string(EmailFiller, localPartLength) + EmailDomain;

            bool result = repository.IsValidEmail(email);

            Assert.False(result);
        }

        [Fact]
        public void AuthenticateUser_ValidCredentials_ReturnsStoredAccount()
        {
            using AuthRepositoryBuilder setup = new AuthRepositoryBuilder();

            User authenticatedUser = setup.Repository.AuthenticateUser(setup.Username, setup.Password);

            Assert.Equal(setup.UserId, authenticatedUser.IdUser);
        }

        [Fact]
        public void AuthenticateUser_UnknownUsername_ThrowsInvalidCredentials()
        {
            using AuthRepositoryBuilder setup = new AuthRepositoryBuilder();

            Assert.Throws<InvalidCredentialsException>(() =>
                setup.Repository.AuthenticateUser(MissingUsername, setup.Password));
        }

        [Fact]
        public void AuthenticateUser_IncorrectPassword_ThrowsInvalidCredentials()
        {
            using AuthRepositoryBuilder setup = new AuthRepositoryBuilder();

            Assert.Throws<InvalidCredentialsException>(() =>
                setup.Repository.AuthenticateUser(setup.Username, setup.ReplacementPassword));
        }

        [Fact]
        public void AuthenticateUser_CurrentHash_DoesNotReplaceStoredHash()
        {
            using AuthRepositoryBuilder setup = new AuthRepositoryBuilder();
            string originalHash = setup.ReadUser(setup.UserId).PasswordHash;

            setup.Repository.AuthenticateUser(setup.Username, setup.Password);

            Assert.Equal(originalHash, setup.ReadUser(setup.UserId).PasswordHash);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void AuthenticateUser_LegacyHash_ReturnsStoredAccount(bool usePbkdf2)
        {
            using AuthRepositoryBuilder setup = new AuthRepositoryBuilder();
            setup.UseLegacyHash(usePbkdf2);

            User authenticatedUser = setup.Repository.AuthenticateUser(setup.Username, setup.Password);

            Assert.Equal(setup.UserId, authenticatedUser.IdUser);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void AuthenticateUser_LegacyHash_PersistsCurrentPasswordHash(bool usePbkdf2)
        {
            using AuthRepositoryBuilder setup = new AuthRepositoryBuilder();
            setup.UseLegacyHash(usePbkdf2);

            setup.Repository.AuthenticateUser(setup.Username, setup.Password);
            string updatedHash = setup.ReadUser(setup.UserId).PasswordHash;

            Assert.Equal(new PasswordVerificationResult(true, false),
                PasswordHasher.Verify(setup.Password, updatedHash));
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void AuthenticateUser_IncorrectLegacyPassword_DoesNotReplaceStoredHash(bool usePbkdf2)
        {
            using AuthRepositoryBuilder setup = new AuthRepositoryBuilder();
            string originalHash = setup.UseLegacyHash(usePbkdf2);

            Record.Exception(() => setup.Repository.AuthenticateUser(setup.Username, setup.ReplacementPassword));

            Assert.Equal(originalHash, setup.ReadUser(setup.UserId).PasswordHash);
        }

        [Fact]
        public void AuthenticateUser_MalformedStoredHash_ThrowsInvalidCredentials()
        {
            using AuthRepositoryBuilder setup = new AuthRepositoryBuilder();
            setup.SetStoredHash(MalformedHash);

            Assert.Throws<InvalidCredentialsException>(() =>
                setup.Repository.AuthenticateUser(setup.Username, setup.Password));
        }

        [Fact]
        public void FindUserByEmail_ExistingEmail_ReturnsStoredAccount()
        {
            using AuthRepositoryBuilder setup = new AuthRepositoryBuilder();

            User user = setup.Repository.FindUserByEmail(setup.Email);

            Assert.Equal(setup.UserId, user.IdUser);
        }

        [Fact]
        public void FindUserByEmail_PaddedUppercaseEmail_ReturnsStoredAccount()
        {
            using AuthRepositoryBuilder setup = new AuthRepositoryBuilder();
            string email = WhitespaceInput + setup.Email.ToUpperInvariant() + WhitespaceInput;

            User user = setup.Repository.FindUserByEmail(email);

            Assert.Equal(setup.UserId, user.IdUser);
        }

        [Fact]
        public void FindUserByEmail_AnotherExistingEmail_ReturnsMatchingAccount()
        {
            using AuthRepositoryBuilder setup = new AuthRepositoryBuilder();
            User verifiedUser = setup.BuildVerifiedUser();
            setup.Repository.CreateVerifiedUser(verifiedUser);

            User user = setup.Repository.FindUserByEmail(verifiedUser.Email);

            Assert.Equal(verifiedUser.IdUser, user.IdUser);
        }

        [Fact]
        public void FindUserByEmail_UnknownEmail_ThrowsProfileNotFound()
        {
            using AuthRepositoryBuilder setup = new AuthRepositoryBuilder();

            Assert.Throws<ProfileNotFoundException>(() => setup.Repository.FindUserByEmail(MissingEmail));
        }

        [Fact]
        public void UpdatePasswordHash_ExistingAccount_PersistsReplacementHash()
        {
            using AuthRepositoryBuilder setup = new AuthRepositoryBuilder();
            string replacementHash = PasswordHasher.Hash(setup.ReplacementPassword);

            setup.Repository.UpdatePasswordHash(setup.UserId, replacementHash);

            Assert.Equal(replacementHash, setup.ReadUser(setup.UserId).PasswordHash);
        }

        [Fact]
        public void UpdatePasswordHash_ExistingAccount_PreservesOtherAccountHash()
        {
            using AuthRepositoryBuilder setup = new AuthRepositoryBuilder();
            User otherUser = setup.BuildVerifiedUser();
            setup.Repository.CreateVerifiedUser(otherUser);
            string replacementHash = PasswordHasher.Hash(setup.ReplacementPassword);

            setup.Repository.UpdatePasswordHash(setup.UserId, replacementHash);

            Assert.Equal(otherUser.PasswordHash, setup.ReadUser(otherUser.IdUser).PasswordHash);
        }

        [Fact]
        public void UpdatePasswordHash_UnknownAccount_ThrowsProfileNotFound()
        {
            using AuthRepositoryBuilder setup = new AuthRepositoryBuilder();
            string replacementHash = PasswordHasher.Hash(setup.ReplacementPassword);

            Assert.Throws<ProfileNotFoundException>(() =>
                setup.Repository.UpdatePasswordHash(MissingUserId, replacementHash));
        }
    }
}
