using ApptechTask.Samples;
using Xunit;

namespace ApptechTask.EntityFrameworkCore.Domains;

[Collection(ApptechTaskTestConsts.CollectionDefinitionName)]
public class EfCoreSampleDomainTests : SampleDomainTests<ApptechTaskEntityFrameworkCoreTestModule>
{

}
