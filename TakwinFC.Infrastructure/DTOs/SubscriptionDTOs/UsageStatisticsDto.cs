using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TakwinFC.Infrastructure.DTOs.SubscriptionDTOs
{
    public class UsageStatisticsDto
    {
        public int CurrentPlayers { get; set; }
        public object MaxPlayers { get; set; } = 0;
        public int CurrentTeams { get; set; }
        public object MaxTeams { get; set; } = 0;
        public int CurrentCoaches { get; set; }
        public object MaxCoaches { get; set; } = 0;
        public string StorageUsed { get; set; } = string.Empty;
        public string StorageLimit { get; set; } = string.Empty;
    }
}
