using Microsoft.AspNetCore.Builder;
using MasterDetailDemo;
using Volo.Abp.AspNetCore.TestBase;

var builder = WebApplication.CreateBuilder();
await builder.RunAbpModuleAsync<MasterDetailDemoWebTestModule>();

public partial class Program
{
}
