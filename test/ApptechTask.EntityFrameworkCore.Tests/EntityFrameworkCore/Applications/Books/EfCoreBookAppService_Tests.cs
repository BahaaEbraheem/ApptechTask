using ApptechTask.Books;
using Xunit;

namespace ApptechTask.EntityFrameworkCore.Applications.Books;

[Collection(ApptechTaskTestConsts.CollectionDefinitionName)]
public class EfCoreBookAppService_Tests : BookAppService_Tests<ApptechTaskEntityFrameworkCoreTestModule>
{

}