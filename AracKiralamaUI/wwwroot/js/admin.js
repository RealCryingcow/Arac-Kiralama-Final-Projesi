const notifList = document.getElementById('notifList');
const notifCount = document.getElementById('notifCount');
let unread = 0;

function beep() {
    try {
        const ctx = new (window.AudioContext || window.webkitAudioContext)();
        const osc = ctx.createOscillator();
        const gain = ctx.createGain();
        osc.connect(gain);
        gain.connect(ctx.destination);
        osc.frequency.value = 880;
        gain.gain.value = 0.05;
        osc.start();
        osc.stop(ctx.currentTime + 0.15);
    } catch { }
}

function addNotification(icon, color, title, text, url, time) {
    document.getElementById('notifEmpty')?.remove();
    const a = document.createElement('a');
    a.className = 'dropdown-item d-flex align-items-center';
    a.href = url || '#';
    a.innerHTML = `<div class="mr-3"><div class="icon-circle bg-${color}"><i class="fas ${icon} text-white"></i></div></div>
        <div><div class="small text-gray-500">${e(time)}</div><span class="font-weight-bold">${e(title)}</span><div class="small">${e(text)}</div></div>`;
    notifList.prepend(a);
    unread++;
    notifCount.textContent = unread > 9 ? '9+' : unread;
    notifCount.classList.remove('d-none');
    notify(text, color === 'warning' ? 'warning' : 'info', title);
    beep();
}

document.getElementById('alertsDropdown')?.addEventListener('click', () => {
    unread = 0;
    notifCount.classList.add('d-none');
});

function setBadge(id, value) {
    const el = document.getElementById(id);
    if (!el) return;
    el.textContent = value;
    el.classList.toggle('d-none', !value);
}

async function refreshStats() {
    try {
        const s = await apiGet('/api/dashboard/stats');
        setBadge('navPending', s.pendingReservations);
        setBadge('navMessages', s.unreadMessages);
        setBadge('navReviews', s.pendingReviews);
        document.querySelectorAll('[data-stat]').forEach(el => {
            const key = el.dataset.stat;
            if (s[key] === undefined) return;
            const value = el.dataset.money !== undefined ? money(s[key]) : s[key];
            if (el.textContent != value) {
                el.textContent = value;
                el.classList.add('flash');
                setTimeout(() => el.classList.remove('flash'), 1200);
            }
        });
    } catch { }
}

const hubDot = document.getElementById('hubStatus');
const hubText = document.getElementById('hubStatusText');
function setHubState(color, text) {
    hubDot.style.color = color;
    hubText.textContent = text;
}

const connection = new signalR.HubConnectionBuilder()
    .withUrl(API_URL + '/hubs/admin', { accessTokenFactory: () => API_TOKEN })
    .withAutomaticReconnect()
    .build();

connection.on('NewReservation', p => {
    const r = p.reservation;
    addNotification('fa-calendar-plus', 'warning', 'Yeni rezervasyon: ' + r.reservationNo, `${r.customerName} · ${r.carName} · ${money(r.totalPrice)}`, '/AdminReservations?id=' + r.id, p.time);
    refreshStats();
    document.dispatchEvent(new CustomEvent('hub:newReservation', { detail: r }));
});

connection.on('ReservationStatusChanged', r => {
    addNotification('fa-sync-alt', 'primary', r.no + ' güncellendi', `Yeni durum: ${(STATUS[r.status] || {}).text || r.status} (${r.by})`, '/AdminReservations?id=' + r.id, r.time);
    document.querySelectorAll(`[data-res-badge="${r.id}"]`).forEach(b => b.innerHTML = statusBadge(r.status));
    document.querySelectorAll(`select[data-res-status="${r.id}"]`).forEach(s => { s.value = r.status; s.dataset.prev = r.status; });
    refreshStats();
    document.dispatchEvent(new CustomEvent('hub:statusChanged', { detail: r }));
});

connection.on('NewContactMessage', m => {
    addNotification('fa-envelope', 'danger', 'Yeni mesaj: ' + m.name, m.subject, '/Messages', m.time);
    refreshStats();
    document.dispatchEvent(new CustomEvent('hub:newMessage', { detail: m }));
});

connection.on('NewReview', r => {
    addNotification('fa-star-half-alt', 'info', 'Onay bekleyen yorum', `${r.car} · ${r.rating} yıldız`, '/Reviews', r.time);
    refreshStats();
    document.dispatchEvent(new CustomEvent('hub:newReview', { detail: r }));
});

connection.on('NewUser', u => {
    addNotification('fa-user-plus', 'success', 'Yeni üye', `${u.name} (${u.email})`, '/Users', u.time);
    refreshStats();
    document.dispatchEvent(new CustomEvent('hub:newUser', { detail: u }));
});

connection.on('CarUpdated', c => {
    refreshStats();
    document.dispatchEvent(new CustomEvent('hub:carUpdated', { detail: c }));
});

connection.on('OnlineUsers', (count, names) => {
    document.getElementById('onlineCount').textContent = count;
    document.getElementById('onlineList').innerHTML = names.map(n => `<div class="dropdown-item small"><i class="fas fa-circle text-success mr-2" style="font-size:.5rem"></i>${e(n)}</div>`).join('');
});

const chatBody = document.getElementById('chatBody');
const chatMessages = document.getElementById('chatMessages');
const chatUnread = document.getElementById('chatUnread');
let chatUnreadCount = 0;

document.getElementById('chatToggle').addEventListener('click', () => {
    chatBody.classList.toggle('d-none');
    document.getElementById('chatChevron').className = chatBody.classList.contains('d-none') ? 'fas fa-chevron-up' : 'fas fa-chevron-down';
    chatUnreadCount = 0;
    chatUnread.classList.add('d-none');
});

connection.on('TeamMessage', (user, message, time) => {
    const div = document.createElement('div');
    div.className = 'mb-1';
    div.innerHTML = `<span class="text-muted">${e(time)}</span> <strong>${e(user)}:</strong> ${e(message)}`;
    chatMessages.appendChild(div);
    chatMessages.scrollTop = chatMessages.scrollHeight;
    if (chatBody.classList.contains('d-none')) {
        chatUnreadCount++;
        chatUnread.textContent = chatUnreadCount;
        chatUnread.classList.remove('d-none');
    }
});

document.getElementById('chatForm').addEventListener('submit', async ev => {
    ev.preventDefault();
    const input = document.getElementById('chatInput');
    if (!input.value.trim()) return;
    try {
        await connection.invoke('SendTeamMessage', input.value);
        input.value = '';
    } catch {
        notify('Mesaj gönderilemedi.', 'danger');
    }
});

connection.onreconnecting(() => setHubState('#f6c23e', 'Yeniden bağlanıyor'));
connection.onreconnected(() => { setHubState('#1cc88a', 'Canlı'); refreshStats(); });
connection.onclose(() => setHubState('#e74a3b', 'Bağlantı yok'));

(async function start() {
    try {
        await connection.start();
        setHubState('#1cc88a', 'Canlı');
    } catch {
        setHubState('#e74a3b', 'Bağlantı yok');
        setTimeout(start, 5000);
    }
})();

refreshStats();

document.addEventListener('click', async ev => {
    const btn = ev.target.closest('[data-toggle-url]');
    if (!btn) return;
    ev.preventDefault();
    if (btn.dataset.confirm && !confirm(btn.dataset.confirm)) return;
    btn.disabled = true;
    try {
        const r = await apiPatch(btn.dataset.toggleUrl);
        const on = r.data?.value;
        btn.textContent = on ? btn.dataset.on : btn.dataset.off;
        btn.classList.remove(btn.dataset.onClass, btn.dataset.offClass);
        btn.classList.add(on ? btn.dataset.onClass : btn.dataset.offClass);
        notify(r.message);
        refreshStats();
    } catch (err) {
        notify(err.message, 'danger');
    } finally {
        btn.disabled = false;
    }
});

function toggleButton(url, value, onText, offText, onClass, offClass, confirmText) {
    return `<button class="btn btn-sm ${value ? onClass : offClass}" data-toggle-url="${url}" data-on="${onText}" data-off="${offText}"
        data-on-class="${onClass}" data-off-class="${offClass}" ${confirmText ? `data-confirm="${confirmText}"` : ''}>${value ? onText : offText}</button>`;
}
