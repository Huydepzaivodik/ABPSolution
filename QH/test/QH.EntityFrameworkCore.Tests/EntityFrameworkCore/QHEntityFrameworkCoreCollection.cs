using Xunit;

namespace QH.EntityFrameworkCore;

[CollectionDefinition(QHTestConsts.CollectionDefinitionName)]
public class QHEntityFrameworkCoreCollection : ICollectionFixture<QHEntityFrameworkCoreFixture>
{

}
