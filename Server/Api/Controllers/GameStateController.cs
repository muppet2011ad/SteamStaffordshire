using Microsoft.AspNetCore.Mvc;
using Townsend.SteamStaffordshire.Client.Domain;
using Townsend.SteamStaffordshire.Core.Repositories;

namespace Townsend.SteamStaffordshire.Api.Controllers;

[Route("/v1/{controller}")]
public sealed class GameStateController(IServerGameStateRepository serverGameStateRepository) : ControllerBase
{
    [HttpGet("{gameId}")]
    public ServerGameState GetGameState(Guid gameId)
    {
        return _serverGameStateRepository.GetGameState(gameId);
    }
    
    private readonly IServerGameStateRepository _serverGameStateRepository = 
        serverGameStateRepository ?? throw new ArgumentNullException(nameof(serverGameStateRepository));
}