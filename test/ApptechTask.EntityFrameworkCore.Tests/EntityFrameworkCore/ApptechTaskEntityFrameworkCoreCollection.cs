using Xunit;

namespace ApptechTask.EntityFrameworkCore;

[CollectionDefinition(ApptechTaskTestConsts.CollectionDefinitionName)]
public class ApptechTaskEntityFrameworkCoreCollection : ICollectionFixture<ApptechTaskEntityFrameworkCoreFixture>
{

}
