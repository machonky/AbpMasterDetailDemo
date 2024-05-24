using AutoMapper;
using MasterDetailDemo.MasterEntities;
using MasterDetailDemo.Web.Pages.MasterEntities;
using MasterDetailDemo.Web.Pages.MasterEntities.Components.DetailEntities;

namespace MasterDetailDemo.Web.Profiles.MasterEntities;

public class MasterEntityWebAutoMapperProfile : Profile
{
    public MasterEntityWebAutoMapperProfile()
    {
        CreateMap<CreateEditMasterEntityViewModel, CreateUpdateMasterEntityDto>();
        CreateMap<MasterEntityDto, CreateEditMasterEntityViewModel>();
        CreateMap<CreateEditDetailEntityViewModel, CreateUpdateDetailEntityDto>();
        CreateMap<DetailEntityDto, CreateEditDetailEntityViewModel>();
    }
}