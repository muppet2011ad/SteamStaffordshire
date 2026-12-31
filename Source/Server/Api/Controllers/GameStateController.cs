using Microsoft.AspNetCore.Mvc;
using Townsend.SteamStaffordshire.Core.Domain;
using Townsend.SteamStaffordshire.Core.Repositories;

namespace Townsend.SteamStaffordshire.Api.Controllers;

[Route("/v1/{controller}")]
public sealed class GameStateController(IClientGameStateRepository clientGameStateRepository) : ControllerBase
{
    [HttpGet("{gameId}/{player}")]
    public ClientGameState GetGameState(Guid gameId, int player)
    {
        return _clientGameStateRepository.GetClientGameState(gameId, player);
    }
    
    private readonly IClientGameStateRepository _clientGameStateRepository = 
        clientGameStateRepository ?? throw new ArgumentNullException(nameof(clientGameStateRepository));
}