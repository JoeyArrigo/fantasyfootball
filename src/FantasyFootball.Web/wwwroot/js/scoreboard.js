// Scoreboard SignalR client

let connection = null;

async function initializeScoreboard(leagueId) {
    connection = new signalR.HubConnectionBuilder()
        .withUrl('/scoreboardhub')
        .withAutomaticReconnect()
        .build();

    // Handle score updates
    connection.on('ScoreUpdate', (standings) => {
        updateStandings(standings);
    });

    try {
        await connection.start();
        console.log('Scoreboard SignalR connected');
        await connection.invoke('JoinScoreboard', leagueId);
    } catch (err) {
        console.error('Scoreboard SignalR connection error:', err);
    }

    // Poll for updates every 30 seconds (backup for SignalR)
    setInterval(async () => {
        if (connection.state === signalR.HubConnectionState.Connected) {
            await connection.invoke('RequestUpdate', leagueId);
        }
    }, 30000);
}

function updateStandings(standings) {
    const standingsBody = document.getElementById('standingsBody');
    if (!standingsBody) return;

    standingsBody.innerHTML = '';

    standings.forEach((team, index) => {
        const rank = index + 1;
        let rankBadge = '';

        if (rank === 1) {
            rankBadge = '<span class="badge bg-warning text-dark">🏆 1st</span>';
        } else if (rank === 2) {
            rankBadge = '<span class="badge bg-secondary">🥈 2nd</span>';
        } else if (rank === 3) {
            rankBadge = '<span class="badge bg-dark">🥉 3rd</span>';
        } else {
            rankBadge = `<span class="badge bg-light text-dark">${rank}</span>`;
        }

        const row = document.createElement('tr');
        row.innerHTML = `
            <td>${rankBadge}</td>
            <td><strong>${team.teamName}</strong></td>
            <td class="text-end"><strong>${team.totalScore.toFixed(1)}</strong></td>
        `;
        standingsBody.appendChild(row);
    });

    // Update team cards if they exist
    standings.forEach(team => {
        const scoreEl = document.getElementById(`team-score-${team.teamId}`);
        if (scoreEl) {
            scoreEl.textContent = team.totalScore.toFixed(1) + ' pts';
        }

        // Update individual player scores
        if (team.roster) {
            team.roster.forEach(slot => {
                const cell = document.getElementById(`slot-score-${slot.slotId}`);
                if (cell) {
                    cell.textContent = slot.score.toFixed(1);
                }
            });
        }
    });
}

// Request immediate update
async function refreshScores() {
    if (connection && connection.state === signalR.HubConnectionState.Connected) {
        const leagueId = window.leagueId || 1;
        await connection.invoke('RequestUpdate', leagueId);
    }
}
