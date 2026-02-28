class ProfitAndLossStatementReportPage {
    constructor() {
        this.state = {
            startDate: null,
            endDate: null,
            ignoreDateFilter: false
        };

        this.statement = null;

        this.init();
    }

    init() {
        this.bindEvents();
        this.setDefaultCurrentMonth();
        this.readFilters();
        this.loadStatement();
    }

    bindEvents() {
        const applyBtn = document.getElementById('plApplyFilters');
        if (applyBtn) {
            applyBtn.addEventListener('click', () => {
                this.readFilters();
                this.loadStatement();
            });
        }

        const ignore = document.getElementById('plIgnoreDate');
        if (ignore) {
            ignore.addEventListener('change', () => {
                this.applyIgnoreDateUi();
            });
        }

        const printBtn = document.getElementById('plPrintBtn');
        if (printBtn) {
            printBtn.addEventListener('click', () => window.print());
        }
    }

    setDefaultCurrentMonth() {
        const now = new Date();
        const start = new Date(now.getFullYear(), now.getMonth(), 1);
        const end = new Date(now.getFullYear(), now.getMonth() + 1, 0);

        const startInput = document.getElementById('plStartDate');
        const endInput = document.getElementById('plEndDate');

        if (startInput && !startInput.value) startInput.value = this.formatDateInput(start);
        if (endInput && !endInput.value) endInput.value = this.formatDateInput(end);

        const ignore = document.getElementById('plIgnoreDate');
        if (ignore && ignore.checked === true) {
            ignore.checked = false;
        }

        this.applyIgnoreDateUi();
    }

    applyIgnoreDateUi() {
        const ignore = !!document.getElementById('plIgnoreDate')?.checked;
        const start = document.getElementById('plStartDate');
        const end = document.getElementById('plEndDate');

        if (start) start.disabled = ignore;
        if (end) end.disabled = ignore;
    }

    readFilters() {
        const start = document.getElementById('plStartDate')?.value;
        const end = document.getElementById('plEndDate')?.value;
        const ignore = !!document.getElementById('plIgnoreDate')?.checked;

        this.state.ignoreDateFilter = ignore;
        this.state.startDate = ignore ? null : (start || null);
        this.state.endDate = ignore ? null : (end || null);
    }

    async loadStatement() {
        this.showLoading(true);

        const query = {
            startDate: this.state.startDate,
            endDate: this.state.endDate,
            ignoreDateFilter: this.state.ignoreDateFilter
        };

        const response = await this.apiGet('/api/ProfitAndLossStatementReport/statement', query);

        const statement = (response && response.success) ? response.data : response;
        this.statement = statement || null;

        this.render();
        this.showLoading(false);
    }

    render() {
        const s = this.statement ? this.normalizeStatement(this.statement) : null;

        this.setMoney('plRevenue', s?.revenue, true);
        this.setMoney('plSalesReturns', s?.salesReturns, false, true);
        this.setMoney('plNetRevenue', s?.netRevenue);
        this.setMoney('plCostOfRevenue', s?.costOfRevenue, false, true);
        this.setMoney('plGrossProfit', s?.grossProfit);
        this.setMoney('plOperatingExpenses', s?.operatingExpenses, false, true);
        this.setMoney('plDepreciation', s?.depreciation, false, true);
        this.setMoney('plOperatingProfit', s?.operatingProfit);
        this.setMoney('plOtherIncome', s?.otherIncome, true);
        this.setMoney('plOtherExpenses', s?.otherExpenses, false, true);
        this.setMoney('plProfitBeforeTax', s?.profitBeforeTax);
        this.setMoney('plTaxExpense', s?.taxExpense, false, true);

        const netProfitEl = document.getElementById('plNetProfit');
        if (netProfitEl) {
            const net = s?.netProfit;
            netProfitEl.textContent = net === null || net === undefined
                ? '-'
                : `${this.formatMoney(net)} ج.م`;
        }

        this.updateStatusBadge(s?.netProfit);
    }

    updateStatusBadge(netProfit) {
        const badge = document.getElementById('plStatusBadge');
        const text = document.getElementById('plStatusText');

        if (!badge || !text) return;

        const n = Number(netProfit);
        if (!isFinite(n)) {
            badge.classList.remove('profit');
            badge.classList.remove('loss');
            badge.classList.add('profit');
            text.textContent = 'مؤشر الأداء';
            return;
        }

        if (n >= 0) {
            badge.classList.remove('loss');
            badge.classList.add('profit');
            text.textContent = 'مؤشر الأداء: ممتاز';
        } else {
            badge.classList.remove('profit');
            badge.classList.add('loss');
            text.textContent = 'مؤشر الأداء: خسارة';
        }
    }

    setMoney(elementId, value, preferPositiveClass, displayAsNegative = false) {
        const el = document.getElementById(elementId);
        if (!el) return;

        if (value === null || value === undefined) {
            el.textContent = '-';
            return;
        }

        const n = Number(value);
        if (!isFinite(n)) {
            el.textContent = '-';
            return;
        }

        const absText = this.formatMoney(Math.abs(n));
        const shouldShowParen = displayAsNegative && n !== 0;

        el.textContent = shouldShowParen ? `(${absText})` : this.formatMoney(n);

        el.classList.remove('positive');
        el.classList.remove('negative');

        if (displayAsNegative) {
            el.classList.add('negative');
            return;
        }

        if (preferPositiveClass) {
            el.classList.add(n >= 0 ? 'positive' : 'negative');
        }
    }

    normalizeStatement(data) {
        return {
            revenue: Number(data.Revenue ?? data.revenue ?? 0),
            salesReturns: Number(data.SalesReturns ?? data.salesReturns ?? 0),
            netRevenue: Number(data.NetRevenue ?? data.netRevenue ?? 0),
            costOfRevenue: Number(data.CostOfRevenue ?? data.costOfRevenue ?? 0),
            grossProfit: Number(data.GrossProfit ?? data.grossProfit ?? 0),
            operatingExpenses: Number(data.OperatingExpenses ?? data.operatingExpenses ?? 0),
            depreciation: Number(data.Depreciation ?? data.depreciation ?? 0),
            totalOperatingExpenses: Number(data.TotalOperatingExpenses ?? data.totalOperatingExpenses ?? 0),
            operatingProfit: Number(data.OperatingProfit ?? data.operatingProfit ?? 0),
            otherIncome: Number(data.OtherIncome ?? data.otherIncome ?? 0),
            otherExpenses: Number(data.OtherExpenses ?? data.otherExpenses ?? 0),
            profitBeforeTax: Number(data.ProfitBeforeTax ?? data.profitBeforeTax ?? 0),
            taxExpense: Number(data.TaxExpense ?? data.taxExpense ?? 0),
            netProfit: Number(data.NetProfit ?? data.netProfit ?? 0)
        };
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

            const text = await res.text();
            try {
                return text ? JSON.parse(text) : null;
            } catch (err) {
                console.error('ProfitAndLossStatementReport: non-JSON response', {
                    url: fullUrl,
                    status: res.status,
                    statusText: res.statusText,
                    preview: (text || '').slice(0, 200),
                    err
                });
                return null;
            }
        } catch (err) {
            console.error('ProfitAndLossStatementReport: fetch failed', { url: fullUrl, err });
            return null;
        }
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

    showLoading(show) {
        const overlay = document.getElementById('plLoadingOverlay');
        if (overlay) overlay.style.display = show ? 'flex' : 'none';
    }

    formatMoney(value) {
        const n = Number(value);
        if (!isFinite(n)) return '0.00';

        return n.toLocaleString('en-US', {
            minimumFractionDigits: 2,
            maximumFractionDigits: 2
        });
    }

    formatDateInput(date) {
        const yyyy = date.getFullYear();
        const mm = String(date.getMonth() + 1).padStart(2, '0');
        const dd = String(date.getDate()).padStart(2, '0');
        return `${yyyy}-${mm}-${dd}`;
    }
}

let profitAndLossStatementReportPage;

document.addEventListener('DOMContentLoaded', () => {
    profitAndLossStatementReportPage = new ProfitAndLossStatementReportPage();
});
