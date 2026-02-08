using ApptechTask.Samples;
using Xunit;

namespace ApptechTask.EntityFrameworkCore.Applications;

[Collection(ApptechTaskTestConsts.CollectionDefinitionName)]
public class EfCoreSampleAppServiceTests : SampleAppServiceTests<ApptechTaskEntityFrameworkCoreTestModule>
{

}
