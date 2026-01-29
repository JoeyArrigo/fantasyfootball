namespace FantasyFootball.Web.Models;

public record RosterSlotDto(
    int slotId,
    string position,
    string playerName,
    decimal score
);

public record TeamStandingDto(
    string teamId,
    string teamName,
    decimal totalScore,
    List<RosterSlotDto> roster
);
