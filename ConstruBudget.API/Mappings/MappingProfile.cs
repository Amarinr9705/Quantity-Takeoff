using AutoMapper;
using ConstruBudget.API.DTOs.Requests;
using ConstruBudget.API.DTOs.Responses;
using ConstruBudget.Domain.Entities;
using ConstruBudget.Domain.Models;

namespace ConstruBudget.API.Mappings;

/// <summary>
/// Perfil de AutoMapper. Centraliza el mapeo entre entidades de dominio,
/// modelos de resultado y DTOs de entrada/salida.
/// </summary>
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // -------------------------------------------------- Chapter
        CreateMap<Chapter, ChapterResponse>();
        CreateMap<CreateChapterRequest, Chapter>();
        CreateMap<UpdateChapterRequest, Chapter>();

        // -------------------------------------------------- Activity
        CreateMap<Activity, ActivityResponse>()
            .ForCtorParam("ChapterName", opt => opt.MapFrom(a => a.Chapter != null ? a.Chapter.Name : string.Empty));
        CreateMap<CreateActivityRequest, Activity>();
        CreateMap<UpdateActivityRequest, Activity>();

        // -------------------------------------------------- Material
        CreateMap<Material, MaterialResponse>();
        CreateMap<CreateMaterialRequest, Material>();
        CreateMap<UpdateMaterialRequest, Material>();

        // -------------------------------------------------- Client
        CreateMap<Client, ClientResponse>();
        CreateMap<CreateClientRequest, Client>();
        CreateMap<UpdateClientRequest, Client>();

        // -------------------------------------------------- Project
        CreateMap<Project, ProjectResponse>()
            .ForCtorParam("ClientName", opt => opt.MapFrom(p => p.Client != null ? p.Client.Name : string.Empty));
        CreateMap<CreateProjectRequest, Project>();
        CreateMap<UpdateProjectRequest, Project>();

        // -------------------------------------------------- ProjectActivity
        CreateMap<ProjectActivity, ProjectActivityResponse>()
            .ForCtorParam("ActivityName", opt => opt.MapFrom(pa => pa.Activity != null ? pa.Activity.Name : string.Empty))
            .ForCtorParam("Unit", opt => opt.MapFrom(pa => pa.Activity != null ? pa.Activity.Unit : default))
            .ForCtorParam("ChapterName", opt => opt.MapFrom(pa =>
                pa.Activity != null && pa.Activity.Chapter != null ? pa.Activity.Chapter.Name : string.Empty));
        CreateMap<CreateProjectActivityRequest, ProjectActivity>();
        CreateMap<UpdateProjectActivityRequest, ProjectActivity>();

        // -------------------------------------------------- Budget (cabecera)
        CreateMap<Budget, BudgetHeaderResponse>();

        // -------------------------------------------------- Budget (resultado de cálculo)
        CreateMap<BudgetResult, BudgetResultDto>();
        CreateMap<BudgetActivityResult, BudgetActivityDto>();
        CreateMap<BudgetMaterialLine, BudgetMaterialLineDto>();
        CreateMap<BudgetMaterialTotal, BudgetMaterialTotalDto>();
    }
}
