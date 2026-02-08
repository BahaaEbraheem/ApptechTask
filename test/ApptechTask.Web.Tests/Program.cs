using Microsoft.AspNetCore.Builder;
using ApptechTask;
using Volo.Abp.AspNetCore.TestBase;

var builder = WebApplication.CreateBuilder();
builder.Environment.ContentRootPath = GetWebProjectContentRootPathHelper.Get("ApptechTask.Web.csproj"); 
await builder.RunAbpModuleAsync<ApptechTaskWebTestModule>(applicationName: "ApptechTask.Web");

public partial class Program
{
}
