class SalesReportPage {
    constructor() {
        this.state = {
            startDate: null,
            endDate: null,
            warehouseId: null,
            customerId: null
        };

        this.trendRaw = [];
        this.chart = null;

        this.init();
    }

    init() {
        this.bindEvents();
        this.initChart();
        this.applyDefaults();
        this.loadWarehouses();
        this.refreshAll();
    }

    bindEvents() {
        const applyBtn = document.getElementById('srApplyFilters');
        if (applyBtn) {
            applyBtn.addEventListener('click', () => {
                this.readFilters();
                this.refreshAll();
            });
        }

        const refreshCustomers = document.getElementById('srRefreshTopCustomers');
        if (refreshCustomers) {
            refreshCustomers.addEventListener('click', () => {
                this.readFilters();
                this.loadTopCustomers();
            });
        }

        const refreshProducts = document.getElementById('srRefreshTopProducts');
        if (refreshProducts) {
            refreshProducts.addEventListener('click', () => {
                this.readFilters();
                this.loadTopProducts();
            });
        }

    }

    applyDefaults() {
        const now = new Date();
        const firstDay = new Date(now.getFullYear(), now.getMonth(), 1);
        const fmt = (d) => d.toISOString().split('T')[0];

        const startEl = document.getElementById('srStartDate');
        const endEl = document.getElementById('srEndDate');

        if (startEl && !startEl.value) startEl.value = fmt(firstDay);
        if (endEl && !endEl.value) endEl.value = fmt(now);
    }

    readFilters() {
        const startDate = document.getElementById('srStartDate')?.value;
        const endDate = document.getElementById('srEndDate')?.value;
        const warehouseId = document.getElementById('srWarehouseId')?.value;
        const customerId = document.getElementById('srCustomerId')?.value;

        this.state.startDate = startDate || null;
        this.state.endDate = endDate || null;
        this.state.warehouseId = warehouseId || null;
        this.state.customerId = customerId || null;
    }

    buildQuery() {
        const q = {};

        if (this.state.startDate) q.startDate = this.state.startDate;
        if (this.state.endDate) q.endDate = this.state.endDate;
        if (this.state.warehouseId) q.warehouseId = this.state.warehouseId;
        if (this.state.customerId) q.customerId = this.state.customerId;

        return q;
    }

    buildQueryString(params) {
        const usp = new URLSearchParams();
        Object.keys(params || {}).forEach(k => {
            const v = params[k];
            if (v !== null && v !== undefined && v !== '') usp.append(k, v);
        });
        const qs = usp.toString();
        return qs ? `?${qs}` : '';
    }

    async apiGet(url, params) {
        const fullUrl = `${url}${this.buildQueryString(params)}`;
        try {
            const res = await fetch(fullUrl, {
                method: 'GET',
                credentials: 'same-origin',
                headers: {
                    'Accept': 'application/json'
                }
            });

            const contentType = res.headers.get('content-type') || '';
            const text = await res.text();
            let json = null;
            try {
                json = text ? JSON.parse(text) : null;
            } catch (err) {
                json = null;
                console.error('SalesReport API returned non-JSON response', {
                    url: fullUrl,
                    status: res.status,
                    statusText: res.statusText,
                    contentType,
                    preview: (text || '').slice(0, 200),
                    err
                });
            }

            if (!res.ok) {
                console.error('SalesReport API error', {
                    url: fullUrl,
                    status: res.status,
                    statusText: res.statusText,
                    contentType,
                    body: text
                });
            }

            if (!json && res.ok) {
                console.warn('SalesReport API response parsed as empty/null JSON', {
                    url: fullUrl,
                    status: res.status,
                    statusText: res.statusText,
                    contentType,
                    preview: (text || '').slice(0, 200)
                });
            }

            return json;
        } catch (err) {
            console.error('SalesReport fetch failed', { url: fullUrl, err });
            return null;
        }
    }

    refreshAll() {
        this.loadKpis();
        this.loadTrend();
        this.loadTopCustomers();
        this.loadTopProducts();
    }

    async loadWarehouses() {
        const select = document.getElementById('srWarehouseId');
        if (!select) return;

        const previousValue = select.value;

        const response = await this.apiGet('/api/Warehouses', null);
        const data = (response && response.success && response.data) ? response.data : response;
        const items = Array.isArray(data) ? data : [];

        // Keep the first "all" option
        select.innerHTML = '';
        select.insertAdjacentHTML('beforeend', `<option value="">جميع المستودعات</option>`);

        items.forEach(w => {
            const id = w.Id ?? w.id ?? w.WarehouseId ?? w.warehouseId;
            const name = w.Name ?? w.name ?? w.NameAr ?? w.nameAr ?? w.NameEn ?? w.nameEn ?? '-';
            if (!id) return;
            select.insertAdjacentHTML('beforeend', `<option value="${this.escapeHtml(id)}">${this.escapeHtml(name)}</option>`);
        });

        // Restore selection if possible
        if (previousValue) {
            select.value = previousValue;
        }
    }

    async loadKpis() {
        const response = await this.apiGet('/api/SalesReport/get-kpis', this.buildQuery());
        const data = (response && response.success && response.data) ? response.data : response;
        if (!data) return;

        this.setText('kpiTotalSales', this.formatMoney(data.TotalSales ?? data.totalSales));
        this.setText('kpiNetSales', this.formatMoney(data.NetSales ?? data.netSales));
        this.setText('kpiTotalReturns', this.formatMoney(data.TotalReturns ?? data.totalReturns));
        this.setText('kpiOutstandingAmount', this.formatMoney(data.OutstandingAmount ?? data.outstandingAmount));
        this.setText('kpiTotalInvoices', this.formatInt(data.TotalInvoices ?? data.totalInvoices));

        this.setText('kpiTotalSalesChange', '');
        this.setText('kpiNetSalesChange', '');
        this.setText('kpiReturnsChange', '');
        this.setText('kpiOutstandingChange', '');
        this.setText('kpiInvoicesChange', '');
    }

    async loadTrend() {
        const response = await this.apiGet('/api/SalesReport/get-trendChart', this.buildQuery());
        const data = (response && response.success && response.data) ? response.data : response;
        this.trendRaw = Array.isArray(data) ? data : [];
        this.updateTrendChartFromRaw();
    }

    async loadTopCustomers() {
        const host = document.getElementById('srTopCustomersBody');
        if (!host) return;
        host.innerHTML = this.renderLoadingTableRow(5);

        const response = await this.apiGet('/api/SalesReport/get-topCustomers', this.buildQuery());
        const data = (response && response.success && response.data) ? response.data : response;
        const items = Array.isArray(data) ? data : [];

        if (!items.length) {
            host.innerHTML = this.renderEmptyTableRow('No data', 5);
            return;
        }

        host.innerHTML = '';
        items.slice(0, 10).forEach((c, idx) => {
            const name = c.CustomerName ?? c.customerName ?? '-';

            const totalSales = Number(c.TotalSales ?? c.totalSales ?? 0);
            const totalReturns = Number(c.TotalReturns ?? c.totalReturns ?? 0);
            const netSales = Number(c.NetSales ?? c.netSales ?? 0);
            const totalInvoices = Number(c.TotalInvoices ?? c.totalInvoices ?? 0);

            const avatar = this.initials(name);
            const avatarColor = this.pickAvatarColor(idx);

            host.insertAdjacentHTML('beforeend', `
                <tr>
                    <td>
                        <div class="customer-name-cell">
                            <div class="customer-avatar" style="background-color: ${avatarColor};">${this.escapeHtml(avatar)}</div>
                            <div class="customer-details">
                                <div class="customer-name">${this.escapeHtml(name)}</div>
                            </div>
                        </div>
                    </td>
                    <td class="amount-cell">${this.formatMoney(totalSales)}</td>
                    <td class="amount-cell negative">-${this.formatMoney(totalReturns)}</td>
                    <td class="amount-cell">${this.formatMoney(netSales)}</td>
                    <td>${this.formatInt(totalInvoices)}</td>
                </tr>
            `);
        });
    }

    async loadTopProducts() {
        const host = document.getElementById('srTopProductsBody');
        if (!host) return;
        host.innerHTML = this.renderLoadingTableRow(6);

        const response = await this.apiGet('/api/SalesReport/get-topProducts', this.buildQuery());
        const data = (response && response.success && response.data) ? response.data : response;
        const items = Array.isArray(data) ? data : [];

        if (!items.length) {
            host.innerHTML = this.renderEmptyTableRow('No data', 6);
            return;
        }

        host.innerHTML = '';
        items.slice(0, 10).forEach((p, idx) => {
            const name = p.ProductName ?? p.productName ?? '-';

            const qtySold = Number(p.TotalQuantitySold ?? p.totalQuantitySold ?? 0);
            const totalSales = Number(p.TotalSales ?? p.totalSales ?? 0);
            const qtyReturned = Number(p.TotalQuantityReturned ?? p.totalQuantityReturned ?? 0);
            const netSales = Number(p.NetSales ?? p.netSales ?? 0);
            const returnPct = Number(p.ReturnPercentage ?? p.returnPercentage ?? 0);

            const avatar = this.initials(name);
            const avatarColor = this.pickAvatarColor(idx);

            const pctClass = returnPct < 5 ? 'low' : (returnPct < 15 ? 'medium' : 'high');

            host.insertAdjacentHTML('beforeend', `
                <tr>
                    <td>
                        <div class="customer-name-cell">
                            <div class="customer-avatar" style="background-color: ${avatarColor};">${this.escapeHtml(avatar)}</div>
                            <div class="customer-details">
                                <div class="customer-name">${this.escapeHtml(name)}</div>
                            </div>
                        </div>
                    </td>
                    <td>${this.formatNumber(qtySold)} وحدة</td>
                    <td class="amount-cell">${this.formatMoney(totalSales)}</td>
                    <td class="amount-cell negative">${this.formatNumber(qtyReturned)} وحدة</td>
                    <td class="amount-cell">${this.formatMoney(netSales)}</td>
                    <td>
                        <span class="percentage-badge ${pctClass}">${this.formatPercent(returnPct)}</span>
                    </td>
                </tr>
            `);
        });
    }

    renderLoadingTableRow(colspan) {
        return `
            <tr>
                <td colspan="${colspan}" class="text-muted" style="padding: 12px;">
                    Loading...
                </td>
            </tr>
        `;
    }

    renderEmptyTableRow(text, colspan) {
        return `
            <tr>
                <td colspan="${colspan}" class="text-muted" style="padding: 12px;">
                    ${this.escapeHtml(text)}
                </td>
            </tr>
        `;
    }

    initChart() {
        const canvas = document.getElementById('salesTrendChart');
        if (!canvas) return;

        const ctx = canvas.getContext('2d');
        this.chart = new Chart(ctx, {
            type: 'line',
            data: {
                labels: [],
                datasets: [
                    {
                        label: 'إجمالي المبيعات',
                        data: [],
                        borderColor: '#4361ee',
                        backgroundColor: 'rgba(67, 97, 238, 0.1)',
                        borderWidth: 3,
                        fill: false,
                        tension: 0.35,
                        pointRadius: 3,
                        pointHoverRadius: 5,
                        pointBackgroundColor: '#4361ee'
                    },
                    {
                        label: 'صافي المبيعات',
                        data: [],
                        borderColor: '#06ffa5',
                        backgroundColor: 'rgba(6, 255, 165, 0.1)',
                        borderWidth: 3,
                        fill: true,
                        tension: 0.35,
                        pointRadius: 3,
                        pointHoverRadius: 5,
                        pointBackgroundColor: '#06ffa5'
                    },
                    {
                        label: 'إجمالي المرتجعات',
                        data: [],
                        borderColor: '#ff006e',
                        backgroundColor: 'rgba(255, 0, 110, 0.08)',
                        borderWidth: 3,
                        fill: true,
                        tension: 0.35,
                        pointRadius: 3,
                        pointHoverRadius: 5,
                        pointBackgroundColor: '#ff006e'
                    }
                ]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                interaction: {
                    mode: 'index',
                    intersect: false
                },
                plugins: {
                    legend: {
                        position: 'top',
                        align: 'end',
                        labels: {
                            boxWidth: 12,
                            usePointStyle: true,
                            font: { family: 'Cairo' }
                        }
                    },
                    tooltip: {
                        backgroundColor: 'rgba(0, 0, 0, 0.8)',
                        titleFont: { family: 'Cairo' },
                        bodyFont: { family: 'Cairo' },
                        callbacks: {
                            label: (context) => {
                                let label = context.dataset.label || '';
                                if (label) label += ': ';
                                if (context.parsed.y !== null) {
                                    label += this.formatMoney(context.parsed.y);
                                }
                                return label;
                            }
                        }
                    }
                },
                scales: {
                    y: {
                        beginAtZero: true,
                        grid: {
                            display: true,
                            drawOnChartArea: true,
                            drawTicks: true,
                            drawBorder: true,
                            color: 'rgba(108, 117, 125, 0.35)',
                            lineWidth: 1
                        },
                        border: {
                            display: true,
                            color: 'rgba(108, 117, 125, 0.35)',
                            width: 1
                        },
                        ticks: {
                            callback: (value) => this.formatMoney(value),
                            font: { family: 'Cairo' }
                        }
                    },
                    x: {
                        grid: {
                            display: true,
                            drawOnChartArea: true,
                            drawTicks: true,
                            drawBorder: true,
                            color: 'rgba(108, 117, 125, 0.28)',
                            lineWidth: 1
                        },
                        border: {
                            display: true,
                            color: 'rgba(108, 117, 125, 0.28)',
                            width: 1
                        },
                        ticks: { font: { family: 'Cairo' } }
                    }
                }
            }
        });
    }

    updateTrendChartFromRaw() {
        if (!this.chart) return;

        const points = this.normalizeTrend(this.trendRaw);
        const mode = this.getAutoGroupByMode();

        this.updateTrendModeBadge(mode);

        this.chart.data.labels = points.map(p => this.formatTrendLabel(p.date, mode));
        this.chart.data.datasets[0].data = points.map(x => x.totalSales);
        this.chart.data.datasets[1].data = points.map(x => x.netSales);
        this.chart.data.datasets[2].data = points.map(x => x.totalReturns);
        this.chart.update();
    }

    updateTrendModeBadge(mode) {
        const el = document.getElementById('srTrendModeBadge');
        if (!el) return;

        const label = this.getTrendModeLabel(mode);
        el.textContent = label;

        // simple coloring by mode
        el.classList.remove('bg-secondary', 'bg-primary', 'bg-success', 'bg-info', 'bg-dark');
        if (mode === 'daily') el.classList.add('bg-primary');
        else if (mode === 'weekly') el.classList.add('bg-info');
        else if (mode === 'monthly') el.classList.add('bg-success');
        else if (mode === 'yearly') el.classList.add('bg-dark');
        else el.classList.add('bg-secondary');
    }

    getTrendModeLabel(mode) {
        if (mode === 'daily') return 'يوميا';
        if (mode === 'weekly') return 'اسبوعيا';
        if (mode === 'monthly') return 'شهريا';
        if (mode === 'yearly') return 'سنويا';
        return '';
    }

    getAutoGroupByMode() {
        // Mirror backend logic:
        // <= 31 days => Daily
        // <= 90 days => Weekly
        // <= 365 days => Monthly
        // else => Yearly
        if (!this.state.startDate || !this.state.endDate) return 'daily';

        const start = new Date(this.state.startDate);
        const end = new Date(this.state.endDate);
        if (isNaN(start.getTime()) || isNaN(end.getTime())) return 'daily';

        const diffMs = end.getTime() - start.getTime();
        const days = Math.floor(diffMs / 86400000);

        if (days <= 31) return 'daily';
        if (days <= 90) return 'weekly';
        if (days <= 365) return 'monthly';
        return 'yearly';
    }

    formatTrendLabel(date, mode) {
        if (!date) return '';
        if (mode === 'yearly') {
            return `${date.getFullYear()}`;
        }

        if (mode === 'monthly') {
            try {
                return new Intl.DateTimeFormat('en-US', {
                    month: 'short',
                    year: 'numeric'
                }).format(date);
            } catch {
                const y = date.getFullYear();
                const m = String(date.getMonth() + 1).padStart(2, '0');
                return `${y}-${m}`;
            }
        }

        if (mode === 'weekly') {
            // Display ISO week label like 2026-W07
            return this.weekKey(date);
        }

        // daily
        return this.dayLabel(date);
    }

    normalizeTrend(raw) {
        const arr = Array.isArray(raw) ? raw : [];
        return arr
            .map(x => {
                const dateKey = x.DateKey ?? x.dateKey;
                return {
                    date: dateKey ? new Date(dateKey) : null,
                    totalSales: Number(x.TotalSales ?? x.totalSales ?? 0),
                    netSales: Number(x.NetSales ?? x.netSales ?? 0),
                    totalReturns: Number(x.TotalReturns ?? x.totalReturns ?? 0)
                };
            })
            .filter(x => x.date && !isNaN(x.date.getTime()))
            .sort((a, b) => a.date - b.date);
    }

    weekKey(date) {
        const d = new Date(Date.UTC(date.getFullYear(), date.getMonth(), date.getDate()));
        const dayNum = d.getUTCDay() || 7;
        d.setUTCDate(d.getUTCDate() + 4 - dayNum);
        const yearStart = new Date(Date.UTC(d.getUTCFullYear(), 0, 1));
        const weekNo = Math.ceil((((d - yearStart) / 86400000) + 1) / 7);
        return `${d.getUTCFullYear()}-W${String(weekNo).padStart(2, '0')}`;
    }

    dayLabel(date) {
        const y = date.getFullYear();
        const m = String(date.getMonth() + 1).padStart(2, '0');
        const d = String(date.getDate()).padStart(2, '0');
        return `${y}-${m}-${d}`;
    }

    formatMoney(value) {
        const n = Number(value);
        if (isNaN(n)) return '0';

        // Raw numeric formatting (no currency symbol)
        return n.toLocaleString('en-US', {
            minimumFractionDigits: 2,
            maximumFractionDigits: 2
        });
    }

    formatInt(value) {
        const n = Number(value);
        if (isNaN(n)) return '0';
        return Math.trunc(n).toLocaleString('en-US');
    }

    formatNumber(value) {
        const n = Number(value);
        if (isNaN(n)) return '0';
        return n.toLocaleString('en-US');
    }

    formatPercent(value) {
        const n = Number(value);
        if (isNaN(n)) return '0%';
        return `${n.toFixed(1)}%`;
    }

    formatCompactNumber(value) {
        // Kept for compatibility, but now returns raw number format
        const n = Number(value);
        if (isNaN(n)) return value;
        return n.toLocaleString('en-US');
    }

    setText(selector, text) {
        const el = typeof selector === 'string' ? document.getElementById(selector) : null;
        if (el) el.textContent = text;
    }

    renderLoadingList() {
        return `
            <div class="list-item">
                <div class="list-item-name">
                    <div class="list-item-avatar"><i class="fas fa-spinner fa-spin"></i></div>
                    <div class="list-item-details">
                        <div class="list-item-name-text">Loading...</div>
                        <div class="list-item-subtitle">...</div>
                    </div>
                </div>
                <div class="list-item-value">...</div>
            </div>
        `;
    }

    renderEmptyList(text) {
        return `
            <div class="text-muted" style="padding: 10px 0;">${this.escapeHtml(text)}</div>
        `;
    }

    initials(name) {
        const s = (name || '').trim();
        if (!s) return '--';
        const parts = s.split(/\s+/).filter(Boolean);
        const a = parts[0]?.[0] || '-';
        const b = parts.length > 1 ? parts[1][0] : (parts[0]?.[1] || '');
        return (a + b).toUpperCase();
    }

    pickAvatarColor(i) {
        const colors = ['#4361ee', '#3f37c9', '#7209b7', '#ff006e', '#ffbe0b', '#00b4d8', '#06ffa5', '#4cc9f0'];
        return colors[i % colors.length];
    }

    escapeHtml(text) {
        return (text ?? '').toString()
            .replaceAll('&', '&amp;')
            .replaceAll('<', '&lt;')
            .replaceAll('>', '&gt;')
            .replaceAll('"', '&quot;')
            .replaceAll("'", '&#39;');
    }
}

let salesReportPage;

document.addEventListener('DOMContentLoaded', () => {
    console.log('SalesReportPage init');
    salesReportPage = new SalesReportPage();
});
