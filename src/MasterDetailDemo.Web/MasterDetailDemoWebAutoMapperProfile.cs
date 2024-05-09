using AutoMapper;
using MasterDetailDemo.MasterEntities;
using MasterDetailDemo.Web.Pages.MasterEntities;

namespace MasterDetailDemo.Web;

public class MasterDetailDemoWebAutoMapperProfile : Profile
{
    public MasterDetailDemoWebAutoMapperProfile()
    {
        //Define your AutoMapper configuration here for the Web project.
        CreateMap<MasterEntityDto, MasterRowModel>();
        CreateMap<CreateEditDetailEntityViewModel, CreateUpdateDetailEntityDto>();
    }
}
