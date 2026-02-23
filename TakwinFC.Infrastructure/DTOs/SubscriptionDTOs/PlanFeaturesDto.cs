using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TakwinFC.Infrastructure.DTOs.SubscriptionDTOs
{
    public class PlanFeaturesDto
    {
        public object MaxPlayers { get; set; } = 0;
        public object MaxTeams { get; set; } = 0;
        public object MaxCoaches { get; set; } = 0;
        public string Storage { get; set; } = string.Empty;
    }
}
