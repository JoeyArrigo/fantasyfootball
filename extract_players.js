const fs = require('fs');

// Load existing players from seed data (manually extracted)
const existingPlayers = [
  { id: 1, name: "Jaxon Smith-Njigba", team: "SEA", position: "WR" },
  { id: 2, name: "Puka Nacua", team: "LAR", position: "WR" },
  { id: 3, name: "Kenneth Walker III", team: "SEA", position: "RB" },
  { id: 4, name: "Drake Maye", team: "NE", position: "QB" },
  { id: 5, name: "Matthew Stafford", team: "LAR", position: "QB" },
  { id: 6, name: "Sam Darnold", team: "SEA", position: "QB" },
  { id: 7, name: "RJ Harvey", team: "DEN", position: "RB" },
  { id: 8, name: "Davante Adams", team: "LAR", position: "WR" },
  { id: 9, name: "Kyren Williams", team: "LAR", position: "RB" },
  { id: 10, name: "Rhamondre Stevenson", team: "NE", position: "RB" },
  { id: 11, name: "Jarrett Stidham", team: "DEN", position: "QB" },
  { id: 12, name: "Stefon Diggs", team: "NE", position: "WR" },
  { id: 13, name: "Courtland Sutton", team: "DEN", position: "WR" },
  { id: 14, name: "Hunter Henry", team: "NE", position: "TE" },
  { id: 15, name: "Kayshon Boutte", team: "NE", position: "WR" },
  { id: 16, name: "AJ Barner", team: "SEA", position: "TE" },
  { id: 17, name: "TreVeyon Henderson", team: "NE", position: "RB" },
  { id: 18, name: "Pat Bryant", team: "DEN", position: "WR" },
  { id: 19, name: "Jason Myers", team: "SEA", position: "K" },
  { id: 20, name: "Cooper Kupp", team: "SEA", position: "WR" },
  { id: 21, name: "Wil Lutz", team: "DEN", position: "K" },
  { id: 22, name: "Harrison Mevis", team: "LAR", position: "K" },
  { id: 23, name: "Andy Borregales", team: "NE", position: "K" },
  { id: 24, name: "Colby Parkinson", team: "LAR", position: "TE" },
  { id: 25, name: "Rashid Shaheed", team: "SEA", position: "WR" },
  { id: 26, name: "Blake Corum", team: "LAR", position: "RB" },
  { id: 27, name: "Evan Engram", team: "DEN", position: "TE" },
  { id: 28, name: "Tyler Higbee", team: "LAR", position: "TE" },
  { id: 29, name: "Jaleel McLaughlin", team: "DEN", position: "RB" },
  { id: 30, name: "Jordan Whittington", team: "LAR", position: "WR" },
  { id: 31, name: "Marvin Mims Jr.", team: "DEN", position: "WR" },
  { id: 32, name: "Lil'Jordan Humphrey", team: "DEN", position: "WR" },
  { id: 33, name: "DeMario Douglas", team: "NE", position: "WR" },
  { id: 34, name: "Mack Hollins", team: "NE", position: "WR" },
  { id: 35, name: "Terrance Ferguson", team: "LAR", position: "TE" },
  { id: 36, name: "Kyle Williams", team: "NE", position: "WR" },
  { id: 37, name: "Austin Hooper", team: "NE", position: "TE" },
  { id: 38, name: "Konata Mumpfield", team: "LAR", position: "WR" },
  { id: 39, name: "Troy Franklin", team: "DEN", position: "WR" },
  { id: 40, name: "Tyler Badie", team: "DEN", position: "RB" },
  { id: 41, name: "Adam Trautman", team: "DEN", position: "TE" },
  { id: 42, name: "George Holani", team: "SEA", position: "RB" },
  { id: 43, name: "Jake Bobo", team: "SEA", position: "WR" },
];

const teamAliasMap = { "LA": "LAR" }; // SportsRadar uses "LA" for Rams

function normalizePlayerName(name) {
  return name.toLowerCase()
    .replace(/\./g, '')
    .replace(/'/g, '')
    .replace(/jr$/i, '')
    .replace(/iii$/i, '')
    .replace(/ii$/i, '')
    .trim();
}

function extractPlayersFromGame(gameFile, teamAlias) {
  const data = JSON.parse(fs.readFileSync(gameFile, 'utf8'));
  const players = new Map();
  
  const normalizedAlias = teamAliasMap[teamAlias] || teamAlias;
  
  // Find the team in home or away
  let teamStats = null;
  if (data.statistics?.home?.alias === teamAlias) {
    teamStats = data.statistics.home;
  } else if (data.statistics?.away?.alias === teamAlias) {
    teamStats = data.statistics.away;
  }
  
  if (!teamStats) {
    console.error(`Could not find team ${teamAlias} in ${gameFile}`);
    return players;
  }

  // Extract from all stat categories
  const categories = ['rushing', 'receiving', 'passing', 'field_goals', 'extra_points', 'punts', 'kick_returns', 'punt_returns'];
  
  for (const cat of categories) {
    let playerList = teamStats[cat]?.players;
    if (cat === 'extra_points') {
      playerList = teamStats.extra_points?.kicks?.players;
    }
    if (playerList) {
      for (const p of playerList) {
        if (!players.has(p.id)) {
          players.set(p.id, {
            sportsRadarId: p.id,
            name: p.name,
            position: p.position,
            jersey: p.jersey,
            team: normalizedAlias
          });
        }
      }
    }
  }
  
  return players;
}

// Extract players from each game
const denPlayers = extractPlayersFromGame('den_game.json', 'DEN');
const nePlayers = extractPlayersFromGame('ne_game.json', 'NE');
const seaPlayers = extractPlayersFromGame('sea_game.json', 'SEA');
const larPlayers = extractPlayersFromGame('lar_game.json', 'LA');

// Combine all players
const allApiPlayers = new Map([...denPlayers, ...nePlayers, ...seaPlayers, ...larPlayers]);

// Match existing players
const matches = [];
const unmatched = [];

for (const existing of existingPlayers) {
  const normalizedExisting = normalizePlayerName(existing.name);
  let found = false;
  
  for (const [srId, apiPlayer] of allApiPlayers) {
    const normalizedApi = normalizePlayerName(apiPlayer.name);
    
    // Try exact match after normalization
    if (normalizedExisting === normalizedApi) {
      matches.push({
        dbId: existing.id,
        dbName: existing.name,
        sportsRadarId: srId,
        apiName: apiPlayer.name
      });
      found = true;
      break;
    }
  }
  
  if (!found) {
    unmatched.push(existing);
  }
}

console.log("=== MATCHED PLAYERS ===");
console.log(JSON.stringify(matches, null, 2));

console.log("\n=== UNMATCHED PLAYERS ===");
console.log(JSON.stringify(unmatched, null, 2));

console.log("\n=== ALL API PLAYERS (for adding new ones) ===");
const apiPlayersList = Array.from(allApiPlayers.values());
console.log(JSON.stringify(apiPlayersList, null, 2));
