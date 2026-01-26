// Draft room SignalR client

let connection = null;
let currentPickerTeamId = null;
let filledSlots = new Set();
let pendingPlayerId = null;
let pendingPlayerPosition = null;

// Position to enum mapping
const positionMap = {
    0: 'QB', 1: 'RB', 2: 'WR', 3: 'TE', 4: 'K', 5: 'DST', 6: 'FLEX'
};

const nflTeamMap = {
    0: 'LAR', 1: 'SEA', 2: 'NE', 3: 'DEN'
};

// Position colors for draft board
const positionColors = {
    'QB': '#ff6b6b',   // Red
    'RB': '#4ecdc4',   // Teal
    'WR': '#45b7d1',   // Blue
    'TE': '#f9ca24',   // Yellow
    'K': '#a29bfe',    // Purple
    'DST': '#fd79a8',  // Pink
    'FLEX': '#00b894'  // Green
};

// Initialize state from server-provided data (runs before SignalR connects)
function hydrateFromServerState() {
    if (typeof draftState === 'undefined') return;

    // Store draft order for calculating picks until turn
    if (draftState.draftOrder && draftState.draftOrder.length > 0) {
        window.draftOrder = draftState.draftOrder;
    }

    // Hydrate the draft board with existing picks
    if (draftState.allPicks && draftState.allPicks.length > 0) {
        draftState.allPicks.forEach(pick => {
            const pickCell = document.getElementById(`pick-${pick.pickNumber}`);
            if (pickCell) {
                const isDefense = pick.defenseTeam != null;
                const displayName = isDefense ? `${pick.defenseTeam} DEF` : pick.playerName;
                const slotPos = pick.slotPosition;
                const color = positionColors[slotPos] || '#6c757d';

                pickCell.innerHTML = `<strong>${displayName}</strong><br><small>${slotPos}</small>`;
                pickCell.style.backgroundColor = color;
                pickCell.style.color = '#fff';
            }
        });
    }

    // Hydrate current team's roster
    if (draftState.myRoster && draftState.myRoster.length > 0) {
        draftState.myRoster.forEach(slot => {
            const rosterSlot = document.querySelector(`.roster-slot[data-slot="${slot.position}"]`);
            if (rosterSlot && slot.playerName) {
                rosterSlot.querySelector('.slot-player').textContent = slot.playerName;
                const color = positionColors[slot.position] || '#6c757d';
                rosterSlot.style.backgroundColor = color;
                rosterSlot.classList.add('text-white');
                filledSlots.add(slot.position);
            }
        });
    }

    // Set current picker and update UI if draft is in progress
    if (draftState.draftStarted && !draftState.draftComplete) {
        currentPickerTeamId = draftState.currentPickerTeamId;
        updateCurrentPickInfo(draftState.currentPick, currentPickerTeamId);
        updateDraftButtons();
    }

    // If draft is complete, clear the pick info and disable buttons
    if (draftState.draftComplete) {
        document.getElementById('currentPickInfo').textContent = '';
        // Disable all draft buttons
        document.querySelectorAll('.draft-btn, .draft-defense-btn').forEach(btn => {
            btn.disabled = true;
            btn.classList.remove('btn-primary');
            btn.classList.add('btn-secondary');
        });
    }
}

// Initialize SignalR connection
async function initializeConnection() {
    connection = new signalR.HubConnectionBuilder()
        .withUrl('/drafthub')
        .withAutomaticReconnect()
        .build();

    // Handle team joined
    connection.on('TeamJoined', (data) => {
        document.getElementById('teamCount').textContent = data.teamCount;
        const teamList = document.getElementById('teamList');
        teamList.innerHTML = '';
        data.teams.forEach(team => {
            const li = document.createElement('li');
            li.textContent = team.userName;
            teamList.appendChild(li);
        });

        // Only update draft board structure if draft hasn't started yet
        // (otherwise we'd clear the hydrated picks)
        if (typeof draftState === 'undefined' || !draftState.draftStarted) {
            updateDraftBoard(data.teams);
        }
    });

    // Handle draft started
    connection.on('DraftStarted', (data) => {
        document.getElementById('waitingState').classList.add('d-none');
        document.getElementById('draftState').classList.remove('d-none');
        document.getElementById('draftStatus').textContent = 'Draft In Progress';
        document.getElementById('draftStatus').classList.remove('bg-secondary');
        document.getElementById('draftStatus').classList.add('bg-success');

        // Store draft order for calculating picks until turn
        window.draftOrder = JSON.parse(data.draftOrder);

        // Rebuild draft board with randomized draft positions
        updateDraftBoard(data.teams);

        currentPickerTeamId = data.currentPickerTeamId;
        updateCurrentPickInfo(data.currentPick, currentPickerTeamId);
        updateDraftButtons();
    });

    // Handle player picked
    connection.on('PlayerPicked', (data) => {
        // Remove player from available list
        const playerRow = document.querySelector(`tr[data-player-id="${data.player.id}"]`);
        if (playerRow) playerRow.remove();

        // Update draft board
        const pickCell = document.getElementById(`pick-${data.pickNumber}`);
        if (pickCell) {
            const pos = positionMap[data.player.position] || data.slotPosition;
            const color = positionColors[data.slotPosition] || positionColors[pos] || '#6c757d';
            pickCell.innerHTML = `<strong>${data.player.name}</strong><br><small>${data.slotPosition}</small>`;
            pickCell.style.backgroundColor = color;
            pickCell.style.color = '#fff';
            pickCell.classList.remove('table-success');
        }

        // Update roster if it's our pick
        if (data.teamId === currentTeamId) {
            const slot = document.querySelector(`.roster-slot[data-slot="${data.slotPosition}"]`);
            if (slot) {
                slot.querySelector('.slot-player').textContent = data.player.name;
                const color = positionColors[data.slotPosition] || '#6c757d';
                slot.style.backgroundColor = color;
                slot.classList.add('text-white');
            }
            filledSlots.add(data.slotPosition);
        }

        // Update current pick info
        if (data.draftComplete) {
            showDraftComplete();
        } else {
            currentPickerTeamId = data.nextPickerTeamId;
            updateCurrentPickInfo(data.nextPick, currentPickerTeamId);
            updateDraftButtons();
        }
    });

    // Handle defense picked
    connection.on('DefensePicked', (data) => {
        // Remove defense from available list
        const defenseRow = document.querySelector(`tr[data-defense-id="${data.defense.id}"]`);
        if (defenseRow) defenseRow.remove();

        // Update draft board
        const pickCell = document.getElementById(`pick-${data.pickNumber}`);
        if (pickCell) {
            const teamName = nflTeamMap[data.defense.nflTeam] || data.defense.nflTeam;
            pickCell.innerHTML = `<strong>${teamName} DEF</strong><br><small>DST</small>`;
            pickCell.style.backgroundColor = positionColors['DST'];
            pickCell.style.color = '#fff';
            pickCell.classList.remove('table-success');
        }

        // Update roster if it's our pick
        if (data.teamId === currentTeamId) {
            const slot = document.querySelector('.roster-slot[data-slot="DST"]');
            if (slot) {
                const teamName = nflTeamMap[data.defense.nflTeam] || data.defense.nflTeam;
                slot.querySelector('.slot-player').textContent = `${teamName} DEF`;
                slot.style.backgroundColor = positionColors['DST'];
                slot.classList.add('text-white');
            }
            filledSlots.add('DST');
        }

        // Update current pick info
        if (data.draftComplete) {
            showDraftComplete();
        } else {
            currentPickerTeamId = data.nextPickerTeamId;
            updateCurrentPickInfo(data.nextPick, currentPickerTeamId);
            updateDraftButtons();
        }
    });

    // Handle pick error
    connection.on('PickError', (message) => {
        alert('Pick Error: ' + message);
    });

    try {
        await connection.start();
        console.log('SignalR connected');
        await connection.invoke('JoinDraftRoom', leagueId);
    } catch (err) {
        console.error('SignalR connection error:', err);
    }
}

function updateCurrentPickInfo(pickNumber, pickerTeamId) {
    const info = document.getElementById('currentPickInfo');
    if (pickerTeamId === currentTeamId) {
        info.innerHTML = `<strong class="text-success">Pick #${pickNumber} - YOUR TURN!</strong>`;
    } else {
        // Calculate picks until my turn
        const picksUntilTurn = calculatePicksUntilTurn(pickNumber);
        if (picksUntilTurn > 0) {
            info.innerHTML = `Pick #${pickNumber} - <span class="text-muted">${picksUntilTurn} pick${picksUntilTurn > 1 ? 's' : ''} until your turn</span>`;
        } else {
            info.innerHTML = `Pick #${pickNumber} - Waiting...`;
        }
    }
}

function calculatePicksUntilTurn(currentPick) {
    // Need draft order to calculate - stored when draft starts
    if (!window.draftOrder || window.draftOrder.length === 0) return 0;

    const teamCount = window.draftOrder.length;

    // Find picks until we pick again
    for (let i = 0; i < 28; i++) {
        const futurePick = currentPick + i;
        if (futurePick > 28) return 0; // Draft will be over

        const round = Math.floor((futurePick - 1) / teamCount);
        const positionInRound = (futurePick - 1) % teamCount;
        const isReverseRound = round % 2 === 1;
        const index = isReverseRound ? (teamCount - 1 - positionInRound) : positionInRound;

        if (window.draftOrder[index] === currentTeamId) {
            return i;
        }
    }
    return 0;
}

function updateDraftButtons() {
    const isMyTurn = currentPickerTeamId === currentTeamId;
    document.querySelectorAll('.draft-btn, .draft-defense-btn').forEach(btn => {
        btn.disabled = !isMyTurn;
        if (isMyTurn) {
            btn.classList.remove('btn-secondary');
            btn.classList.add('btn-primary');
        } else {
            btn.classList.remove('btn-primary');
            btn.classList.add('btn-secondary');
        }
    });
}

function showDraftComplete() {
    // Hide available players panel, keep roster and draft board visible
    document.getElementById('availablePlayersPanel').classList.add('d-none');

    // Expand roster/board panel to full width
    const rosterPanel = document.getElementById('rosterAndBoardPanel');
    rosterPanel.classList.remove('col-md-7');
    rosterPanel.classList.add('col-12');

    // Show inline draft complete alert
    document.getElementById('draftCompleteInline').classList.remove('d-none');

    // Update status badge
    document.getElementById('draftStatus').textContent = 'Draft Complete';
    document.getElementById('draftStatus').classList.remove('bg-success');
    document.getElementById('draftStatus').classList.add('bg-primary');

    // Clear pick info
    document.getElementById('currentPickInfo').textContent = '';
}

function updateDraftBoard(teams) {
    // Sort teams by draft position
    const sortedTeams = [...teams].sort((a, b) => a.draftPosition - b.draftPosition);
    const teamCount = sortedTeams.length;

    // Update header row
    const headerRow = document.querySelector('#draftBoard').closest('table').querySelector('thead tr');
    headerRow.innerHTML = '<th>Round</th>';
    sortedTeams.forEach(team => {
        const th = document.createElement('th');
        th.className = 'text-center';
        th.id = `header-${team.id}`;
        th.textContent = team.userName;
        headerRow.appendChild(th);
    });

    // Update body rows
    const draftBoard = document.getElementById('draftBoard');
    draftBoard.innerHTML = '';

    for (let round = 1; round <= 7; round++) {
        const tr = document.createElement('tr');
        const roundCell = document.createElement('td');
        roundCell.className = 'fw-bold';
        roundCell.textContent = round;
        tr.appendChild(roundCell);

        sortedTeams.forEach(team => {
            const pickNum = getPickNumber(round, team.draftPosition, teamCount);
            const td = document.createElement('td');
            td.className = 'text-center pick-cell';
            td.id = `pick-${pickNum}`;
            td.dataset.teamId = team.id;
            td.innerHTML = `<small class="text-muted">#${pickNum}</small>`;
            tr.appendChild(td);
        });

        draftBoard.appendChild(tr);
    }
}

function getPickNumber(round, draftPosition, teamCount) {
    // Snake draft calculation
    const isReverseRound = round % 2 === 0;
    const basePickInRound = isReverseRound ? (teamCount - draftPosition + 1) : draftPosition;
    return (round - 1) * teamCount + basePickInRound;
}

// Position filtering
const flexPositions = ['RB', 'WR', 'TE'];

document.querySelectorAll('.position-filter').forEach(btn => {
    btn.addEventListener('click', () => {
        document.querySelectorAll('.position-filter').forEach(b => b.classList.remove('active'));
        btn.classList.add('active');

        const position = btn.dataset.position;
        document.querySelectorAll('#playersList tr').forEach(row => {
            const rowPosition = row.dataset.position;
            const showRow = position === 'ALL' ||
                rowPosition === position ||
                (position === 'FLEX' && flexPositions.includes(rowPosition));
            row.style.display = showRow ? '' : 'none';
        });

        // Also toggle defense table visibility
        const defensesTable = document.getElementById('defensesTable');
        if (position === 'ALL' || position === 'DST') {
            defensesTable.style.display = '';
        } else {
            defensesTable.style.display = 'none';
        }
    });
});

// Draft button click handlers
document.addEventListener('click', (e) => {
    if (e.target.classList.contains('draft-btn')) {
        const playerId = parseInt(e.target.dataset.playerId);
        const playerPosition = e.target.dataset.position;
        const playerName = e.target.dataset.name;

        // Get natural position name
        const naturalSlot = positionMap[playerPosition] || playerPosition;

        // Auto-assign: use natural position if available, otherwise FLEX
        let targetSlot;
        if (!filledSlots.has(naturalSlot)) {
            targetSlot = naturalSlot;
        } else if (['RB', 'WR', 'TE'].includes(naturalSlot) && !filledSlots.has('FLEX')) {
            targetSlot = 'FLEX';
        } else {
            alert('No available roster slots for this position');
            return;
        }

        makePick(playerId, targetSlot);
    }

    if (e.target.classList.contains('draft-defense-btn')) {
        const defenseId = parseInt(e.target.dataset.defenseId);
        if (filledSlots.has('DST')) {
            alert('DST slot already filled');
            return;
        }
        makeDefensePick(defenseId);
    }

    if (e.target.classList.contains('slot-option-btn')) {
        const slot = e.target.dataset.slot;
        bootstrap.Modal.getInstance(document.getElementById('positionModal')).hide();
        makePick(pendingPlayerId, slot);
    }
});

function getEligibleSlots(playerPosition) {
    // Position enum: QB=0, RB=1, WR=2, TE=3, K=4
    const posName = positionMap[playerPosition] || playerPosition;

    switch (posName) {
        case 'QB': return ['QB'];
        case 'RB': return ['RB', 'FLEX'];
        case 'WR': return ['WR', 'FLEX'];
        case 'TE': return ['TE', 'FLEX'];
        case 'K': return ['K'];
        default: return [posName];
    }
}

function showSlotModal(playerId, playerName, availableSlots) {
    pendingPlayerId = playerId;
    document.getElementById('draftingPlayerName').textContent = playerName;

    const optionsDiv = document.getElementById('slotOptions');
    optionsDiv.innerHTML = '';
    availableSlots.forEach(slot => {
        const btn = document.createElement('button');
        btn.className = 'btn btn-outline-primary w-100 mb-2 slot-option-btn';
        btn.dataset.slot = slot;
        btn.textContent = slot;
        optionsDiv.appendChild(btn);
    });

    new bootstrap.Modal(document.getElementById('positionModal')).show();
}

async function makePick(playerId, slotPosition) {
    try {
        await connection.invoke('MakePick', leagueId, playerId, slotPosition);
    } catch (err) {
        console.error('Pick error:', err);
        alert('Failed to make pick');
    }
}

async function makeDefensePick(defenseId) {
    try {
        await connection.invoke('MakeDefensePick', leagueId, defenseId);
    } catch (err) {
        console.error('Defense pick error:', err);
        alert('Failed to make defense pick');
    }
}

// Initialize on page load
document.addEventListener('DOMContentLoaded', () => {
    // First, hydrate UI from server-provided state (source of truth)
    hydrateFromServerState();

    // Then connect to SignalR for real-time updates
    initializeConnection();
});
