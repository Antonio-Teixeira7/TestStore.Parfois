using Xunit;

namespace TestStore.Parfois.IntegrationTests;

[CollectionDefinition("Integration")]
public class IntegrationTestCollection : ICollectionFixture<WebApplicationFactoryFixture>
{
}
