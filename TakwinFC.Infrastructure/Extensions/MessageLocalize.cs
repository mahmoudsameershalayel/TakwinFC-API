using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TakwinFC.Infrastructure.Extensions
{
    public static class MessageLocalize
    {
        // General 
        public static string BadRequestNotFound => "The item not found!";
        public static string Failed => "The operation failed!";
        public static string Forbidden => "You are not authorize to make this action!";
        public static string BadRequest => "Error occured while executing request!";
        public static string NotFound => "NotFound";
        public static string Created => "The item created Successfully";
        public static string Success => "The operation completed Successfully";
        public static string ErrorSavingEntity => "Error occured while saving entity!!";
        public static string DataRetrievedSuccessfully => "Data retrieved successfully";
        public static string EmailAlreadyExists => "EmailAlreadyExists";
        public static string RegisterSuccess => "RegisterSuccess";
        public static string UnexpectedError => "UnexpectedError";
        public static string InvalidAcademy => "InvalidAcademy";



        // RegisterUserCommandValidator
        public static string FullNameRequired => "FullNameRequired";
        public static string FullNameLength => "FullNameLength";
        public static string EmailRequired => "EmailRequired";
        public static string EmailInvalid => "EmailInvalid";
        public static string PhoneRequired => "PhoneRequired";
        public static string PhoneInvalidEgyptian => "PhoneInvalidEgyptian";
        public static string PasswordRequired => "PasswordRequired";
        public static string PasswordMinLength => "PasswordMinLength";
        public static string PasswordUppercase => "PasswordUppercase";
        public static string PasswordDigit => "PasswordDigit";
        public static string PasswordSpecialChar => "PasswordSpecialChar";
        public static string PasswordsNotMatch => "PasswordsNotMatch";
        public static string TermsNotAccepted => "TermsNotAccepted";
        public static string AcademyRequired => "AcademyRequired";

        // VerifyEmailHandler
        public static string InvalidVerificationLink => "InvalidVerificationLink";
        public static string EmailAlreadyVerified => "EmailAlreadyVerified";
        public static string VerificationLinkExpired => "VerificationLinkExpired";
        public static string EmailVerifiedSuccess => "EmailVerifiedSuccess";

        // LoginHandler
        public static string TeacherAccountUnderReview => "TeacherAccountUnderReview";
        public static string AuthenticateSuccess => "AuthenticateSuccess";
        public static string AuthenticateFailed => "AuthenticateFailed";

        // ForgotPasswordHandler & ResetPasswordHandler
        public static string InvalidOrExpiredResetToken => "Invalid or expired reset token";
        public static string PasswordResetFailed => "Password reset failed";
        public static string PasswordResetSuccessfully => "Password reset successfully";
        public static string ForgotPasswordEmailSent => "Password reset email sent successfully";
        public static string PasswordReusedFromHistory => "Cannot reuse any of your last 5 passwords";

        // ChangePasswordHandler
        public static string OldPasswordIncorrect => "The old password is incorrect";
        public static string PasswordRecentlyUsed => "This password was recently used. Please choose a different password";
        public static string PasswordChangedSuccessfully => "Your password has been changed successfully";
        public static string PasswordsDoNotMatch => "New password and confirm password do not match";
        public static string NewPasswordSameAsOld => "New password must be different from the old password";
        public static string OldPasswordRequired => "Old password is required";
        public static string NewPasswordRequired => "New password is required";
        public static string ConfirmPasswordRequired => "Confirm password is required";
        public static string Unauthorized => "Unauthorized access";

        // CompleteProfile
        public static string UserNotFound => "UserNotFound";
        public static string AcademyNotFound => "AcademyNotFound";
        public static string Step1SavedSuccessfully => "Step1SavedSuccessfully";
        public static string Step2SavedSuccessfully => "Step2SavedSuccessfully";
        public static string Step3SavedSuccessfully => "Step3SavedSuccessfully";
        public static string Step4SavedSuccessfully => "Step4SavedSuccessfully";
        public static string ProfileCompletedSuccessfully => "ProfileCompletedSuccessfully";
        public static string InvalidRequest => "InvalidRequest";


        // Subscription
        public static string SubscriptionCancelled => "SubscriptionCancelled";
        public static string DowngradeFailed => "DowngradeFailed";
        public static string PlanChanged => "PlanChanged";
        public static string AutoRenewalToggled => "AutoRenewalToggled";
        public static string SubscriptionRenewed => "SubscriptionRenewed";
        public static string PlanIdRequired => "PlanIdRequired";

        // Team
        public static string TeamCreatedSuccessfully => "TeamCreatedSuccessfully";
        public static string TeamUpdatedSuccessfully => "TeamUpdatedSuccessfully";
        public static string TeamDeletedSuccessfully => "TeamDeletedSuccessfully";
        public static string TeamStatusUpdatedSuccessfully => "TeamStatusUpdatedSuccessfully";
        public static string TeamNotFound => "TeamNotFound";
        public static string TeamNameMustBeUnique => "TeamNameMustBeUnique";
        public static string CannotDeleteTeamWithPlayers => "CannotDeleteTeamWithPlayers";
        public static string CannotReduceCapacityBelowCurrentPlayers => "CannotReduceCapacityBelowCurrentPlayers";
        public static string CannotChangeBranchWithActivePlayers => "CannotChangeBranchWithActivePlayers";
        public static string BranchNotFound => "BranchNotFound";
        public static string BranchDoesNotBelongToAcademy => "BranchDoesNotBelongToAcademy";
        public static string CoachNotFound => "CoachNotFound";
        public static string CoachDoesNotBelongToAcademy => "CoachDoesNotBelongToAcademy";
        public static string CoachIsNotActive => "CoachIsNotActive";
        public static string InvalidAgeCategory => "InvalidAgeCategory";
        public static string InvalidLevel => "InvalidLevel";
        public static string InvalidGender => "InvalidGender";
        public static string InvalidFormation => "InvalidFormation";
        public static string InvalidKitColor => "InvalidKitColor";
        public static string InvalidSeason => "InvalidSeason";
        public static string InvalidBranchId => "InvalidBranchId";
        public static string InvalidCoachId => "InvalidCoachId";
        public static string InvalidImageUrl => "InvalidImageUrl";
        public static string NameIsRequired => "NameIsRequired";
        public static string NameMustBeBetween3And100Characters => "NameMustBeBetween3And100Characters";
        public static string NameMustBeAlphanumeric => "NameMustBeAlphanumeric";
        public static string BranchIdIsRequired => "BranchIdIsRequired";
        public static string SeasonIsRequired => "SeasonIsRequired";
        public static string AgeCategoryIsRequired => "AgeCategoryIsRequired";
        public static string LevelIsRequired => "LevelIsRequired";
        public static string GenderIsRequired => "GenderIsRequired";
        public static string MaxCapacityMustBeBetween10And30 => "MaxCapacityMustBeBetween10And30";
        public static string FormationIsRequired => "FormationIsRequired";
        public static string KitColorIsRequired => "KitColorIsRequired";
    }
}
