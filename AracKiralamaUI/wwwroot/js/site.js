const API_URL = (document.querySelector('meta[name="api-url"]')?.content || '').replace(/\/$/, '');
const API_TOKEN = document.querySelector('meta[name="api-token"]')?.content || '';

const STATUS = {
    Beklemede: { text: 'Onay Bekliyor', badge: 'badge-warning' },
    Onaylandi: { text: 'Onaylandı', badge: 'badge-primary' },
    Kirada: { text: 'Araç Teslim Edildi', badge: 'badge-info' },
    Tamamlandi: { text: 'Tamamlandı', badge: 'badge-success' },
    IptalEdildi: { text: 'İptal Edildi', badge: 'badge-secondary' },
    Reddedildi: { text: 'Reddedildi', badge: 'badge-danger' }
};

function e(value) {
    return String(value ?? '').replace(/[&<>"']/g, c => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c]));
}

function money(value) {
    return new Intl.NumberFormat('tr-TR', { maximumFractionDigits: 0 }).format(value || 0) + ' ₺';
}

function dateText(value, withTime = true) {
    if (!value) return '-';
    const d = new Date(value);
    const opts = withTime
        ? { day: '2-digit', month: '2-digit', year: 'numeric', hour: '2-digit', minute: '2-digit' }
        : { day: '2-digit', month: '2-digit', year: 'numeric' };
    return d.toLocaleString('tr-TR', opts);
}

function toInputDate(value) {
    if (!value) return '';
    return String(value).substring(0, 10);
}

function img(url) {
    if (!url) return API_URL + '/img/car-gray.svg';
    return url.startsWith('http') ? url : API_URL + url;
}

function statusBadge(status) {
    const s = STATUS[status] || { text: status, badge: 'badge-light' };
    return `<span class="badge ${s.badge}">${e(s.text)}</span>`;
}

function stars(rating) {
    let html = '';
    for (let i = 1; i <= 5; i++) html += `<i class="${i <= rating ? 'fas' : 'far'} fa-star text-warning"></i>`;
    return html;
}

async function api(method, path, body) {
    const headers = { 'Accept': 'application/json' };
    if (API_TOKEN) headers['Authorization'] = 'Bearer ' + API_TOKEN;
    const options = { method, headers };
    if (body instanceof FormData) {
        options.body = body;
    } else if (body !== undefined) {
        headers['Content-Type'] = 'application/json';
        options.body = JSON.stringify(body);
    }

    let response;
    try {
        response = await fetch(API_URL + path, options);
    } catch {
        throw new Error('API sunucusuna ulaşılamıyor.');
    }

    if (response.status === 401 && API_TOKEN) {
        window.location.href = '/Account/Expired';
        throw new Error('Oturum süresi doldu.');
    }
    if (response.status === 403) throw new Error('Bu işlem için yetkiniz yok.');

    const text = await response.text();
    const data = text ? JSON.parse(text) : null;
    if (!response.ok) {
        if (data?.errors) throw new Error(Object.values(data.errors).flat().join(' '));
        throw new Error(data?.message || data?.title || 'İşlem gerçekleştirilemedi.');
    }
    return data;
}

const apiGet = path => api('GET', path);
const apiPost = (path, body) => api('POST', path, body ?? {});
const apiPut = (path, body) => api('PUT', path, body ?? {});
const apiPatch = path => api('PATCH', path, {});
const apiDelete = path => api('DELETE', path);

function notify(message, type = 'success', title = null) {
    let area = document.getElementById('toastArea');
    if (!area) {
        area = document.createElement('div');
        area.id = 'toastArea';
        document.body.appendChild(area);
    }
    const colors = { success: 'bg-success', danger: 'bg-danger', info: 'bg-primary', warning: 'bg-warning' };
    const el = document.createElement('div');
    el.className = `toast text-white ${colors[type] || colors.info}`;
    el.setAttribute('role', 'alert');
    el.innerHTML = `<div class="toast-body d-flex">
        <div class="flex-grow-1">${title ? `<strong class="d-block">${e(title)}</strong>` : ''}${e(message)}</div>
        <button type="button" class="ml-2 close text-white" data-dismiss="toast">&times;</button></div>`;
    area.appendChild(el);
    $(el).toast({ delay: 5000 }).toast('show').on('hidden.bs.toast', () => el.remove());
}

function formToObject(form) {
    const obj = {};
    new FormData(form).forEach((value, key) => {
        const input = form.elements[key];
        if (input && input.type === 'checkbox') obj[key] = input.checked;
        else obj[key] = value === '' ? null : value;
    });
    form.querySelectorAll('input[type="checkbox"]').forEach(c => { if (c.name) obj[c.name] = c.checked; });
    return obj;
}

function carCard(c) {
    return `
    <div class="col-md-6 col-xl-4 mb-4">
        <div class="card shadow h-100 car-card">
            <div class="car-img">
                <span class="badge badge-dark car-badge-left">${e(c.categoryName)}</span>
                ${c.isFeatured ? '<span class="badge badge-warning car-badge-right"><i class="fas fa-star"></i> Popüler</span>' : ''}
                <img src="${img(c.imageUrl)}" alt="${e(c.fullName)}" loading="lazy">
            </div>
            <div class="card-body d-flex flex-column">
                <div class="d-flex justify-content-between align-items-start">
                    <div>
                        <h5 class="font-weight-bold text-gray-900 mb-0">${e(c.fullName)}</h5>
                        <small class="text-muted">${c.year} · ya da benzeri</small>
                    </div>
                    ${c.reviewCount ? `<small class="text-nowrap"><i class="fas fa-star text-warning"></i> ${c.rating} (${c.reviewCount})</small>` : ''}
                </div>
                <div class="car-specs my-3">
                    <span><i class="fas fa-user-friends"></i> ${c.seats} Kişi</span>
                    <span><i class="fas fa-cogs"></i> ${e(c.transmission)}</span>
                    <span><i class="fas fa-gas-pump"></i> ${e(c.fuelType)}</span>
                    <span><i class="fas fa-suitcase"></i> ${c.luggageCount} Bavul</span>
                </div>
                <small class="text-muted mb-3"><i class="fas fa-map-marker-alt"></i> ${e(c.locationName)}</small>
                <div class="mt-auto d-flex justify-content-between align-items-center">
                    <div class="price">${money(c.dailyPrice)} <small>/ gün</small></div>
                    <a href="/Cars/Details/${c.id}" class="btn btn-primary btn-sm px-3">İncele</a>
                </div>
            </div>
        </div>
    </div>`;
}

function loadingRow(colspan) {
    return `<tr><td colspan="${colspan}" class="text-center text-muted py-4"><i class="fas fa-spinner fa-spin"></i> Yükleniyor...</td></tr>`;
}

function emptyRow(colspan, text = 'Kayıt bulunamadı') {
    return `<tr><td colspan="${colspan}" class="text-center text-muted py-4">${e(text)}</td></tr>`;
}

document.addEventListener('change', ev => {
    if (ev.target.matches('[data-pickup]')) {
        const ret = document.querySelector('[data-return]');
        if (ret) {
            ret.min = ev.target.value;
            if (ret.value && ret.value <= ev.target.value) ret.value = '';
        }
    }
});
