using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Hosting.Server;
using Townsend.SteamStaffordshire.Core.Domain;
using Townsend.SteamStaffordshire.Core.Repositories;

var builder = WebApplication.CreateBuilder(args);

var gameState = new ServerGameState(4,
                                    [("birmingham", 4),
                                     ("coventry", 3),
                                     ("worcester", 2),
                                     ("kidderminster", 2),
                                     ("rb2", 1)],
                                    [("oxford", 2)]);

gameState = gameState
    .WithDeck(_ => ["location_birmingham", "location_redditch", "industry_wild", "industry_coalmine"])
    .WithGameState(gs => gs.WithLinks(_ => [new Link(0, "birmingham", "oxford"), 
                                            new Link(1, "kidderminster", "worcester", "rb2")])
                           .WithMarket("oxford", m => m.WithMerchants(ms =>
                           {
                               var newMerchants = ms.ToArray();

                               newMerchants[0] = new Merchant(Merchant.MerchantType.Any);
                               newMerchants[1] = new Merchant(Merchant.MerchantType.Pottery).WithHasBeer(false);

                               return newMerchants;
                           }))
                           .WithTurnOrder([0, 1, 2, 3])
                           .WithCity("birmingham", c => c.WithBuildings(bs => 
                               [bs[0], bs[1], new Building(BuildingType.IronWorks, 2, 2).WithResourceCount(3), bs[3]]))
                           .WithPlayerInfo(0, p => p.WithMoney(2).WithSpent(13))
                           .WithPlayerInfo(2, p => p.WithBuiltOrDeveloped(BuildingType.IronWorks, _ => 1)));

var repository = new InMemoryServerGameStateRepository();

repository.UpsertGameState(Guid.Empty, gameState);

builder.Services.AddSingleton<IServerGameStateRepository>(repository);

builder.Services.AddSingleton<IClientGameStateRepository, ClientGameStateRepository>();

builder.Services.AddControllers()
                .AddJsonOptions(o =>
                {
                    o.JsonSerializerOptions.IncludeFields = true;
                    o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
                });

builder.Services.AddHealthChecks();

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

//app.UseHttpsRedirection();
app.MapControllers();
app.UseHealthChecks("/health");

app.Run();
