using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Takwin.Data.DBEntities;
using Takwin.Data.DBEntities.Identity;
using TakwinFC.Data.DBEntities;
using TakwinFC.Data.Enums;
using TakwinFC.Infrastructure.DTOs.BranchDTOs;
using TakwinFC.Infrastructure.DTOs.PlayerDTOs;
using TakwinFC.Infrastructure.DTOs.SubscriptionDTOs;
using TakwinFC.Infrastructure.DTOs.TeamDTOs;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace TakwinFC.Infrastructure.Helpers
{
    public class TakwinFCProfile : Profile
    {
        public TakwinFCProfile()
        {

            // Branch
            CreateMap<Branch, BranchDto>().ForMember(dest => dest.CreatedAtDate, opt => opt.MapFrom(src => src.CreatedAt.ToString("yyyy-MM-dd")))
                                          .ForMember(dest => dest.CreatedAtTime, opt => opt.MapFrom(src => src.CreatedAt.ToString("HH:mm tt")))
                                          .ForMember(dest => dest.Facilities,
                                              opt => opt.MapFrom(src =>
                                                  src.Facilities.Select(f => f.Name).ToList()
                                            ))
                                          .ReverseMap();
            CreateMap<BranchForCreateUpdateDto, Branch>()
                .ForMember(dest => dest.MaxCapacity,
                    opt => opt.MapFrom(src => src.Capacity))

                .ForMember(dest => dest.Facilities,
                    opt => opt.MapFrom(src =>
                        src.Facilities.Select(f => new BranchFacility
                        {
                            Name = f
                        }).ToList()
                    ));

            // Subscription
            CreateMap<Subscription, SubscriptionDto>()
                .ForMember(dest => dest.DaysRemaining, opt => opt.MapFrom(src => (src.EndDate - DateTime.UtcNow).Days))
                .ForMember(dest => dest.Plan, opt => opt.MapFrom(src => src.SubscriptionPlan));

            // Subscription Plan
            CreateMap<SubscriptionPlan, SubscriptionPlanDto>()
                .ForMember(dest => dest.Features, opt => opt.MapFrom(src => new PlanFeaturesDto
                {
                    MaxPlayers = src.MaxPlayers == 0 ? "unlimited" : (object)src.MaxPlayers,
                    MaxTeams = src.MaxTeams == 0 ? "unlimited" : (object)src.MaxTeams,
                    MaxCoaches = src.MaxCoaches == 0 ? "unlimited" : (object)src.MaxCoaches,
                    Storage = src.StorageGB == 0 ? "unlimited" : $"{src.StorageGB}GB"
                }));

            // Subscription Invoice
            CreateMap<SubscriptionInvoice, SubscriptionInvoiceDto>();

            // Team mappings
            CreateMap<Team, TeamDto>()
                .ForMember(dest => dest.BranchName, opt => opt.MapFrom(src => src.Branch != null ? src.Branch.Name : string.Empty))
                .ForMember(dest => dest.CoachName, opt => opt.MapFrom(src =>
                    src.Coach != null && src.Coach.User != null
                        ? $"{src.Coach.User.FirstName} {src.Coach.User.LastName}".Trim()
                        : null))
                .ForMember(dest => dest.CurrentPlayers, opt => opt.MapFrom(src => src.TeamPlayers.Count))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt.ToString("yyyy-MM-ddTHH:mm:ss.fffZ")))
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => src.UpdatedAt.HasValue ? src.UpdatedAt.Value.ToString("yyyy-MM-ddTHH:mm:ss.fffZ") : null));

            CreateMap<TeamForCreateDto, Team>()
                .ForMember(dest => dest.CurrentPlayers, opt => opt.MapFrom(src => 0))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => "active"))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.AcademyId, opt => opt.Ignore())
                .ForMember(dest => dest.Academy, opt => opt.Ignore())
                .ForMember(dest => dest.Branch, opt => opt.Ignore())
                .ForMember(dest => dest.Coach, opt => opt.Ignore())
                .ForMember(dest => dest.TeamPlayers, opt => opt.Ignore())
                .ForMember(dest => dest.TeamCoaches, opt => opt.Ignore())
                .ForMember(dest => dest.TrainingSessions, opt => opt.Ignore())
                .ForMember(dest => dest.Matches, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.IsActive, opt => opt.Ignore());

            CreateMap<TeamForUpdateDto, Team>()
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.Name, opt => opt.Condition(src => src.Name != null))
                .ForMember(dest => dest.BranchId, opt => opt.Condition(src => src.BranchId != null))
                .ForMember(dest => dest.Season, opt => opt.Condition(src => src.Season != null))
                .ForMember(dest => dest.AgeCategory, opt => opt.Condition(src => src.AgeCategory != null))
                .ForMember(dest => dest.Level, opt => opt.Condition(src => src.Level != null))
                .ForMember(dest => dest.Gender, opt => opt.Condition(src => src.Gender != null))
                .ForMember(dest => dest.MaxCapacity, opt => opt.Condition(src => src.MaxCapacity != null))
                .ForMember(dest => dest.Formation, opt => opt.Condition(src => src.Formation != null))
                .ForMember(dest => dest.KitColor, opt => opt.Condition(src => src.KitColor != null))
                .ForMember(dest => dest.CoachId, opt => opt.Condition(src => src.CoachId != null))
                .ForMember(dest => dest.ImageUrl, opt => opt.Condition(src => src.ImageUrl != null))
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.AcademyId, opt => opt.Ignore())
                .ForMember(dest => dest.CurrentPlayers, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.Academy, opt => opt.Ignore())
                .ForMember(dest => dest.Branch, opt => opt.Ignore())
                .ForMember(dest => dest.Coach, opt => opt.Ignore())
                .ForMember(dest => dest.TeamPlayers, opt => opt.Ignore())
                .ForMember(dest => dest.TeamCoaches, opt => opt.Ignore())
                .ForMember(dest => dest.TrainingSessions, opt => opt.Ignore())
                .ForMember(dest => dest.Matches, opt => opt.Ignore())
                .ForMember(dest => dest.Status, opt => opt.Ignore())
                .ForMember(dest => dest.IsActive, opt => opt.Ignore());

            // Player mappings
            CreateMap<Player, PlayerDto>()
                .ForMember(dest => dest.Age, opt => opt.MapFrom(src => src.Age))
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.FullName))
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.HasValue ? src.Gender.Value.ToString() : null))
                .ForMember(dest => dest.BloodType, opt => opt.MapFrom(src => src.BloodType.HasValue ? src.BloodType.Value.ToString() : null))
                .ForMember(dest => dest.ShirtSize, opt => opt.MapFrom(src => src.ShirtSize.HasValue ? src.ShirtSize.Value.ToString() : null))
                .ForMember(dest => dest.ShoeSize, opt => opt.MapFrom(src => src.ShoeSize.HasValue ? (int?)src.ShoeSize.Value : null))
                .ForMember(dest => dest.PrimaryPosition, opt => opt.MapFrom(src => src.PrimaryPosition.HasValue ? src.PrimaryPosition.Value.ToString() : null))
                .ForMember(dest => dest.SecondaryPosition, opt => opt.MapFrom(src => src.SecondaryPosition.HasValue ? src.SecondaryPosition.Value.ToString() : null))
                .ForMember(dest => dest.PreferredFoot, opt => opt.MapFrom(src => src.PreferredFoot.HasValue ? src.PreferredFoot.Value.ToString() : null))
                .ForMember(dest => dest.PreviousClubs, opt => opt.MapFrom(src =>
                    !string.IsNullOrWhiteSpace(src.PreviousClubs)
                        ? JsonSerializer.Deserialize<List<PreviousClubDto>>(src.PreviousClubs)
                        : new List<PreviousClubDto>()))
                .ForMember(dest => dest.Guardians, opt => opt.MapFrom(src => src.Guardians))
                .ForMember(dest => dest.Documents, opt => opt.MapFrom(src => src.Documents))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt.ToString("yyyy-MM-ddTHH:mm:ss.fffZ")))
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => src.UpdatedAt.HasValue ? src.UpdatedAt.Value.ToString("yyyy-MM-ddTHH:mm:ss.fffZ") : null));

            CreateMap<PlayerForCreateDto, Player>()
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => (Gender)src.Gender))
                .ForMember(dest => dest.BloodType, opt => opt.MapFrom(src => src.BloodType.HasValue ? (BloodType)src.BloodType.Value : (BloodType?)null))
                .ForMember(dest => dest.ShirtSize, opt => opt.MapFrom(src => src.ShirtSize.HasValue ? (ShirtSize)src.ShirtSize.Value : (ShirtSize?)null))
                .ForMember(dest => dest.ShoeSize, opt => opt.MapFrom(src => src.ShoeSize.HasValue ? (ShoeSize)src.ShoeSize.Value : (ShoeSize?)null))
                .ForMember(dest => dest.PrimaryPosition, opt => opt.MapFrom(src => src.PrimaryPosition.HasValue ? (Position)src.PrimaryPosition.Value : (Position?)null))
                .ForMember(dest => dest.SecondaryPosition, opt => opt.MapFrom(src => src.SecondaryPosition.HasValue ? (Position)src.SecondaryPosition.Value : (Position?)null))
                .ForMember(dest => dest.PreferredFoot, opt => opt.MapFrom(src => src.PreferredFoot.HasValue ? (PreferredFoot)src.PreferredFoot.Value : (PreferredFoot?)null))
                .ForMember(dest => dest.PreviousClubs, opt => opt.MapFrom(src =>
                    src.PreviousClubs != null && src.PreviousClubs.Any()
                        ? JsonSerializer.Serialize(src.PreviousClubs)
                        : null))
                .ForMember(dest => dest.RegistrationDate, opt => opt.MapFrom(src => src.RegistrationDate ?? DateTime.UtcNow))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => "active"))
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => true))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.AcademyId, opt => opt.Ignore())
                .ForMember(dest => dest.UserId, opt => opt.Ignore())
                .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.FirstNameEnglish))
                .ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.LastNameEnglish))
                .ForMember(dest => dest.Position, opt => opt.Ignore())
                .ForMember(dest => dest.Academy, opt => opt.Ignore())
                .ForMember(dest => dest.User, opt => opt.Ignore())
                .ForMember(dest => dest.Guardians, opt => opt.Ignore())
                .ForMember(dest => dest.TeamPlayers, opt => opt.Ignore())
                .ForMember(dest => dest.SessionAttendances, opt => opt.Ignore())
                .ForMember(dest => dest.MatchSquads, opt => opt.Ignore())
                .ForMember(dest => dest.MatchEvents, opt => opt.Ignore())
                .ForMember(dest => dest.Evaluations, opt => opt.Ignore())
                .ForMember(dest => dest.DevelopmentPlans, opt => opt.Ignore())
                .ForMember(dest => dest.PlayerFees, opt => opt.Ignore())
                .ForMember(dest => dest.Invoices, opt => opt.Ignore())
                .ForMember(dest => dest.Documents, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());

            CreateMap<PlayerForUpdateDto, Player>()
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.HasValue ? (Gender)src.Gender.Value : (Gender?)null))
                .ForMember(dest => dest.BloodType, opt => opt.MapFrom(src => src.BloodType.HasValue ? (BloodType)src.BloodType.Value : (BloodType?)null))
                .ForMember(dest => dest.ShirtSize, opt => opt.MapFrom(src => src.ShirtSize.HasValue ? (ShirtSize)src.ShirtSize.Value : (ShirtSize?)null))
                .ForMember(dest => dest.ShoeSize, opt => opt.MapFrom(src => src.ShoeSize.HasValue ? (ShoeSize)src.ShoeSize.Value : (ShoeSize?)null))
                .ForMember(dest => dest.PrimaryPosition, opt => opt.MapFrom(src => src.PrimaryPosition.HasValue ? (Position)src.PrimaryPosition.Value : (Position?)null))
                .ForMember(dest => dest.SecondaryPosition, opt => opt.MapFrom(src => src.SecondaryPosition.HasValue ? (Position)src.SecondaryPosition.Value : (Position?)null))
                .ForMember(dest => dest.PreferredFoot, opt => opt.MapFrom(src => src.PreferredFoot.HasValue ? (PreferredFoot)src.PreferredFoot.Value : (PreferredFoot?)null))
                .ForMember(dest => dest.PreviousClubs, opt => opt.MapFrom(src =>
                    src.PreviousClubs != null && src.PreviousClubs.Any()
                        ? JsonSerializer.Serialize(src.PreviousClubs)
                        : null))
                .ForMember(dest => dest.FirstName, opt => opt.Condition(src => src.FirstNameEnglish != null))
                .ForMember(dest => dest.LastName, opt => opt.Condition(src => src.LastNameEnglish != null))
                .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.FirstNameEnglish))
                .ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.LastNameEnglish))
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

            // PlayerGuardian mappings
            CreateMap<PlayerGuardian, PlayerGuardianDto>()
                .ForMember(dest => dest.RelationshipType, opt => opt.MapFrom(src =>
                    src.RelationshipType.HasValue ? src.RelationshipType.Value.ToString() : src.Relationship));

            CreateMap<PlayerGuardianForCreateDto, PlayerGuardian>()
                .ForMember(dest => dest.RelationshipType, opt => opt.MapFrom(src => (RelationshipType)src.RelationshipType))
                .ForMember(dest => dest.Relationship, opt => opt.MapFrom(src => ((RelationshipType)src.RelationshipType).ToString()))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.PlayerId, opt => opt.Ignore())
                .ForMember(dest => dest.UserId, opt => opt.Ignore())
                .ForMember(dest => dest.Player, opt => opt.Ignore())
                .ForMember(dest => dest.User, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());

            // Document mappings
            CreateMap<Document, PlayerDocumentDto>()
                .ForMember(dest => dest.DocumentType, opt => opt.MapFrom(src =>
                    src.DocumentTypeEnum.HasValue ? src.DocumentTypeEnum.Value.ToString() : src.DocumentType))
                .ForMember(dest => dest.UploadedBy, opt => opt.MapFrom(src =>
                    src.UploadedBy != null ? $"{src.UploadedBy.FirstName} {src.UploadedBy.LastName}".Trim() : null));
        }
    }
}
