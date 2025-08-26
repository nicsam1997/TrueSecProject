using MongoDB.Driver;
using Testcontainers.MongoDb;
using Xunit;

namespace TrueSecProject.UnitTests.Fixtures;

public class MongoDbFixture : IAsyncLifetime
{
    private readonly MongoDbContainer _mongoDbContainer;
    public IMongoClient? Client { get; private set; }

    public MongoDbFixture()
    {
         _mongoDbContainer = new MongoDbBuilder()
            .WithImage("mongo:latest")
            .Build();
    }

    public async Task InitializeAsync()
    {
        await _mongoDbContainer.StartAsync();
        
        Client = new MongoClient(_mongoDbContainer.GetConnectionString());
    }

    public async Task DisposeAsync()
    {
        await _mongoDbContainer.DisposeAsync();
    }
}