using Microsoft.AspNetCore.Identity;
using System.Text.Json;
using Takwin.Data.DBEntities.Identity;
namespace TakwinFC.Infrastructure.Helpers
{
    public static class PasswordHistoryHelper
    {
        public static List<string> GetPasswordHistory(string? passwordHistoryJson)
        {
            if (string.IsNullOrWhiteSpace(passwordHistoryJson))
                return new List<string>();

            return JsonSerializer.Deserialize<List<string>>(passwordHistoryJson) ?? new List<string>();
        }

        public static bool IsPasswordInHistory(IPasswordHasher<ApplicationUser> hasher,
            ApplicationUser user, string newPassword, List<string> history)
        {
            foreach (var oldHash in history)
            {
                var result = hasher.VerifyHashedPassword(user, oldHash, newPassword);
                if (result == PasswordVerificationResult.Success ||
                    result == PasswordVerificationResult.SuccessRehashNeeded)
                {
                    return true;
                }
            }
            return false;
        }

        public static string UpdatePasswordHistory(string currentHash, string? existingHistoryJson)
        {
            var history = GetPasswordHistory(existingHistoryJson);
            history.Insert(0, currentHash);
            var updatedHistory = history.Take(5).ToList();
            return JsonSerializer.Serialize(updatedHistory);
        }
    }
}
