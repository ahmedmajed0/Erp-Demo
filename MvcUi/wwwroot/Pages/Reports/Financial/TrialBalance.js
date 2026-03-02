/* global Chart */

class TrialBalancePage {
    constructor() {
        this.filters = {
            startDate: null,
            endDate: null
        };

        this.allRows = [];
        this.currentFilter = 'all';

        this.charts = {
            balance: null,
            categories: null
        };

        this.init();
    }

    init() {
        this.bindEvents();
        this.initActionsMenu();
        this.setDefaultDates();
        this.readFilters();
        this.renderMeta();
        this.load();
    }

    bindEvents() {
        const apply = document.getElementById('tbApply');
        if (apply) {
            apply.addEventListener('click', () => {
                this.readFilters();
                this.renderMeta();
                this.load();
            });
        }

        const start = document.getElementById('tbStartDate');
        const end = document.getElementById('tbEndDate');

        if (start) {
            start.addEventListener('change', () => {
                this.readFilters();
                this.renderMeta();
            });
        }

        if (end) {
            end.addEventListener('change', () => {
                this.readFilters();
                this.renderMeta();
            });
        }

        const quickWrap = document.getElementById('tbQuickDates');
        if (quickWrap) {
            quickWrap.addEventListener('click', (e) => {
                const btn = e.target.closest('button[data-period]');
                if (!btn) return;

                const period = btn.getAttribute('data-period');
                this.applyQuickDate(period);

                quickWrap.querySelectorAll('button[data-period]').forEach(b => b.classList.remove('active'));
                btn.classList.add('active');
            });
        }

        const filterWrap = document.getElementById('tbFilterButtons');
        if (filterWrap) {
            filterWrap.addEventListener('click', (e) => {
                const btn = e.target.closest('button[data-filter]');
                if (!btn) return;

                const filter = btn.getAttribute('data-filter');
                this.currentFilter = filter;

                filterWrap.querySelectorAll('button[data-filter]').forEach(b => b.classList.remove('active'));
                btn.classList.add('active');

                this.renderTable();
            });
        }
    }

    initActionsMenu() {
        const ul = document.getElementById('tbActionsMenu');
        if (!ul) return;

        ul.innerHTML = '';

        ul.insertAdjacentHTML('beforeend', `
            <li>
                <button type="button" class="dropdown-item" id="tbPrintBtn">
                    <i class="fa-solid fa-print me-2"></i>طباعة
                </button>
            </li>
        `);

        ul.insertAdjacentHTML('beforeend', `<li><hr class="dropdown-divider"></li>`);

        ul.insertAdjacentHTML('beforeend', `
            <li>
                <button type="button" class="dropdown-item" id="tbExportExcelBtn">
                    <i class="fa-solid fa-file-excel me-2"></i>Excel
                </button>
            </li>
        `);

        ul.insertAdjacentHTML('beforeend', `
            <li>
                <button type="button" class="dropdown-item" id="tbExportCsvBtn">
                    <i class="fa-solid fa-file-csv me-2"></i>CSV
                </button>
            </li>
        `);

        ul.insertAdjacentHTML('beforeend', `<li><hr class="dropdown-divider"></li>`);

        ul.insertAdjacentHTML('beforeend', `
            <li>
                <button type="button" class="dropdown-item" id="tbRefreshBtn">
                    <i class="fa-solid fa-rotate me-2"></i>تحديث البيانات
                </button>
            </li>
        `);

        const printBtn = document.getElementById('tbPrintBtn');
        if (printBtn) printBtn.addEventListener('click', () => window.print());

        const exportExcelBtn = document.getElementById('tbExportExcelBtn');
        if (exportExcelBtn) exportExcelBtn.addEventListener('click', () => this.exportAsCsv(true));

        const exportCsvBtn = document.getElementById('tbExportCsvBtn');
        if (exportCsvBtn) exportCsvBtn.addEventListener('click', () => this.exportAsCsv(false));

        const refreshBtn = document.getElementById('tbRefreshBtn');
        if (refreshBtn) refreshBtn.addEventListener('click', () => {
            this.readFilters();
            this.renderMeta();
            this.load();
        });
    }

    setDefaultDates() {
        const start = document.getElementById('tbStartDate');
        const end = document.getElementById('tbEndDate');
        if (!start || !end) return;

        if (!start.value || !end.value) {
            const now = new Date();
            const first = new Date(now.getFullYear(), now.getMonth(), 1);
            const last = new Date(now.getFullYear(), now.getMonth() + 1, 0);

            start.value = this.formatDateInput(first);
            end.value = this.formatDateInput(last);

            const quickWrap = document.getElementById('tbQuickDates');
            if (quickWrap) {
                quickWrap.querySelectorAll('button[data-period]').forEach(b => b.classList.remove('active'));
                const monthBtn = quickWrap.querySelector('button[data-period="month"]');
                if (monthBtn) monthBtn.classList.add('active');
            }
        }
    }

    applyQuickDate(period) {
        const start = document.getElementById('tbStartDate');
        const end = document.getElementById('tbEndDate');
        if (!start || !end) return;

        const today = new Date();
        let s = new Date();
        let e = new Date();

        if (period === 'today') {
            s = new Date(today.getFullYear(), today.getMonth(), today.getDate());
            e = new Date(today.getFullYear(), today.getMonth(), today.getDate());
        }

        if (period === 'week') {
            const day = today.getDay();
            const diffToSaturday = 6 - day;
            s = new Date(today);
            s.setDate(today.getDate() - day);
            e = new Date(today);
            e.setDate(today.getDate() + diffToSaturday);
        }

        if (period === 'month') {
            s = new Date(today.getFullYear(), today.getMonth(), 1);
            e = new Date(today.getFullYear(), today.getMonth() + 1, 0);
        }

        if (period === 'quarter') {
            const q = Math.floor(today.getMonth() / 3);
            s = new Date(today.getFullYear(), q * 3, 1);
            e = new Date(today.getFullYear(), q * 3 + 3, 0);
        }

        if (period === 'year') {
            s = new Date(today.getFullYear(), 0, 1);
            e = new Date(today.getFullYear(), 11, 31);
        }

        start.value = this.formatDateInput(s);
        end.value = this.formatDateInput(e);

        this.readFilters();
        this.renderMeta();
    }

    readFilters() {
        const start = document.getElementById('tbStartDate');
        const end = document.getElementById('tbEndDate');

        this.filters.startDate = start && start.value ? start.value : null;
        this.filters.endDate = end && end.value ? end.value : null;
    }

    renderMeta() {
        const period = document.getElementById('tbCurrentPeriod');
        if (period) {
            const s = this.filters.startDate ? this.formatDateDisplay(this.filters.startDate) : '-';
            const e = this.filters.endDate ? this.formatDateDisplay(this.filters.endDate) : '-';
            period.textContent = `${s} - ${e}`;
        }

        const company = document.getElementById('tbCompanyName');
        if (company) company.textContent = '—';

        const currency = document.getElementById('tbCurrency');
        if (currency) currency.textContent = 'ج.م';

        const accountant = document.getElementById('tbAccountant');
        if (accountant) accountant.textContent = '—';
    }

    async load() {
        this.setLoading(true);

        try {
            const url = this.buildApiUrl();
            const res = await fetch(url, {
                method: 'GET',
                headers: { 'Accept': 'application/json' }
            });

            const json = await res.json();
            const data = json && json.data ? json.data : [];

            this.allRows = (data || []).map(r => this.normalizeRow(r));

            this.renderKPIs();
            this.renderStatus();
            this.renderTable();
            this.renderCharts();
        } catch (e) {
            this.allRows = [];
            this.renderKPIs();
            this.renderStatus();
            this.renderTable();
            this.destroyCharts();
        } finally {
            this.setLoading(false);
        }
    }

    buildApiUrl() {
        const qs = new URLSearchParams();
        if (this.filters.startDate) qs.set('StartDate', this.filters.startDate);
        if (this.filters.endDate) qs.set('EndDate', this.filters.endDate);
        return `/api/TrialBalance/get-trial-balance?${qs.toString()}`;
    }

    normalizeRow(r) {
        const lower = {};
        Object.keys(r || {}).forEach(k => {
            lower[k.toLowerCase()] = r[k];
        });

        return {
            code: lower.code || '',
            nameAr: lower.namear || '',
            nameEn: lower.nameen || '',
            accountCategory: Number(lower.accountcategory || 0),
            accountType: lower.accounttype !== null && lower.accounttype !== undefined ? Number(lower.accounttype) : null,
            totalDebit: Number(lower.totaldebit || 0),
            totalCredit: Number(lower.totalcredit || 0),
            balance: Number(lower.balance || 0)
        };
    }

    getFilteredRows() {
        if (this.currentFilter === 'all') return this.allRows;

        const cat = this.filterToCategory(this.currentFilter);
        if (!cat) return this.allRows;

        return this.allRows.filter(r => r.accountCategory === cat);
    }

    filterToCategory(filter) {
        if (filter === 'assets') return 1;
        if (filter === 'liabilities') return 2;
        if (filter === 'equity') return 3;
        if (filter === 'income') return 4;
        if (filter === 'expense') return 5;
        return null;
    }

    renderKPIs() {
        const totalDebit = this.allRows.reduce((a, b) => a + (Number(b.totalDebit) || 0), 0);
        const totalCredit = this.allRows.reduce((a, b) => a + (Number(b.totalCredit) || 0), 0);
        const net = totalDebit - totalCredit;

        const setText = (id, val) => {
            const el = document.getElementById(id);
            if (el) el.textContent = val;
        };

        setText('tbTotalDebit', this.formatMoney(totalDebit));
        setText('tbTotalCredit', this.formatMoney(totalCredit));
        setText('tbNetBalance', this.formatMoney(Math.abs(net)));
        setText('tbAccountCount', String(this.allRows.length));

        const netHint = document.getElementById('tbNetBalanceHint');
        if (netHint) {
            if (Math.abs(net) < 0.00001) {
                netHint.innerHTML = `<i class="fa-solid fa-circle-check"></i><span>ميزان متوازن تماماً</span>`;
            } else {
                netHint.innerHTML = `<i class="fa-solid fa-triangle-exclamation"></i><span>غير متوازن (فرق ${this.formatMoney(Math.abs(net))})</span>`;
            }
        }
    }

    renderStatus() {
        const totalDebit = this.allRows.reduce((a, b) => a + (Number(b.totalDebit) || 0), 0);
        const totalCredit = this.allRows.reduce((a, b) => a + (Number(b.totalCredit) || 0), 0);
        const diff = totalDebit - totalCredit;

        const badge = document.getElementById('tbStatusBadge');
        const text = document.getElementById('tbStatusText');

        if (!badge || !text) return;

        if (Math.abs(diff) < 0.00001) {
            badge.classList.remove('unbalanced');
            text.textContent = 'متوازن';
            badge.querySelector('i')?.classList.remove('fa-triangle-exclamation');
            badge.querySelector('i')?.classList.add('fa-circle-check');
        } else {
            badge.classList.add('unbalanced');
            text.textContent = 'غير متوازن';
            const i = badge.querySelector('i');
            if (i) {
                i.classList.remove('fa-circle-check');
                i.classList.add('fa-triangle-exclamation');
            }
        }
    }

    renderTable() {
        const body = document.getElementById('tbTableBody');
        if (!body) return;

        const rows = this.getFilteredRows();

        if (!rows.length) {
            body.innerHTML = `
                <tr>
                    <td colspan="5" class="text-muted text-center" style="padding: 18px;">No data</td>
                </tr>
            `;
            return;
        }

        let html = '';

        rows.forEach(r => {
            const name = r.nameAr || r.nameEn || '-';
            const type = this.categoryToUi(r.accountCategory);

            const debit = r.totalDebit > 0 ? this.formatMoney(r.totalDebit) : '-';
            const credit = r.totalCredit > 0 ? this.formatMoney(r.totalCredit) : '-';

            html += `
                <tr class="account-row" data-category="${r.accountCategory}">
                    <td><span class="account-code">${this.escapeHtml(r.code)}</span></td>
                    <td class="account-name">${this.escapeHtml(name)}</td>
                    <td><span class="account-type ${type.css}">${type.label}</span></td>
                    <td class="amount-cell ${debit === '-' ? 'zero' : ''}">${debit}</td>
                    <td class="amount-cell ${credit === '-' ? 'zero' : ''}">${credit}</td>
                </tr>
            `;
        });

        const totals = rows.reduce(
            (acc, r) => {
                acc.debit += (Number(r.totalDebit) || 0);
                acc.credit += (Number(r.totalCredit) || 0);
                return acc;
            },
            { debit: 0, credit: 0 }
        );

        html += `
            <tr class="subtotal-row">
                <td colspan="3" style="text-align: right; padding-right: 20px;"><strong>الإجمالي</strong></td>
                <td class="amount-cell">${this.formatMoney(totals.debit)}</td>
                <td class="amount-cell">${this.formatMoney(totals.credit)}</td>
            </tr>
        `;

        body.innerHTML = html;
    }

    categoryToUi(cat) {
        if (cat === 1) return { css: 'asset', label: 'أصل' };
        if (cat === 2) return { css: 'liability', label: 'خصم' };
        if (cat === 3) return { css: 'equity', label: 'ملكية' };
        if (cat === 4) return { css: 'income', label: 'إيراد' };
        if (cat === 5) return { css: 'expense', label: 'مصروف' };
        return { css: 'income', label: '—' };
    }

    renderCharts() {
        if (typeof Chart === 'undefined') return;

        const totalDebit = this.allRows.reduce((a, b) => a + (Number(b.totalDebit) || 0), 0);
        const totalCredit = this.allRows.reduce((a, b) => a + (Number(b.totalCredit) || 0), 0);

        const byCategory = (cat) => {
            return this.allRows
                .filter(r => r.accountCategory === cat)
                .reduce((acc, r) => {
                    acc.debit += (Number(r.totalDebit) || 0);
                    acc.credit += (Number(r.totalCredit) || 0);
                    return acc;
                }, { debit: 0, credit: 0 });
        };

        const assets = byCategory(1);
        const liab = byCategory(2);
        const equity = byCategory(3);
        const income = byCategory(4);
        const expense = byCategory(5);

        const balanceCtx = document.getElementById('tbBalanceChart');
        const catCtx = document.getElementById('tbAccountTypesChart');

        if (this.charts.balance) this.charts.balance.destroy();
        if (this.charts.categories) this.charts.categories.destroy();

        if (balanceCtx) {
            this.charts.balance = new Chart(balanceCtx, {
                type: 'doughnut',
                data: {
                    labels: ['إجمالي المدين', 'إجمالي الدائن'],
                    datasets: [{
                        data: [totalDebit, totalCredit],
                        backgroundColor: ['rgba(231, 76, 60, 0.8)', 'rgba(52, 152, 219, 0.8)'],
                        borderColor: ['rgba(231, 76, 60, 1)', 'rgba(52, 152, 219, 1)'],
                        borderWidth: 2
                    }]
                },
                options: {
                    responsive: true,
                    maintainAspectRatio: false,
                    plugins: {
                        legend: {
                            position: 'bottom',
                            labels: {
                                font: {
                                    family: 'Cairo',
                                    size: 14
                                },
                                padding: 20
                            }
                        },
                        tooltip: {
                            callbacks: {
                                label: (context) => {
                                    const label = context.label || '';
                                    const value = context.parsed;
                                    return `${label}: ${this.formatMoney(value)} ج.م`;
                                }
                            }
                        }
                    }
                }
            });
        }

        if (catCtx) {
            this.charts.categories = new Chart(catCtx, {
                type: 'bar',
                data: {
                    labels: ['الأصول', 'الخصوم', 'الملكية', 'الإيرادات', 'المصروفات'],
                    datasets: [{
                        label: 'المدين',
                        data: [assets.debit, liab.debit, equity.debit, income.debit, expense.debit],
                        backgroundColor: 'rgba(231, 76, 60, 0.8)',
                        borderColor: 'rgba(231, 76, 60, 1)',
                        borderWidth: 2
                    }, {
                        label: 'الدائن',
                        data: [assets.credit, liab.credit, equity.credit, income.credit, expense.credit],
                        backgroundColor: 'rgba(52, 152, 219, 0.8)',
                        borderColor: 'rgba(52, 152, 219, 1)',
                        borderWidth: 2
                    }]
                },
                options: {
                    responsive: true,
                    maintainAspectRatio: false,
                    plugins: {
                        legend: {
                            position: 'top',
                            labels: {
                                font: {
                                    family: 'Cairo',
                                    size: 14
                                }
                            }
                        },
                        tooltip: {
                            callbacks: {
                                label: (context) => `${context.dataset.label}: ${this.formatMoney(context.parsed.y)} ج.م`
                            }
                        }
                    },
                    scales: {
                        y: {
                            beginAtZero: true,
                            ticks: {
                                callback: (value) => value.toLocaleString('en-US') + ' ج.م',
                                font: { family: 'Cairo' }
                            }
                        },
                        x: {
                            ticks: { font: { family: 'Cairo' } }
                        }
                    }
                }
            });
        }
    }

    destroyCharts() {
        if (this.charts.balance) this.charts.balance.destroy();
        if (this.charts.categories) this.charts.categories.destroy();
        this.charts.balance = null;
        this.charts.categories = null;
    }

    exportAsCsv(asExcel) {
        const rows = this.getFilteredRows();

        const header = ['Code', 'NameAr', 'NameEn', 'AccountCategory', 'AccountType', 'TotalDebit', 'TotalCredit', 'Balance'];
        const lines = [header.join(',')];

        rows.forEach(r => {
            const line = [
                this.csvCell(r.code),
                this.csvCell(r.nameAr),
                this.csvCell(r.nameEn),
                this.csvCell(r.accountCategory),
                this.csvCell(r.accountType === null ? '' : r.accountType),
                this.csvCell(r.totalDebit),
                this.csvCell(r.totalCredit),
                this.csvCell(r.balance)
            ].join(',');

            lines.push(line);
        });

        const csv = lines.join('\r\n');
        const blob = new Blob([csv], { type: 'text/csv;charset=utf-8;' });

        const fileBase = 'TrialBalance';
        const ext = asExcel ? 'xls' : 'csv';
        const a = document.createElement('a');
        a.href = URL.createObjectURL(blob);
        a.download = `${fileBase}.${ext}`;
        document.body.appendChild(a);
        a.click();
        a.remove();
    }

    setLoading(isLoading) {
        const overlay = document.getElementById('tbLoadingOverlay');
        if (!overlay) return;
        overlay.style.display = isLoading ? 'flex' : 'none';
    }

    formatMoney(value) {
        const num = Number(value) || 0;
        return num.toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
    }

    formatDateInput(date) {
        const y = date.getFullYear();
        const m = String(date.getMonth() + 1).padStart(2, '0');
        const d = String(date.getDate()).padStart(2, '0');
        return `${y}-${m}-${d}`;
    }

    formatDateDisplay(yyyyMmDd) {
        if (!yyyyMmDd) return '-';
        const parts = yyyyMmDd.split('-');
        if (parts.length !== 3) return yyyyMmDd;
        return `${parts[2]}/${parts[1]}/${parts[0]}`;
    }

    escapeHtml(str) {
        return String(str || '')
            .replaceAll('&', '&amp;')
            .replaceAll('<', '&lt;')
            .replaceAll('>', '&gt;')
            .replaceAll('"', '&quot;')
            .replaceAll("'", '&#039;');
    }

    csvCell(v) {
        const s = String(v ?? '');
        const escaped = s.replaceAll('"', '""');
        return `"${escaped}"`;
    }
}

document.addEventListener('DOMContentLoaded', () => {
    // eslint-disable-next-line no-new
    new TrialBalancePage();
});
