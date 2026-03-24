const activities = [
    { id: 1, name: "西南莲之空 ONLY 1.0", city: "重庆", date: "2026-04-05", status: "selling", poster: "./西南莲O.jpg", venue: "重庆·Great Apple!!!棒苹果同人创作俱乐部", transport: "地铁2号线平安站步行15分钟", price: "西南莲O1+重庆THO 140 / 西南莲O 88", link: "#", description: "活动群929752661 舞台群966318427" },
    { id: 2, name: "郑州·LoveLive! ONLY甲子园小组专场", city: "郑州", date: "2026-03-28", status: "selling", poster: "./郑州甲子园.jpg", venue: "凤凰城南城五楼空中花园", transport: "地铁3号线凤凰台B口步行10分钟", price: "50", link: "https://lovelive-series.cn/", description: "活动群1042024251 舞台群281520458" },
    { id: 3, name: "武汉LoveLiveDreamStage4th·音乃木坂四季物语·缪斯ONLY", city: "武汉", date: "2026-05-16", status: "preparing", poster: "./武汉缪O.jpg", venue: "武汉Maolivehouse", transport: "地铁2号线循礼门/一号线大智路", price: "未宣发", link: "#", description: "活动群858679870" },
    { id: 4, name: "珠海 LoveLive! only-奇迹闪耀时 2.0", city: "珠海", date: "2026-05-23", status: "selling", poster: "./珠海LLO.jpg", venue: "香山场大厦", transport: "童心路报业大厦西侧40米", price: "预售票 55", link: "#", description: "活动群1046383847 珠海LoveLive同好会群672329834" },
    { id: 5, name: "中珠音乐番 ONLY 1.0", city: "中山", date: "2026-04-11", status: "selling", poster: "./中珠音乐番O.jpg", venue: "中山市火炬开发区sunlivespace", transport: "公交站中山港壹加壹旁", price: "早鸟票68元 预售票78元 双人票140元", link: "#", description: "活动群814010167" },
    { id: 6, name: "贵阳LoveLive！Only 1.0", city: "贵阳", date: "2026-07-25", status: "preparing", poster: "./贵阳LLO.jpg", venue: "观山湖区美的悦然时光Z纪元池沼Livehouse", transport: "地铁1号线国际会议中心站步行10分钟", price: "无", link: "#", description: "活动群1091507499 舞台群715773011" },
    { id: 7, name: "大连LoveLive！xBanGDreamOnly1.0", city: "大连", date: "2026-04-26", status: "selling", poster: "./大连拉邦O.jpg", venue: "大连.赫兹空间佳兆业店", transport: "大连站旁", price: "预售票88现场票99", link: "#", description: "活动群1051340459 大连lovelive同好会群951830546" }
];

const ITEMS_PER_PAGE = 8;
let currentPage = 1;
let currentCity = 'all';
let currentStatus = 'all';
let currentSort = 'asc';

const citySelect = document.getElementById('cityFilter');
const statusSelect = document.getElementById('statusFilter');
const sortSelect = document.getElementById('sortFilter');
const eventGrid = document.getElementById('eventList');
const cityBadgesDiv = document.getElementById('cityBadges');
const paginationContainer = document.getElementById('paginationControls');
const modal = document.getElementById('modal');
const modalBody = document.getElementById('modalBody');
const imageModal = document.getElementById('imageModal');
const imageModalImg = document.getElementById('imageModalImg');
const imageModalInfo = document.getElementById('imageModalInfo');
const closeImageModalBtn = document.getElementById('closeImageModal');

function getUniqueCities() {
    const cities = activities.map(a => a.city);
    return [...new Set(cities)].sort();
}

function updateCityFilterUI() {
    const cities = getUniqueCities();
    const currentVal = citySelect.value;
    citySelect.innerHTML = '<option value="all">全部</option>';
    cities.forEach(city => {
        const option = document.createElement('option');
        option.value = city;
        option.textContent = city;
        if (currentVal === city) option.selected = true;
        citySelect.appendChild(option);
    });

    cityBadgesDiv.innerHTML = '';
    const allBadge = document.createElement('span');
    allBadge.className = `city-badge ${currentCity === 'all' ? 'active' : ''}`;
    allBadge.textContent = '全部';
    allBadge.dataset.city = 'all';
    allBadge.addEventListener('click', () => {
        currentCity = 'all';
        currentPage = 1;
        updateCityFilterUI();
        citySelect.value = 'all';
        renderEvents();
    });
    cityBadgesDiv.appendChild(allBadge);

    cities.forEach(city => {
        const badge = document.createElement('span');
        badge.className = `city-badge ${currentCity === city ? 'active' : ''}`;
        badge.textContent = city;
        badge.dataset.city = city;
        badge.addEventListener('click', () => {
            currentCity = city;
            currentPage = 1;
            updateCityFilterUI();
            citySelect.value = city;
            renderEvents();
        });
        cityBadgesDiv.appendChild(badge);
    });
}

function getFilteredEvents() {
    let filtered = [...activities];
    if (currentCity !== 'all') {
        filtered = filtered.filter(act => act.city === currentCity);
    }
    if (currentStatus !== 'all') {
        filtered = filtered.filter(act => act.status === currentStatus);
    }
    filtered.sort((a, b) => {
        const aEnded = a.status === 'ended';
        const bEnded = b.status === 'ended';
        if (aEnded !== bEnded) return aEnded ? 1 : -1;
        const dateA = new Date(a.date);
        const dateB = new Date(b.date);
        return currentSort === 'asc' ? dateA - dateB : dateB - dateA;
    });
    return filtered;
}

function statusText(status) {
    const map = { preparing: '筹备中', selling: '售票中', ended: '已结束' };
    return map[status] || status;
}

function getDateProgressText(dateStr) {
    const eventDate = new Date(`${dateStr}T00:00:00`);
    const now = new Date();
    const today = new Date(now.getFullYear(), now.getMonth(), now.getDate());
    const diffDays = Math.floor((eventDate - today) / (24 * 60 * 60 * 1000));
    if (diffDays > 0) return `距离开始 ${diffDays} 天`;
    if (diffDays === 0) return '进行中';
    return '已结束';
}

function hashSeed(input) {
    let hash = 0;
    for (let i = 0; i < input.length; i++) {
        hash = ((hash << 5) - hash + input.charCodeAt(i)) | 0;
    }
    return Math.abs(hash);
}

function getCollageStyle(activity, index) {
    const seed = hashSeed(`${activity.id}-${activity.name}-${activity.date}-${index}`);
    const tilt = ((seed % 17) - 8) / 10;
    const shiftY = (Math.floor(seed / 10) % 5) - 2;
    const tapeLeftX = 8 + (seed % 22);
    const tapeRightX = 8 + (Math.floor(seed / 7) % 22);
    const tapeLeftR = -12 + (seed % 9);
    const tapeRightR = 6 + (Math.floor(seed / 9) % 9);
    return `--tilt:${tilt.toFixed(1)}deg; --shiftY:${shiftY}px; --tapeLeftX:${tapeLeftX}px; --tapeRightX:${tapeRightX}px; --tapeLeftR:${tapeLeftR}deg; --tapeRightR:${tapeRightR}deg`;
}

function applyCardShapes() {
    const cards = eventGrid.querySelectorAll('.event-card');
    cards.forEach(card => {
        const img = card.querySelector('.card-img-main');
        if (!img) return;
        const classify = () => {
            const w = img.naturalWidth;
            const h = img.naturalHeight;
            if (!w || !h) return;
            const ratio = w / h;
            let shape = 'square';
            if (ratio > 1.08) shape = 'horizontal';
            else if (ratio < 0.92) shape = 'vertical';
            card.dataset.shape = shape;
        };
        if (img.complete) classify();
        else img.addEventListener('load', classify, { once: true });
        img.addEventListener('error', () => { card.dataset.shape = 'square'; }, { once: true });
    });
}

function renderPagination(totalItems) {
    const totalPages = Math.ceil(totalItems / ITEMS_PER_PAGE);
    if (totalPages <= 1 && totalItems > 0) {
        paginationContainer.innerHTML = `<div class="page-info">共 ${totalItems} 条活动</div>`;
        return;
    }
    if (totalItems === 0) {
        paginationContainer.innerHTML = `<div class="page-info">暂无活动数据</div>`;
        return;
    }

    let html = `<div class="page-info">第 ${currentPage} / ${totalPages} 页 (共${totalItems}条)</div>`;
    html += `<button class="page-btn" data-page="prev" ${currentPage === 1 ? 'disabled' : ''}>‹ 上一页</button>`;

    let startPage = Math.max(1, currentPage - 2);
    let endPage = Math.min(totalPages, startPage + 4);
    if (endPage - startPage < 4) startPage = Math.max(1, endPage - 4);
    for (let i = startPage; i <= endPage; i++) {
        html += `<button class="page-btn ${i === currentPage ? 'active' : ''}" data-page="${i}">${i}</button>`;
    }
    html += `<button class="page-btn" data-page="next" ${currentPage === totalPages ? 'disabled' : ''}>下一页 ›</button>`;
    html += `<div class="page-jump">
                <span>跳至</span>
                <input type="number" id="jumpPageInput" min="1" max="${totalPages}" value="${currentPage}">
                <button id="jumpPageBtn">GO</button>
            </div>`;
    paginationContainer.innerHTML = html;

    const prevBtn = paginationContainer.querySelector('[data-page="prev"]');
    const nextBtn = paginationContainer.querySelector('[data-page="next"]');
    const numBtns = paginationContainer.querySelectorAll('.page-btn[data-page]:not([data-page="prev"]):not([data-page="next"])');
    const jumpBtn = document.getElementById('jumpPageBtn');
    const jumpInput = document.getElementById('jumpPageInput');

    if (prevBtn && !prevBtn.disabled) prevBtn.addEventListener('click', () => { if (currentPage > 1) { currentPage--; renderEvents(); } });
    if (nextBtn && !nextBtn.disabled) nextBtn.addEventListener('click', () => { if (currentPage < totalPages) { currentPage++; renderEvents(); } });
    numBtns.forEach(btn => {
        btn.addEventListener('click', () => {
            const page = parseInt(btn.dataset.page);
            if (!isNaN(page) && page !== currentPage && page >= 1 && page <= totalPages) {
                currentPage = page;
                renderEvents();
            }
        });
    });
    if (jumpBtn) {
        jumpBtn.addEventListener('click', () => {
            let target = parseInt(jumpInput.value);
            if (isNaN(target)) target = 1;
            target = Math.min(totalPages, Math.max(1, target));
            if (target !== currentPage) {
                currentPage = target;
                renderEvents();
            } else {
                jumpInput.value = currentPage;
            }
        });
    }
}

function renderEvents() {
    const filteredAll = getFilteredEvents();
    const total = filteredAll.length;
    const totalPages = Math.ceil(total / ITEMS_PER_PAGE) || 1;
    if (currentPage > totalPages) currentPage = totalPages;
    const startIdx = (currentPage - 1) * ITEMS_PER_PAGE;
    const pageData = filteredAll.slice(startIdx, startIdx + ITEMS_PER_PAGE);

    if (pageData.length === 0) {
        eventGrid.innerHTML = '<div style="text-align:center; width:100%; padding:3rem;">暂无活动，欢迎投稿～</div>';
        renderPagination(total);
        return;
    }

    eventGrid.innerHTML = pageData.map((act, idx) => `
        <div class="event-card" data-id="${act.id}" style="${getCollageStyle(act, idx)}">
            <div class="card-img-wrap">
                <img class="card-img card-img-bg" src="${act.poster}" alt="" loading="lazy" aria-hidden="true">
                <img class="card-img card-img-main" src="${act.poster}" alt="${act.name}" loading="lazy">
            </div>
            <div class="card-content">
                <div class="card-title">${act.name}</div>
                <div class="card-info">📅 ${act.date}  ·  📍 ${act.city}</div>
                <div class="card-info">
                    <span class="status ${act.status}">${statusText(act.status)}</span>
                    <span class="time-tag">${getDateProgressText(act.date)}</span>
                </div>
                <div class="card-actions">
                    <a href="${act.link}" class="btn" target="_blank" rel="noopener noreferrer">购票/详情</a>
                </div>
            </div>
        </div>
    `).join('');

    applyCardShapes();

    document.querySelectorAll('.event-card').forEach(card => {
        card.addEventListener('click', (e) => {
            const id = parseInt(card.dataset.id);
            const activity = activities.find(a => a.id === id);
            if (activity) showModal(activity);
        });
    });
    document.querySelectorAll('.event-card a').forEach(link => {
        link.addEventListener('click', (e) => e.stopPropagation());
    });

    renderPagination(total);
}

function showModal(act) {
    modalBody.innerHTML = `
        <h2>${act.name}</h2>
        <p><strong>📅 日期：</strong>${act.date}</p>
        <p><strong>⏳ 进度：</strong>${getDateProgressText(act.date)}</p>
        <p><strong>📍 地点：</strong>${act.venue}</p>
        <p><strong>🚇 交通：</strong>${act.transport}</p>
        <p><strong>💰 票价：</strong>${act.price}</p>
        <p><strong>📝 说明：</strong>${act.description}</p>
        <p><a href="${act.link}" target="_blank" rel="noopener noreferrer" class="btn">官方购票链接</a></p>
    `;
    modal.style.display = 'flex';
}

function closeModal() { modal.style.display = 'none'; }
function closeImageModal() { imageModal.style.display = 'none'; imageModalImg.src = ''; imageModalInfo.innerHTML = ''; }

function bindEvents() {
    citySelect.addEventListener('change', (e) => { currentCity = e.target.value; currentPage = 1; updateCityFilterUI(); renderEvents(); });
    statusSelect.addEventListener('change', (e) => { currentStatus = e.target.value; currentPage = 1; renderEvents(); });
    sortSelect.addEventListener('change', (e) => { currentSort = e.target.value; currentPage = 1; renderEvents(); });
    modal.addEventListener('click', (e) => { if (e.target === modal) closeModal(); });
    document.querySelector('.close-modal').addEventListener('click', closeModal);
    imageModal.addEventListener('click', (e) => { if (e.target === imageModal) closeImageModal(); });
    closeImageModalBtn.addEventListener('click', closeImageModal);
    document.addEventListener('keydown', (e) => { if (e.key === 'Escape') { closeModal(); closeImageModal(); } });
}

function init() {
    updateCityFilterUI();
    bindEvents();
    renderEvents();
}

document.addEventListener('DOMContentLoaded', init);
