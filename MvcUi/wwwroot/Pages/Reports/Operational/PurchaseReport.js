class PurchaseReportPage {
    constructor() {
        this.state = {
            startDate: null,
            endDate: null,
            warehouseId: null,
            supplierId: null
        };

        this.trendRaw = [];
        this.trendPoints = [];
        this.chart = null;

        this.init();
    }

    init() {
        this.bindEvents();
        this.initChart();
        this.applyDefaults();
        this.loadWarehouses();
        this.loadSuppliers();
        this.refreshAll();
    }

    bindEvents() {
        const applyBtn = document.getElementById('prApplyFilters');
        if (applyBtn) {
            applyBtn.addEventListener('click', () => {
                this.readFilters();
                this.refreshAll();
            });
        }

        const refreshTopReturned = document.getElementById('prRefreshTopReturnedProducts');
        if (refreshTopReturned) {
            refreshTopReturned.addEventListener('click', () => {
                this.readFilters();
                this.loadTopReturnedProducts();
            });
        }
    }

    applyDefaults() {
        const now = new Date();
        const firstDay = new Date(now.getFullYear(), now.getMonth(), 1);
        const fmt = (d) => d.toISOString().split('T')[0];

        const startEl = document.getElementById('prStartDate');
        const endEl = document.getElementById('prEndDate');

        if (startEl && !startEl.value) startEl.value = fmt(firstDay);
        if (endEl && !endEl.value) endEl.value = fmt(now);
    }

    readFilters() {
        const startDate = document.getElementById('prStartDate')?.value;
        const endDate = document.getElementById('prEndDate')?.value;
        const warehouseId = document.getElementById('prWarehouseId')?.value;
        const supplierId = document.getElementById('prSupplierId')?.value;

        this.state.startDate = startDate || null;
        this.state.endDate = endDate || null;
        this.state.warehouseId = warehouseId || null;
        this.state.supplierId = supplierId || null;
    }

    buildQuery() {
        const q = {};
        if (this.state.startDate) q.startDate = this.state.startDate;
        if (this.state.endDate) q.endDate = this.state.endDate;
        if (this.state.warehouseId) q.warehouseId = this.state.warehouseId;
        if (this.state.supplierId) q.supplierId = this.state.supplierId;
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
                headers: { 'Accept': 'application/json' }
            });

            const contentType = res.headers.get('content-type') || '';
            const text = await res.text();

            let json = null;
            try {
                json = text ? JSON.parse(text) : null;
            } catch (err) {
                json = null;
                console.error('PurchaseReport API returned non-JSON response', {
                    url: fullUrl,
                    status: res.status,
                    statusText: res.statusText,
                    contentType,
                    preview: (text || '').slice(0, 200),
                    err
                });
            }

            if (!res.ok) {
                console.error('PurchaseReport API error', {
                    url: fullUrl,
                    status: res.status,
                    statusText: res.statusText,
                    contentType,
                    body: text
                });
            }

            return json;
        } catch (err) {
            console.error('PurchaseReport fetch failed', { url: fullUrl, err });
            return null;
        }
    }

    refreshAll() {
        this.loadKpis();
        this.loadTrend();
        this.loadTopReturnedProducts();
    }

    async loadWarehouses() {
        const select = document.getElementById('prWarehouseId');
        if (!select) return;

        const previousValue = select.value;

        const response = await this.apiGet('/api/Warehouses', null);
        const data = (response && response.success && response.data) ? response.data : response;
        const items = Array.isArray(data) ? data : [];

        select.innerHTML = '';
        select.insertAdjacentHTML('beforeend', `<option value="">جميع المستودعات</option>`);

        items.forEach(w => {
            const id = w.Id ?? w.id ?? w.WarehouseId ?? w.warehouseId;
            const name = w.Name ?? w.name ?? w.NameAr ?? w.nameAr ?? w.NameEn ?? w.nameEn ?? '-';
            if (!id) return;
            select.insertAdjacentHTML('beforeend', `<option value="${this.escapeHtml(id)}">${this.escapeHtml(name)}</option>`);
        });

        if (previousValue) select.value = previousValue;
    }

    async loadSuppliers() {
        const select = document.getElementById('prSupplierId');
        if (!select) return;

        const previousValue = select.value;

        const response = await this.apiGet('/api/Suppliers', null);
        const data = (response && response.success && response.data) ? response.data : response;
        const items = Array.isArray(data) ? data : [];

        select.innerHTML = '';
        select.insertAdjacentHTML('beforeend', `<option value="">جميع الموردين</option>`);

        items.forEach(s => {
            const id = s.Id ?? s.id ?? s.SupplierId ?? s.supplierId;
            const name = s.Name ?? s.name ?? s.NameAr ?? s.nameAr ?? s.NameEn ?? s.nameEn ?? s.SupplierName ?? s.supplierName ?? '-';
            if (!id) return;
            select.insertAdjacentHTML('beforeend', `<option value="${this.escapeHtml(id)}">${this.escapeHtml(name)}</option>`);
        });

        if (previousValue) select.value = previousValue;
    }

    async loadKpis() {
        const response = await this.apiGet('/api/PurchaseReport/get-kpis', this.buildQuery());
        const data = (response && response.success && response.data) ? response.data : response;
        if (!data) return;

        this.setText('prKpiTotalPurchases', this.formatMoney(data.TotalPurchases ?? data.totalPurchases));
        this.setText('prKpiTotalReturns', this.formatMoney(data.TotalReturns ?? data.totalReturns));
        this.setText('prKpiNetPurchases', this.formatMoney(data.NetPurchases ?? data.netPurchases));
        this.setText('prKpiTotalInvoices', this.formatInt(data.TotalInvoices ?? data.totalInvoices));

        this.setText('prKpiTotalPurchasesChange', '');
        this.setText('prKpiReturnsChange', '');
        this.setText('prKpiNetPurchasesChange', '');
        this.setText('prKpiInvoicesChange', '');
    }

    async loadTrend() {
        const response = await this.apiGet('/api/PurchaseReport/get-trendChart', this.buildQuery());
        const data = (response && response.success && response.data) ? response.data : response;
        this.trendRaw = Array.isArray(data) ? data : [];
        this.updateTrendChartFromRaw();
    }

    async loadTopReturnedProducts() {
        const host = document.getElementById('prTopReturnedProductsBody');
        if (!host) return;
        host.innerHTML = this.renderLoadingTableRow(5);

        const response = await this.apiGet('/api/PurchaseReport/get-top-returend-products', this.buildQuery());
        const data = (response && response.success && response.data) ? response.data : response;
        const items = Array.isArray(data) ? data : [];

        if (!items.length) {
            host.innerHTML = this.renderEmptyTableRow('No data', 5);
            return;
        }

        host.innerHTML = '';
        items.slice(0, 10).forEach(x => {
            const productName = x.ProductName ?? x.productName ?? '-';
            const supplierName = x.SupplierName ?? x.supplierName ?? '-';
            const returnCount = x.ReturnCount ?? x.returnCount ?? 0;
            const returnedQty = x.TotalReturnedQuantity ?? x.totalReturnedQuantity ?? 0;
            const returnValue = x.TotalReturnValue ?? x.totalReturnValue ?? 0;

            host.insertAdjacentHTML('beforeend', `
                <tr>
                    <td>${this.escapeHtml(productName)}</td>
                    <td>${this.escapeHtml(supplierName)}</td>
                    <td class="amount-cell">${this.formatInt(returnCount)}</td>
                    <td class="amount-cell">${this.formatNumber(returnedQty)}</td>
                    <td class="amount-cell">${this.formatMoney(returnValue)}</td>
                </tr>
            `);
        });
    }

    initChart() {
        const canvas = document.getElementById('purchaseTrendChart');
        if (!canvas) return;

        const ctx = canvas.getContext('2d');
        this.chart = new Chart(ctx, {
            type: 'line',
            data: {
                labels: [],
                datasets: [
                    {
                        label: 'إجمالي المشتريات',
                        data: [],
                        borderColor: '#4361ee',
                        backgroundColor: 'rgba(67, 97, 238, 0.10)',
                        borderWidth: 3,
                        pointRadius: 2,
                        pointHoverRadius: 4,
                        fill: false,
                        tension: 0.35
                    },
                    {
                        label: 'صافي المشتريات',
                        data: [],
                        borderColor: '#06ffa5',
                        backgroundColor: 'rgba(6, 255, 165, 0.10)',
                        borderWidth: 3,
                        pointRadius: 3,
                        pointHoverRadius: 5,
                        fill: true,
                        tension: 0.35
                    },
                    {
                        label: 'مرتجعات المشتريات',
                        data: [],
                        borderColor: '#ff006e',
                        backgroundColor: 'rgba(255, 0, 110, 0.08)',
                        borderWidth: 3,
                        pointRadius: 3,
                        pointHoverRadius: 5,
                        fill: true,
                        tension: 0.35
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
                        itemSort: (a, b) => {
                            const order = {
                                'إجمالي المشتريات': 1,
                                'مرتجعات المشتريات': 2,
                                'صافي المشتريات': 3
                            };
                            const oa = order[a.dataset.label] ?? 99;
                            const ob = order[b.dataset.label] ?? 99;
                            return oa - ob;
                        },
                        callbacks: {
                            label: (context) => {
                                let label = context.dataset.label || '';
                                if (label) label += ': ';
                                if (context.parsed.y !== null) {
                                    label += this.formatMoney(context.parsed.y);
                                }
                                return label;
                            },
                            afterBody: (contexts) => {
                                const first = Array.isArray(contexts) && contexts.length ? contexts[0] : null;
                                const idx = first ? first.dataIndex : -1;
                                const inv = idx >= 0 ? (this.trendPoints[idx]?.invoiceCount ?? 0) : 0;
                                const ret = idx >= 0 ? (this.trendPoints[idx]?.returnCount ?? 0) : 0;
                                return [
                                    `عدد فواتير المشتريات: ${this.formatInt(inv)}`,
                                    `عدد فواتير المرتجعات: ${this.formatInt(ret)}`
                                ];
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
        this.trendPoints = points;
        const mode = this.getAutoGroupByMode();

        this.updateTrendModeBadge(mode);

        this.chart.data.labels = points.map(p => this.formatTrendLabel(p.date, mode));
        this.chart.data.datasets[0].data = points.map(x => x.totalPurchases);
        this.chart.data.datasets[1].data = points.map(x => x.netPurchases);
        this.chart.data.datasets[2].data = points.map(x => x.totalReturns);
        this.chart.update();
    }

    getAutoGroupByMode() {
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

    updateTrendModeBadge(mode) {
        const el = document.getElementById('prTrendModeBadge');
        if (!el) return;

        const label = this.getTrendModeLabel(mode);
        el.textContent = label;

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
            return this.weekKey(date);
        }

        return this.dayLabel(date);
    }

    normalizeTrend(raw) {
        const arr = Array.isArray(raw) ? raw : [];
        return arr
            .map(x => {
                const dateKey = x.DateKey ?? x.dateKey;
                return {
                    date: dateKey ? new Date(dateKey) : null,
                    totalPurchases: Number(x.TotalPurchases ?? x.totalPurchases ?? 0),
                    netPurchases: Math.max(0, Number(x.NetPurchases ?? x.netPurchases ?? 0)),
/*                    netPurchases: Number(x.NetPurchases ?? x.netPurchases ?? 0),*/
                    totalReturns: Number(x.TotalReturns ?? x.totalReturns ?? 0),
                    invoiceCount: Number(x.InvoiceCount ?? x.invoiceCount ?? 0),
                    returnCount: Number(x.ReturnCount ?? x.returnCount ?? 0)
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

    setText(selector, text) {
        const el = typeof selector === 'string' ? document.getElementById(selector) : null;
        if (el) el.textContent = text;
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

    escapeHtml(text) {
        return (text ?? '').toString()
            .replaceAll('&', '&amp;')
            .replaceAll('<', '&lt;')
            .replaceAll('>', '&gt;')
            .replaceAll('"', '&quot;')
            .replaceAll("'", '&#39;');
    }
}

let purchaseReportPage;

document.addEventListener('DOMContentLoaded', () => {
    console.log('PurchaseReportPage init');
    purchaseReportPage = new PurchaseReportPage();
});
