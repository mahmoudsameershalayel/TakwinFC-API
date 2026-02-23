using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Takwin.Data.DBEntities;
using TakwinFC.Data.Enums;

namespace TakwinFC.Infrastructure.DTOs.AuthDTOs
{
    public class RegisterUserDto
    {
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string ConfirmPassword { get; set; } = string.Empty;
        public string? AcademyName { get; set; }
        public bool AcceptTerms { get; set; }
        public SubscriptionPlanType PlanType { get; set; }
    }
}
