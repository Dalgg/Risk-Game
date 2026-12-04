using System;
using System.Globalization;
using System.Resources;

namespace RiskGame.Resources
{

    public class Strings
    {
        private static ResourceManager _resourceMan;
        private static CultureInfo _resourceCulture;
        
        public static ResourceManager ResourceManager
        {
            get
            {
                if (object.ReferenceEquals(_resourceMan, null))
                {
                    ResourceManager resourceManagerInstance = new ResourceManager("RiskGame.Resources.Strings", typeof(Strings).Assembly);
                    _resourceMan = resourceManagerInstance;
                }
                return _resourceMan;
            }
        }
        
        public static CultureInfo Culture
        {
            get
            {
                return _resourceCulture;
            }
            set
            {
                _resourceCulture = value;
            }
        }
        
        public static string LoginTitleLabel => ResourceManager.GetString("LoginTitleLabel", _resourceCulture);

        public static string LoginUsernameLabel => ResourceManager.GetString("LoginUsernameLabel", _resourceCulture);

        public static string LoginPasswordLabel => ResourceManager.GetString("LoginPasswordLabel", _resourceCulture);

        public static string LoginConfirmButton => ResourceManager.GetString("LoginConfirmButton", _resourceCulture);

        public static string LoginRegisterButton => ResourceManager.GetString("LoginRegisterButton", _resourceCulture);

        public static string LoginErrorInvalidAuth => ResourceManager.GetString("LoginErrorInvalidAuth", _resourceCulture);

        public static string LoginErrorEmptyFields => ResourceManager.GetString("LoginErrorEmptyFields", _resourceCulture);

        public static string LoginErrorSessionAlreadyActive =>
            ResourceManager.GetString("LoginErrorSessionAlreadyActive", _resourceCulture);

        public static string SessionExpiredMessage => ResourceManager.GetString("SessionExpiredMessage", _resourceCulture);

        public static string AccountSuspendedMessage => ResourceManager.GetString("AccountSuspendedMessage", _resourceCulture);

        public static string AccountSuspendedUntilFormat =>
            ResourceManager.GetString("AccountSuspendedUntilFormat", _resourceCulture);

        public static string PlayerReportTitle => ResourceManager.GetString("PlayerReportTitle", _resourceCulture);

        public static string PlayerReportButton => ResourceManager.GetString("PlayerReportButton", _resourceCulture);

        public static string PlayerReportConfirmButton =>
            ResourceManager.GetString("PlayerReportConfirmButton", _resourceCulture);

        public static string PlayerReportCancelButton =>
            ResourceManager.GetString("PlayerReportCancelButton", _resourceCulture);

        public static string PlayerReportConfirmationFormat =>
            ResourceManager.GetString("PlayerReportConfirmationFormat", _resourceCulture);

        public static string PlayerReportSuccess => ResourceManager.GetString("PlayerReportSuccess", _resourceCulture);

        public static string PlayerReportDuplicate => ResourceManager.GetString("PlayerReportDuplicate", _resourceCulture);

        public static string PlayerReportNotAllowed => ResourceManager.GetString("PlayerReportNotAllowed", _resourceCulture);

        public static string PlayerReportConnectionError =>
            ResourceManager.GetString("PlayerReportConnectionError", _resourceCulture);
        
        public static string RegisterTitleLabel => ResourceManager.GetString("RegisterTitleLabel", _resourceCulture);

        public static string RegisterEmailLabel => ResourceManager.GetString("RegisterEmailLabel", _resourceCulture);

        public static string RegisterConfirmButton => ResourceManager.GetString("RegisterConfirmButton", _resourceCulture);

        public static string RegisterErrorUserExists => ResourceManager.GetString("RegisterErrorUserExists", _resourceCulture);

        public static string RegisterErrorEmptyFields => ResourceManager.GetString("RegisterErrorEmptyFields", _resourceCulture);

        public static string RegisterErrorInvalidEmail => ResourceManager.GetString("RegisterErrorInvalidEmail", _resourceCulture);

        public static string RegisterErrorInvalidUsername => ResourceManager.GetString("RegisterErrorInvalidUsername", _resourceCulture);

        public static string RegisterErrorWeakPassword => ResourceManager.GetString("RegisterErrorWeakPassword", _resourceCulture);

        public static string RegisterErrorEmailExists => ResourceManager.GetString("RegisterErrorEmailExists", _resourceCulture);

        public static string RegisterSuccess => ResourceManager.GetString("RegisterSuccess", _resourceCulture);
        
        public static string MainMenuStartButton => ResourceManager.GetString("MainMenuStartButton", _resourceCulture);

        public static string MainMenuRoomsButton => ResourceManager.GetString("MainMenuRoomsButton", _resourceCulture);

        public static string MainMenuLeaderboardButton => ResourceManager.GetString("MainMenuLeaderboardButton", _resourceCulture);

        public static string MainMenuExitButton => ResourceManager.GetString("MainMenuExitButton", _resourceCulture);

        public static string MainMenuSinglePlayerButton => ResourceManager.GetString("MainMenuSinglePlayerButton", _resourceCulture);

        public static string MainMenuFriendsButton => ResourceManager.GetString("MainMenuFriendsButton", _resourceCulture);

        public static string MainMenuSettingsButton => ResourceManager.GetString("MainMenuSettingsButton", _resourceCulture);
        
        public static string RoomsTitleLabel => ResourceManager.GetString("RoomsTitleLabel", _resourceCulture);

        public static string RoomsPlayButton => ResourceManager.GetString("RoomsPlayButton", _resourceCulture);

        public static string RoomsErrorNotEnoughPlayers => ResourceManager.GetString("RoomsErrorNotEnoughPlayers", _resourceCulture);

        public static string RoomsCreateRoomButton => ResourceManager.GetString("RoomsCreateRoomButton", _resourceCulture);

        public static string RoomsJoinRoomButton => ResourceManager.GetString("RoomsJoinRoomButton", _resourceCulture);
        
        public static string GlobalBackButton => ResourceManager.GetString("GlobalBackButton", _resourceCulture);
        
        public static string GameRollButton => ResourceManager.GetString("GameRollButton", _resourceCulture);

        public static string GameStopButton => ResourceManager.GetString("GameStopButton", _resourceCulture);

        public static string GameStateBust => ResourceManager.GetString("GameStateBust", _resourceCulture);

        public static string GameStateClaim => ResourceManager.GetString("GameStateClaim", _resourceCulture);

        public static string GameInstructionPairing => ResourceManager.GetString("GameInstructionPairing", _resourceCulture);
        
        public static string ProfileGamesPlayedLabel => ResourceManager.GetString("ProfileGamesPlayedLabel", _resourceCulture);

        public static string ProfileWinsLabel => ResourceManager.GetString("ProfileWinsLabel", _resourceCulture);
        
        public static string SettingsTitleLabel => ResourceManager.GetString("SettingsTitleLabel", _resourceCulture);

        public static string SettingsLanguageLabel => ResourceManager.GetString("SettingsLanguageLabel", _resourceCulture);

        public static string SettingsLanguageSpanish => ResourceManager.GetString("SettingsLanguageSpanish", _resourceCulture);

        public static string SettingsLanguageEnglish => ResourceManager.GetString("SettingsLanguageEnglish", _resourceCulture);

        public static string SettingsVolumeLabel => ResourceManager.GetString("SettingsVolumeLabel", _resourceCulture);

        public static string SettingsBrightnessLabel => ResourceManager.GetString("SettingsBrightnessLabel", _resourceCulture);

        public static string LeaderboardTitle => ResourceManager.GetString("LeaderboardTitle", _resourceCulture);

        public static string LeaderboardSubtitle => ResourceManager.GetString("LeaderboardSubtitle", _resourceCulture);

        public static string LeaderboardGlobalButton => ResourceManager.GetString("LeaderboardGlobalButton", _resourceCulture);
        
        public static string LeaderboardFriendsButton => ResourceManager.GetString("LeaderboardFriendsButton", _resourceCulture);

        public static string RegisterErrorDataConflict => ResourceManager.GetString("RegisterErrorDataConflict", _resourceCulture);

        public static string RegisterErrorConnectionFailed => ResourceManager.GetString("RegisterErrorConnectionFailed", _resourceCulture);

        public static string LoginErrorDatabase => ResourceManager.GetString("LoginErrorDatabase", _resourceCulture);

        public static string LeaderboardErrorDatabase => ResourceManager.GetString("LeaderboardErrorDatabase", _resourceCulture);

        public static string RoomsCodeLabel => ResourceManager.GetString("RoomsCodeLabel", _resourceCulture);

        public static string RoomsErrorEmptyCode => ResourceManager.GetString("RoomsErrorEmptyCode", _resourceCulture);

        public static string LobbyTitleLabel => ResourceManager.GetString("LobbyTitleLabel", _resourceCulture);

        public static string LobbyRoomIdFormat => ResourceManager.GetString("LobbyRoomIdFormat", _resourceCulture);

        public static string LobbyPlayersHeaderLabel => ResourceManager.GetString("LobbyPlayersHeaderLabel", _resourceCulture);

        public static string LobbyFriendsHeaderLabel => ResourceManager.GetString("LobbyFriendsHeaderLabel", _resourceCulture);

        public static string LobbyLeaveButton => ResourceManager.GetString("LobbyLeaveButton", _resourceCulture);

        public static string LobbyOptionsButton => ResourceManager.GetString("LobbyOptionsButton", _resourceCulture);

        public static string LobbyPlayButton => ResourceManager.GetString("LobbyPlayButton", _resourceCulture);

        public static string LobbyDefaultPlayerName => ResourceManager.GetString("LobbyDefaultPlayerName", _resourceCulture);

        public static string LobbyHostRoleLabel => ResourceManager.GetString("LobbyHostRoleLabel", _resourceCulture);

        public static string LobbyConnectedRoleLabel => ResourceManager.GetString("LobbyConnectedRoleLabel", _resourceCulture);

        public static string LobbyErrorNotFound => ResourceManager.GetString("LobbyErrorNotFound", _resourceCulture);

        public static string LobbyErrorFull => ResourceManager.GetString("LobbyErrorFull", _resourceCulture);

        public static string LobbyErrorConnectionFailed => ResourceManager.GetString("LobbyErrorConnectionFailed", _resourceCulture);

        public static string LobbyChatHeaderLabel => ResourceManager.GetString("LobbyChatHeaderLabel", _resourceCulture);

        public static string LobbyChatPlaceholder => ResourceManager.GetString("LobbyChatPlaceholder", _resourceCulture);

        public static string LobbyChatSendButton => ResourceManager.GetString("LobbyChatSendButton", _resourceCulture);

        public static string LobbyChatMessageFormat => ResourceManager.GetString("LobbyChatMessageFormat", _resourceCulture);

        public static string MatchTitleLabel => ResourceManager.GetString("MatchTitleLabel", _resourceCulture);

        public static string MatchIdFormat => ResourceManager.GetString("MatchIdFormat", _resourceCulture);

        public static string MatchPlayersHeaderLabel => ResourceManager.GetString("MatchPlayersHeaderLabel", _resourceCulture);

        public static string MatchBoardPlaceholderLabel => ResourceManager.GetString("MatchBoardPlaceholderLabel", _resourceCulture);

        public static string MatchLeaveButton => ResourceManager.GetString("MatchLeaveButton", _resourceCulture);

        public static string LobbyInviteButton => ResourceManager.GetString("LobbyInviteButton", _resourceCulture);

        public static string LobbyInvitedButton => ResourceManager.GetString("LobbyInvitedButton", _resourceCulture);

        public static string LobbyNoFriendsMessage => ResourceManager.GetString("LobbyNoFriendsMessage", _resourceCulture);

        public static string LobbyFriendsGuestDisabled => ResourceManager.GetString("LobbyFriendsGuestDisabled", _resourceCulture);

        public static string LobbyFriendOnlineStatus => ResourceManager.GetString("LobbyFriendOnlineStatus", _resourceCulture);

        public static string LobbyFriendOfflineStatus => ResourceManager.GetString("LobbyFriendOfflineStatus", _resourceCulture);

        public static string GlobalGameTitle => ResourceManager.GetString("GlobalGameTitle", _resourceCulture);
        public static string ProfileTitle => ResourceManager.GetString("ProfileTitle", _resourceCulture);

        public static string ProfileIdentifier => ResourceManager.GetString("ProfileIdentifier", _resourceCulture);

        public static string ProfileMatchesPlayed => ResourceManager.GetString("ProfileMatchesPlayed", _resourceCulture);

        public static string ProfileMatchesWon => ResourceManager.GetString("ProfileMatchesWon", _resourceCulture);

        public static string ProfileBack => ResourceManager.GetString("ProfileBack", _resourceCulture);

        public static string ProfileChangePassword => ResourceManager.GetString("ProfileChangePassword", _resourceCulture);

        public static string ProfilePasswordPending => ResourceManager.GetString("ProfilePasswordPending", _resourceCulture);

        public static string ProfileLoadError => ResourceManager.GetString("ProfileLoadError", _resourceCulture);

        public static string ProfileRefresh => ResourceManager.GetString("ProfileRefresh", _resourceCulture);

        public static string ProfileStatisticUnavailable => ResourceManager.GetString("ProfileStatisticUnavailable", _resourceCulture);
        public static string ViewNotFound => ResourceManager.GetString("ViewNotFound", _resourceCulture);
        public static string FriendsTitle => ResourceManager.GetString("FriendsTitle", _resourceCulture);

        public static string FriendsEmpty => ResourceManager.GetString("FriendsEmpty", _resourceCulture);

        public static string FriendsLoading => ResourceManager.GetString("FriendsLoading", _resourceCulture);

        public static string FriendsLoadError => ResourceManager.GetString("FriendsLoadError", _resourceCulture);

        public static string FriendsUsernameRequired => ResourceManager.GetString("FriendsUsernameRequired", _resourceCulture);

        public static string FriendsSending => ResourceManager.GetString("FriendsSending", _resourceCulture);

        public static string FriendsRequestSent => ResourceManager.GetString("FriendsRequestSent", _resourceCulture);

        public static string FriendsRequestRejected => ResourceManager.GetString("FriendsRequestRejected", _resourceCulture);

        public static string FriendsLoginRequired => ResourceManager.GetString("FriendsLoginRequired", _resourceCulture);

        public static string FriendsUsernamePlaceholder => ResourceManager.GetString("FriendsUsernamePlaceholder", _resourceCulture);

        public static string FriendsAdd => ResourceManager.GetString("FriendsAdd", _resourceCulture);

        public static string InboxTitle => ResourceManager.GetString("InboxTitle", _resourceCulture);

        public static string InboxPendingNotifications =>
            ResourceManager.GetString("InboxPendingNotifications", _resourceCulture);

        public static string InboxFriendRequests => ResourceManager.GetString("InboxFriendRequests", _resourceCulture);

        public static string InboxLoading => ResourceManager.GetString("InboxLoading", _resourceCulture);

        public static string InboxEmpty => ResourceManager.GetString("InboxEmpty", _resourceCulture);

        public static string InboxSelectRequest => ResourceManager.GetString("InboxSelectRequest", _resourceCulture);

        public static string InboxSaving => ResourceManager.GetString("InboxSaving", _resourceCulture);

        public static string InboxAccept => ResourceManager.GetString("InboxAccept", _resourceCulture);

        public static string InboxReject => ResourceManager.GetString("InboxReject", _resourceCulture);

        public static string InboxConnectionError => ResourceManager.GetString("InboxConnectionError", _resourceCulture);

        public static string InboxRequestUnavailable => ResourceManager.GetString("InboxRequestUnavailable", _resourceCulture);

        public static string InboxLobbyInvitations => ResourceManager.GetString("InboxLobbyInvitations", _resourceCulture);

        public static string InboxLobbyCode => ResourceManager.GetString("InboxLobbyCode", _resourceCulture);

        public static string InboxInvitationUnavailable => ResourceManager.GetString("InboxInvitationUnavailable", _resourceCulture);

        public static string VerificationServerOutdated => ResourceManager.GetString("VerificationServerOutdated", _resourceCulture);

        public static string VerificationEmailError => ResourceManager.GetString("VerificationEmailError", _resourceCulture);

        public static string VerificationPendingError => ResourceManager.GetString("VerificationPendingError", _resourceCulture);

        public static string VerificationCodeError => ResourceManager.GetString("VerificationCodeError", _resourceCulture);

        public static string VerificationResendError => ResourceManager.GetString("VerificationResendError", _resourceCulture);

        public static string VerificationSent => ResourceManager.GetString("VerificationSent", _resourceCulture);

        public static string VerificationInstructions => ResourceManager.GetString("VerificationInstructions", _resourceCulture);

        public static string VerificationCodeLabel => ResourceManager.GetString("VerificationCodeLabel", _resourceCulture);

        public static string VerificationConfirm => ResourceManager.GetString("VerificationConfirm", _resourceCulture);

        public static string VerificationResend => ResourceManager.GetString("VerificationResend", _resourceCulture);

        public static string MatchConnecting => ResourceManager.GetString("MatchConnecting", _resourceCulture);

        public static string MatchSynchronized => ResourceManager.GetString("MatchSynchronized", _resourceCulture);

        public static string MatchConnectionError => ResourceManager.GetString("MatchConnectionError", _resourceCulture);

        public static string MatchUnavailable => ResourceManager.GetString("MatchUnavailable", _resourceCulture);

        public static string MatchAccessDenied => ResourceManager.GetString("MatchAccessDenied", _resourceCulture);

        public static string MatchCurrentTurnFormat => ResourceManager.GetString("MatchCurrentTurnFormat", _resourceCulture);

        public static string MatchStandardRules => ResourceManager.GetString("MatchStandardRules", _resourceCulture);

        public static string MatchFastRules => ResourceManager.GetString("MatchFastRules", _resourceCulture);

        public static string MatchRulesFormat => ResourceManager.GetString("MatchRulesFormat", _resourceCulture);

        public static string MatchCellFormat => ResourceManager.GetString("MatchCellFormat", _resourceCulture);

        public static string MatchParticipantConnected => ResourceManager.GetString("MatchParticipantConnected", _resourceCulture);

        public static string MatchParticipantDisconnected => ResourceManager.GetString("MatchParticipantDisconnected", _resourceCulture);

        public static string MatchReconnect => ResourceManager.GetString("MatchReconnect", _resourceCulture);

        public static string MatchBoardLabel => ResourceManager.GetString("MatchBoardLabel", _resourceCulture);

        public static string MatchRollDice => ResourceManager.GetString("MatchRollDice", _resourceCulture);

        public static string MatchNoRoll => ResourceManager.GetString("MatchNoRoll", _resourceCulture);

        public static string MatchRollPrompt => ResourceManager.GetString("MatchRollPrompt", _resourceCulture);

        public static string MatchDiceFormat => ResourceManager.GetString("MatchDiceFormat", _resourceCulture);

        public static string MatchDiceSeparator => ResourceManager.GetString("MatchDiceSeparator", _resourceCulture);

        public static string MatchPairSeparator => ResourceManager.GetString("MatchPairSeparator", _resourceCulture);

        public static string MatchPairOptionFormat => ResourceManager.GetString("MatchPairOptionFormat", _resourceCulture);

        public static string MatchChoosePairPrompt => ResourceManager.GetString("MatchChoosePairPrompt", _resourceCulture);

        public static string MatchSelectedPairFormat => ResourceManager.GetString("MatchSelectedPairFormat", _resourceCulture);

        public static string MatchActionRejected => ResourceManager.GetString("MatchActionRejected", _resourceCulture);

        public static string MatchTemporaryMarkersFormat => ResourceManager.GetString("MatchTemporaryMarkersFormat", _resourceCulture);

        public static string MatchMarkerLegend => ResourceManager.GetString("MatchMarkerLegend", _resourceCulture);

        public static string MatchChooseColumnPrompt => ResourceManager.GetString("MatchChooseColumnPrompt", _resourceCulture);

        public static string MatchAdvanceColumnFormat => ResourceManager.GetString("MatchAdvanceColumnFormat", _resourceCulture);

        public static string MatchNoLegalAdvance => ResourceManager.GetString("MatchNoLegalAdvance", _resourceCulture);

        public static string MatchTemporaryMarkerFormat => ResourceManager.GetString("MatchTemporaryMarkerFormat", _resourceCulture);

        public static string MatchStopTurn => ResourceManager.GetString("MatchStopTurn", _resourceCulture);

        public static string MatchTurnSavedFormat => ResourceManager.GetString("MatchTurnSavedFormat", _resourceCulture);

        public static string MatchTurnBustedFormat => ResourceManager.GetString("MatchTurnBustedFormat", _resourceCulture);

        public static string MatchFinished => ResourceManager.GetString("MatchFinished", _resourceCulture);

        public static string MatchWinnerFormat => ResourceManager.GetString("MatchWinnerFormat", _resourceCulture);

        public static string MatchClaimedMark => ResourceManager.GetString("MatchClaimedMark", _resourceCulture);

        public static string MatchColumnClaimedFormat => ResourceManager.GetString("MatchColumnClaimedFormat", _resourceCulture);

        public static string MatchClaimedCountFormat => ResourceManager.GetString("MatchClaimedCountFormat", _resourceCulture);

        public static string MatchResultReturnButton => ResourceManager.GetString("MatchResultReturnButton", _resourceCulture);

        public static string MatchResultReturnError => ResourceManager.GetString("MatchResultReturnError", _resourceCulture);

        public static string LobbyWaitingForReturns => ResourceManager.GetString("LobbyWaitingForReturns", _resourceCulture);

        public static string LeaderboardLoadingLabel => ResourceManager.GetString("LeaderboardLoadingLabel", _resourceCulture);

        public static string LeaderboardEmptyLabel => ResourceManager.GetString("LeaderboardEmptyLabel", _resourceCulture);

        public static string LeaderboardOrderingRuleLabel => ResourceManager.GetString("LeaderboardOrderingRuleLabel", _resourceCulture);

        public static string LeaderboardSortButton => ResourceManager.GetString("LeaderboardSortButton", _resourceCulture);

        public static string LeaderboardRefreshButton => ResourceManager.GetString("LeaderboardRefreshButton", _resourceCulture);

        public static string LeaderboardPlayerLabel => ResourceManager.GetString("LeaderboardPlayerLabel", _resourceCulture);

        public static string LeaderboardWinsLabel => ResourceManager.GetString("LeaderboardWinsLabel", _resourceCulture);

        public static string LeaderboardColumnsLabel => ResourceManager.GetString("LeaderboardColumnsLabel", _resourceCulture);

        public static string LobbyRulesLabel => ResourceManager.GetString("LobbyRulesLabel", _resourceCulture);

        public static string LobbySettingsHostHint => ResourceManager.GetString("LobbySettingsHostHint", _resourceCulture);

        public static string LobbyFastRules => ResourceManager.GetString("LobbyFastRules", _resourceCulture);

        public static string LobbySettingsSaved => ResourceManager.GetString("LobbySettingsSaved", _resourceCulture);

        public static string LobbyTurnSecondsLabel => ResourceManager.GetString("LobbyTurnSecondsLabel", _resourceCulture);

        public static string LobbySettingsFailed => ResourceManager.GetString("LobbySettingsFailed", _resourceCulture);

        public static string LobbyStandardRules => ResourceManager.GetString("LobbyStandardRules", _resourceCulture);

        public static string LobbySaveSettings => ResourceManager.GetString("LobbySaveSettings", _resourceCulture);

        public static string LobbyRulesSummary => ResourceManager.GetString("LobbyRulesSummary", _resourceCulture);

        public static string MatchTimeRemainingFormat => ResourceManager.GetString("MatchTimeRemainingFormat", _resourceCulture);

        public static string MatchTurnTimedOutFormat => ResourceManager.GetString("MatchTurnTimedOutFormat", _resourceCulture);

        public static string ProfileSaved => ResourceManager.GetString("ProfileSaved", _resourceCulture);

        public static string ProfileSaveError => ResourceManager.GetString("ProfileSaveError", _resourceCulture);

        public static string ProfileNicknameInvalid => ResourceManager.GetString("ProfileNicknameInvalid", _resourceCulture);

        public static string ProfileAvatarCatalog => ResourceManager.GetString("ProfileAvatarCatalog", _resourceCulture);

        public static string ProfileEditNickname => ResourceManager.GetString("ProfileEditNickname", _resourceCulture);

        public static string ProfileNicknamePlaceholder => ResourceManager.GetString("ProfileNicknamePlaceholder", _resourceCulture);

        public static string ProfileSave => ResourceManager.GetString("ProfileSave", _resourceCulture);

        public static string ProfileAvatarExplorer => ResourceManager.GetString("ProfileAvatarExplorer", _resourceCulture);

        public static string ProfileCancel => ResourceManager.GetString("ProfileCancel", _resourceCulture);

        public static string ProfileAvatarTower => ResourceManager.GetString("ProfileAvatarTower", _resourceCulture);

        public static string ProfileAvatarCrown => ResourceManager.GetString("ProfileAvatarCrown", _resourceCulture);

        public static string ProfileNicknameHint => ResourceManager.GetString("ProfileNicknameHint", _resourceCulture);

        public static string ProfileAvatarDice => ResourceManager.GetString("ProfileAvatarDice", _resourceCulture);

        public static string ProfileAvatarDefault => ResourceManager.GetString("ProfileAvatarDefault", _resourceCulture);

        public static string ProfileChooseAvatar => ResourceManager.GetString("ProfileChooseAvatar", _resourceCulture);

        public static string ProfileLogout => ResourceManager.GetString("ProfileLogout", _resourceCulture);

        public static string MatchLeaveError => ResourceManager.GetString("MatchLeaveError", _resourceCulture);

        public static string MatchLeaving => ResourceManager.GetString("MatchLeaving", _resourceCulture);

        public static string MatchCancelledNoWinner => ResourceManager.GetString("MatchCancelledNoWinner", _resourceCulture);

        public static string MatchParticipantReconnectingFormat => ResourceManager.GetString("MatchParticipantReconnectingFormat", _resourceCulture);

        public static string MatchReconnectGraceFormat => ResourceManager.GetString("MatchReconnectGraceFormat", _resourceCulture);

        public static string MatchResultMenuButton => ResourceManager.GetString("MatchResultMenuButton", _resourceCulture);

        public static string MatchReconnectUnavailable => ResourceManager.GetString("MatchReconnectUnavailable", _resourceCulture);

        public static string MatchWinnerByAbandonmentFormat => ResourceManager.GetString("MatchWinnerByAbandonmentFormat", _resourceCulture);

        public static string MatchParticipantAbandoned => ResourceManager.GetString("MatchParticipantAbandoned", _resourceCulture);

        public static string ProfileHistoryVictory => ResourceManager.GetString("ProfileHistoryVictory", _resourceCulture);

        public static string ProfileHistoryEmpty => ResourceManager.GetString("ProfileHistoryEmpty", _resourceCulture);

        public static string ProfileHistoryCancelled => ResourceManager.GetString("ProfileHistoryCancelled", _resourceCulture);

        public static string ProfileHistoryResultUnavailable => ResourceManager.GetString("ProfileHistoryResultUnavailable", _resourceCulture);

        public static string ProfileHistoryAbandonment => ResourceManager.GetString("ProfileHistoryAbandonment", _resourceCulture);

        public static string ProfileHistoryDefeat => ResourceManager.GetString("ProfileHistoryDefeat", _resourceCulture);

        public static string ProfileHistoryColumnVictory => ResourceManager.GetString("ProfileHistoryColumnVictory", _resourceCulture);

        public static string ProfileHistoryCompleted => ResourceManager.GetString("ProfileHistoryCompleted", _resourceCulture);

        public static string ProfileHistoryTitle => ResourceManager.GetString("ProfileHistoryTitle", _resourceCulture);

        public static string ProfileHistoryMatchFormat => ResourceManager.GetString("ProfileHistoryMatchFormat", _resourceCulture);

        public static string ProfileHistoryDateFormat => ResourceManager.GetString("ProfileHistoryDateFormat", _resourceCulture);

        public static string ProfileHistoryColumnsFormat => ResourceManager.GetString("ProfileHistoryColumnsFormat", _resourceCulture);

        public static string ProfileCurrentPasswordPlaceholder => ResourceManager.GetString("ProfileCurrentPasswordPlaceholder", _resourceCulture);

        public static string ProfileNewPasswordPlaceholder => ResourceManager.GetString("ProfileNewPasswordPlaceholder", _resourceCulture);

        public static string ProfileConfirmPasswordPlaceholder => ResourceManager.GetString("ProfileConfirmPasswordPlaceholder", _resourceCulture);

        public static string ProfilePasswordHint => ResourceManager.GetString("ProfilePasswordHint", _resourceCulture);

        public static string ProfilePasswordEmptyError => ResourceManager.GetString("ProfilePasswordEmptyError", _resourceCulture);

        public static string ProfilePasswordMismatchError => ResourceManager.GetString("ProfilePasswordMismatchError", _resourceCulture);

        public static string ProfilePasswordPolicyError => ResourceManager.GetString("ProfilePasswordPolicyError", _resourceCulture);

        public static string ProfilePasswordCurrentWrongError => ResourceManager.GetString("ProfilePasswordCurrentWrongError", _resourceCulture);

        public static string ProfilePasswordSameError => ResourceManager.GetString("ProfilePasswordSameError", _resourceCulture);

        public static string ProfilePasswordSaved => ResourceManager.GetString("ProfilePasswordSaved", _resourceCulture);

        public static string LoginForgotPasswordButton => ResourceManager.GetString("LoginForgotPasswordButton", _resourceCulture);

        public static string ForgotPasswordTitle => ResourceManager.GetString("ForgotPasswordTitle", _resourceCulture);

        public static string ForgotPasswordEmailInstructions => ResourceManager.GetString("ForgotPasswordEmailInstructions", _resourceCulture);

        public static string ForgotPasswordEmailPlaceholder => ResourceManager.GetString("ForgotPasswordEmailPlaceholder", _resourceCulture);

        public static string ForgotPasswordSendCodeButton => ResourceManager.GetString("ForgotPasswordSendCodeButton", _resourceCulture);

        public static string ForgotPasswordResetInstructions => ResourceManager.GetString("ForgotPasswordResetInstructions", _resourceCulture);

        public static string ForgotPasswordConfirmButton => ResourceManager.GetString("ForgotPasswordConfirmButton", _resourceCulture);

        public static string ForgotPasswordCodeSent => ResourceManager.GetString("ForgotPasswordCodeSent", _resourceCulture);

        public static string ForgotPasswordEmailNotFound => ResourceManager.GetString("ForgotPasswordEmailNotFound", _resourceCulture);

        public static string ForgotPasswordEmailInvalid => ResourceManager.GetString("ForgotPasswordEmailInvalid", _resourceCulture);

        public static string ForgotPasswordResetError => ResourceManager.GetString("ForgotPasswordResetError", _resourceCulture);

        public static string ForgotPasswordSuccess => ResourceManager.GetString("ForgotPasswordSuccess", _resourceCulture);

        public static string MatchResultAbandonedNotice => ResourceManager.GetString("MatchResultAbandonedNotice", _resourceCulture);

        public static string MatchLeaveConfirmTitle => ResourceManager.GetString("MatchLeaveConfirmTitle", _resourceCulture);

        public static string MatchLeaveConfirmMessage => ResourceManager.GetString("MatchLeaveConfirmMessage", _resourceCulture);

        public static string MatchLeaveConfirmButton => ResourceManager.GetString("MatchLeaveConfirmButton", _resourceCulture);

        public static string MatchLeaveCancelButton => ResourceManager.GetString("MatchLeaveCancelButton", _resourceCulture);

        public static string SettingsAudioLabel => ResourceManager.GetString("SettingsAudioLabel", _resourceCulture);

        public static string SettingsMusicEnabled => ResourceManager.GetString("SettingsMusicEnabled", _resourceCulture);

        public static string SettingsConquestSoundsEnabled =>
            ResourceManager.GetString("SettingsConquestSoundsEnabled", _resourceCulture);

        public static string SettingsAudioSaved => ResourceManager.GetString("SettingsAudioSaved", _resourceCulture);

        public static string SettingsAudioSaveError =>
            ResourceManager.GetString("SettingsAudioSaveError", _resourceCulture);

        public static string RefreshCooldownFormat =>
            ResourceManager.GetString("RefreshCooldownFormat", _resourceCulture);

    }
}
