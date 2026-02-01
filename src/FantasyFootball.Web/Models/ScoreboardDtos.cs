namespace FantasyFootball.Web.Models;

public record RosterSlotDto(
    int slotId,
    string position,
    string playerName,
    string? nflTeam,
    decimal score,
    decimal projectedPoints
);

public record TeamStandingDto(
    string teamId,
    string teamName,
    decimal totalScore,
    decimal totalProjectedPoints,
    List<RosterSlotDto> roster
);
