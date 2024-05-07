using AutoMapper;

namespace MasterDetailDemo.MasterEntities;

public class MasterEntityAutoMapperProfile : Profile
{
    public MasterEntityAutoMapperProfile()
    {
        CreateMap<MasterEntity, MasterEntityDto>();
        CreateMap<CreateUpdateMasterEntityDto, MasterEntity>();
        CreateMap<DetailEntity, DetailEntityDto>();
        CreateMap<CreateUpdateDetailEntityDto, DetailEntity>();
    }
}