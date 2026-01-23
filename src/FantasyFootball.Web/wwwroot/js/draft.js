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
    0: 'KC', 1: 'BUF', 2: 'PHI', 3: 'WAS'
};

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
    });

    // Handle draft started
    connection.on('DraftStarted', (data) => {
        document.getElementById('waitingState').classList.add('d-none');
        document.getElementById('draftState').classList.remove('d-none');
        document.getElementById('draftStatus').textContent = 'Draft In Progress';
        document.getElementById('draftStatus').classList.remove('bg-secondary');
        document.getElementById('draftStatus').classList.add('bg-success');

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
            pickCell.innerHTML = `<strong>${data.player.name}</strong><br><small>${pos}</small>`;
            pickCell.classList.add('table-success');
        }

        // Update roster if it's our pick
        if (data.teamId === currentTeamId) {
            const slot = document.querySelector(`.roster-slot[data-slot="${data.slotPosition}"]`);
            if (slot) {
                slot.querySelector('.slot-player').textContent = data.player.name;
                slot.classList.add('bg-success', 'text-white');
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
            pickCell.classList.add('table-success');
        }

        // Update roster if it's our pick
        if (data.teamId === currentTeamId) {
            const slot = document.querySelector('.roster-slot[data-slot="DST"]');
            if (slot) {
                const teamName = nflTeamMap[data.defense.nflTeam] || data.defense.nflTeam;
                slot.querySelector('.slot-player').textContent = `${teamName} DEF`;
                slot.classList.add('bg-success', 'text-white');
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
        info.innerHTML = `Pick #${pickNumber} - Waiting for other team...`;
    }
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
    document.getElementById('draftState').classList.add('d-none');
    document.getElementById('draftComplete').classList.remove('d-none');
    document.getElementById('draftStatus').textContent = 'Draft Complete';
    document.getElementById('draftStatus').classList.remove('bg-success');
    document.getElementById('draftStatus').classList.add('bg-primary');
}

// Position filtering
document.querySelectorAll('.position-filter').forEach(btn => {
    btn.addEventListener('click', () => {
        document.querySelectorAll('.position-filter').forEach(b => b.classList.remove('active'));
        btn.classList.add('active');

        const position = btn.dataset.position;
        document.querySelectorAll('#playersList tr').forEach(row => {
            if (position === 'ALL' || row.dataset.position === position) {
                row.style.display = '';
            } else {
                row.style.display = 'none';
            }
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

        // Determine eligible slots
        const eligibleSlots = getEligibleSlots(playerPosition);
        const availableSlots = eligibleSlots.filter(s => !filledSlots.has(s));

        if (availableSlots.length === 0) {
            alert('No available roster slots for this position');
            return;
        }

        if (availableSlots.length === 1) {
            // Auto-select the only available slot
            makePick(playerId, availableSlots[0]);
        } else {
            // Show modal to select slot
            showSlotModal(playerId, playerName, availableSlots);
        }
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
document.addEventListener('DOMContentLoaded', initializeConnection);
