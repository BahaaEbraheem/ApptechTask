using System.Threading.Tasks;
using Shouldly;
using Xunit;

namespace ApptechTask.Pages;

[Collection(ApptechTaskTestConsts.CollectionDefinitionName)]
public class Index_Tests : ApptechTaskWebTestBase
{
    [Fact]
    public async Task Welcome_Page()
    {
        var response = await GetResponseAsStringAsync("/");
        response.ShouldNotBeNull();
    }
}
