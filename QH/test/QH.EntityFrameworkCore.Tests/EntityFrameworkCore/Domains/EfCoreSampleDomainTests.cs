using QH.Samples;
using Xunit;

namespace QH.EntityFrameworkCore.Domains;

[Collection(QHTestConsts.CollectionDefinitionName)]
public class EfCoreSampleDomainTests : SampleDomainTests<QHEntityFrameworkCoreTestModule>
{

}
