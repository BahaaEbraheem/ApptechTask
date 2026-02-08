using Riok.Mapperly.Abstractions;
using Volo.Abp.Mapperly;
using ApptechTask.Books;

namespace ApptechTask.Web;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class ApptechTaskWebMappers : MapperBase<BookDto, CreateUpdateBookDto>
{
    public override partial CreateUpdateBookDto Map(BookDto source);

    public override partial void Map(BookDto source, CreateUpdateBookDto destination);
}
