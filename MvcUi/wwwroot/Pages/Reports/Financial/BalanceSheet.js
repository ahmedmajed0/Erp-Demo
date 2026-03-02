class BalanceSheetPage {
    constructor() {
        this.state = {
            asOfDate: null
        };

        this.data = [];
        this.charts = {
            assets: null,
            structure: null
        };

        this.init();
    }

    init() {
        this.bindEvents();
        this.initExportMenu();
        this.setDefaultAsOfDate();
        this.readFilters();
        this.renderMeta();
        this.load();
    }

    bindEvents() {
        const apply = document.getElementById('bsApply');
        if (apply) {
            apply.addEventListener('click', () => {
                this.readFilters();
                this.renderMeta();
                this.load();
            });
        }

        const asOf = document.getElementById('bsAsOfDate');
        if (asOf) {
            asOf.addEventListener('change', () => {
                this.readFilters();
                this.renderMeta();
            });
        }
    }

    initExportMenu() {
        const ul = document.getElementById('bsExportButtons');
        if (!ul) return;

        ul.innerHTML = '';

        ul.insertAdjacentHTML('beforeend', `
            <li>
                <button type="button" class="dropdown-item" id="bsPrintBtn">
                    <i class="fa-solid fa-print me-2"></i>طباعة
                </button>
            </li>
        `);

        ul.insertAdjacentHTML('beforeend', `<li><hr class="dropdown-divider"></li>`);

        ul.insertAdjacentHTML('beforeend', `
            <li>
                <button type="button" class="dropdown-item" id="bsExportExcelBtn">
                    <i class="fa-solid fa-file-excel me-2"></i>Excel
                </button>
            </li>
        `);

        ul.insertAdjacentHTML('beforeend', `
            <li>
                <button type="button" class="dropdown-item" id="bsExportCsvBtn">
                    <i class="fa-solid fa-file-csv me-2"></i>CSV
                </button>
            </li>
        `);

        const excelBtn = document.getElementById('bsExportExcelBtn');
        if (excelBtn) excelBtn.addEventListener('click', () => this.exportAsCsv(true));

        const csvBtn = document.getElementById('bsExportCsvBtn');
        if (csvBtn) csvBtn.addEventListener('click', () => this.exportAsCsv(false));

        const printBtn = document.getElementById('bsPrintBtn');
        if (printBtn) printBtn.addEventListener('click', () => window.print());
    }

    setDefaultAsOfDate() {
        const input = document.getElementById('bsAsOfDate');
        if (!input) return;

        if (!input.value) {
            const now = new Date();
            input.value = this.formatDateInput(now);
        }
    }

    readFilters() {
        const asOf = document.getElementById('bsAsOfDate')?.value;
        this.state.asOfDate = asOf || null;
    }

    renderMeta() {
        const issue = document.getElementById('bsIssueDate');
        if (issue) {
            const now = new Date();
            issue.textContent = now.toLocaleDateString('ar-EG');
        }

        const asOfLabel = document.getElementById('bsAsOfLabel');
        if (asOfLabel) {
            asOfLabel.textContent = this.state.asOfDate || '-';
        }
    }

    async load() {
        this.showLoading(true);

        const query = {
            asOfDate: this.state.asOfDate
        };

        const response = await this.apiGet('/api/BalanceSheet/search', query);
        const data = (response && response.success) ? (response.data || []) : (response || []);

        this.data = Array.isArray(data) ? data : [];

        this.renderAll();
        this.showLoading(false);
    }

    renderAll() {
        const groups = this.groupData(this.data);
        this.renderTable(groups);
        this.renderCharts(groups);
        this.renderBalanceStatus(groups);
    }

    groupData(items) {
        const normalized = (items || []).map(x => this.normalizeRow(x));

        const assets = normalized.filter(x => x.accountCategory === 1);
        const liabilities = normalized.filter(x => x.accountCategory === 2);
        const equity = normalized.filter(x => x.accountCategory === 3);

        const currentAssets = assets.filter(x => [1, 2, 3, 5].includes(x.accountType || 0));
        const fixedAssets = assets.filter(x => [4, 6].includes(x.accountType || 0));

        const currentLiabilities = liabilities.filter(x => [7, 8, 9].includes(x.accountType || 0));
        const nonCurrentLiabilities = liabilities.filter(x => [10].includes(x.accountType || 0));

        const equityItems = equity.filter(x => [11, 12].includes(x.accountType || 0) || true);

        const sum = (arr) => (arr || []).reduce((a, b) => a + (Number(b.balance) || 0), 0);

        const totals = {
            currentAssets: sum(currentAssets),
            fixedAssets: sum(fixedAssets),
            totalAssets: sum(assets),
            currentLiabilities: sum(currentLiabilities),
            nonCurrentLiabilities: sum(nonCurrentLiabilities),
            totalLiabilities: sum(liabilities),
            totalEquity: sum(equity),
            totalLiabEquity: sum(liabilities) + sum(equity)
        };

        return {
            assets,
            liabilities,
            equity,
            currentAssets,
            fixedAssets,
            currentLiabilities,
            nonCurrentLiabilities,
            equityItems,
            totals
        };
    }

    renderBalanceStatus(g) {
        const status = document.getElementById('bsBalanceStatus');
        if (!status) return;

        const diff = Math.abs((g.totals.totalAssets || 0) - (g.totals.totalLiabEquity || 0));
        const balanced = diff <= 0.01;

        if (balanced) {
            status.innerHTML = '<i class="fa-solid fa-circle-check"></i> الميزانية متوازنة';
            status.style.background = 'linear-gradient(135deg, #d4fc79 0%, #96e6a1 100%)';
            status.style.color = 'var(--success-color)';
        } else {
            status.innerHTML = '<i class="fa-solid fa-triangle-exclamation"></i> الميزانية غير متوازنة';
            status.style.background = 'linear-gradient(135deg, #fce38a 0%, #f38181 100%)';
            status.style.color = 'var(--danger-color)';
        }
    }

    renderTable(g) {
        const body = document.getElementById('bsTableBody');
        if (!body) return;

        const left = [];
        const right = [];

        const pushSectionHeader = (arr, label, iconHtml) => {
            arr.push({
                kind: 'header',
                label,
                iconHtml
            });
        };

        const pushAccount = (arr, row) => {
            arr.push({
                kind: 'account',
                code: row.code,
                name: row.nameAr || row.nameEn || '-',
                amount: row.balance
            });
        };

        const pushSubtotal = (arr, label, amount) => {
            arr.push({
                kind: 'subtotal',
                label,
                amount
            });
        };

        pushSectionHeader(left, 'الأصول المتداولة', '<i class="fas fa-exchange-alt" style="color: var(--secondary-color); margin-left: 10px;"></i>');
        g.currentAssets.forEach(r => pushAccount(left, r));
        pushSubtotal(left, 'إجمالي الأصول المتداولة', g.totals.currentAssets);

        pushSectionHeader(left, 'الأصول الثابتة', '<i class="fas fa-building" style="color: var(--primary-color); margin-left: 10px;"></i>');
        g.fixedAssets.forEach(r => pushAccount(left, r));
        pushSubtotal(left, 'إجمالي الأصول الثابتة', g.totals.fixedAssets);

        pushSectionHeader(right, 'الخصوم المتداولة', '<i class="fas fa-hand-holding-usd" style="color: var(--warning-color); margin-left: 10px;"></i>');
        g.currentLiabilities.forEach(r => pushAccount(right, r));
        pushSubtotal(right, 'إجمالي الخصوم المتداولة', g.totals.currentLiabilities);

        pushSectionHeader(right, 'الخصوم طويلة الأجل', '<i class="fas fa-hourglass-half" style="color: var(--danger-color); margin-left: 10px;"></i>');
        g.nonCurrentLiabilities.forEach(r => pushAccount(right, r));
        pushSubtotal(right, 'إجمالي الخصوم طويلة الأجل', g.totals.nonCurrentLiabilities);

        pushSectionHeader(right, 'حقوق الملكية', '<i class="fas fa-chart-pie" style="color: var(--success-color); margin-left: 10px;"></i>');
        g.equityItems.forEach(r => pushAccount(right, r));
        pushSubtotal(right, 'إجمالي حقوق الملكية', g.totals.totalEquity);

        const rows = [];
        const max = Math.max(left.length, right.length);

        for (let i = 0; i < max; i++) {
            rows.push({ left: left[i] || null, right: right[i] || null });
        }

        const tdHeader = (cell, side) => {
            if (!cell) return `<td colspan="2"></td>`;
            return `
                <td colspan="2" style="background: #f8f9fa; font-weight: 600; padding: 15px;">
                    ${cell.iconHtml || ''}${cell.label}
                </td>
            `;
        };

        const tdAccount = (cell) => {
            if (!cell) return `<td></td><td></td>`;

            const amountClass = (Number(cell.amount) || 0) < 0 ? 'account-amount negative' : 'account-amount';
            const amountText = this.formatMoney(Math.abs(Number(cell.amount) || 0));
            const display = (Number(cell.amount) || 0) < 0 ? `(${amountText})` : amountText;

            return `
                <td style="padding-right: 30px;">
                    <span class="account-code">${this.escapeHtml(cell.code || '')}</span>
                    <span class="account-name">${this.escapeHtml(cell.name || '')}</span>
                </td>
                <td class="${amountClass}">${display}</td>
            `;
        };

        const tdSubtotal = (cell) => {
            if (!cell) return `<td></td><td></td>`;

            return `
                <td style="padding-right: 30px; text-align: right;"><strong>${this.escapeHtml(cell.label)}</strong></td>
                <td class="account-amount">${this.formatMoney(cell.amount)}</td>
            `;
        };

        const renderSide = (cell, side) => {
            if (!cell) return { html: `<td></td><td></td>`, kind: 'empty' };

            if (cell.kind === 'header') return { html: tdHeader(cell, side), kind: 'header' };
            if (cell.kind === 'subtotal') return { html: tdSubtotal(cell), kind: 'subtotal' };
            return { html: tdAccount(cell), kind: 'account' };
        };

        let html = '';
        rows.forEach(r => {
            const l = renderSide(r.left, 'left');
            const ri = renderSide(r.right, 'right');

            const isHeaderRow = l.kind === 'header' || ri.kind === 'header';
            const isSubtotalRow = l.kind === 'subtotal' || ri.kind === 'subtotal';

            const trClass = isSubtotalRow ? 'subtotal-row' : 'account-row';
            html += `<tr class="${trClass}">${l.html}${ri.html}</tr>`;

            if (isHeaderRow) {
                // already styled via the tdHeader
            }
        });

        html += `
            <tr class="total-row">
                <td style="padding-right: 30px; text-align: right;">
                    <i class="fas fa-calculator" style="color: var(--primary-color); margin-left: 10px;"></i>
                    <strong>إجمالي الأصول</strong>
                </td>
                <td class="account-amount">${this.formatMoney(g.totals.totalAssets)}</td>
                <td style="padding-right: 30px; text-align: right;">
                    <i class="fas fa-calculator" style="color: var(--primary-color); margin-left: 10px;"></i>
                    <strong>إجمالي الخصوم + حقوق الملكية</strong>
                </td>
                <td class="account-amount">${this.formatMoney(g.totals.totalLiabEquity)}</td>
            </tr>
        `;

        body.innerHTML = html;
    }

    renderCharts(g) {
        if (typeof Chart === 'undefined') return;

        const assetsCtx = document.getElementById('assetsChart');
        const structureCtx = document.getElementById('structureChart');

        if (this.charts.assets) this.charts.assets.destroy();
        if (this.charts.structure) this.charts.structure.destroy();

        if (assetsCtx) {
            this.charts.assets = new Chart(assetsCtx, {
                type: 'doughnut',
                data: {
                    labels: ['الأصول المتداولة', 'الأصول الثابتة'],
                    datasets: [{
                        data: [Math.max(0, g.totals.currentAssets), Math.max(0, g.totals.fixedAssets)],
                        backgroundColor: ['rgba(52, 152, 219, 0.8)', 'rgba(155, 89, 182, 0.8)'],
                        borderColor: ['rgba(52, 152, 219, 1)', 'rgba(155, 89, 182, 1)'],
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
                                    family: 'Tajawal',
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
                                    const total = context.dataset.data.reduce((a, b) => a + b, 0);
                                    const pct = total === 0 ? 0 : ((value / total) * 100);
                                    return `${label}: ${this.formatMoney(value)} ج.م (${pct.toFixed(1)}%)`;
                                }
                            }
                        }
                    }
                }
            });
        }

        if (structureCtx) {
            this.charts.structure = new Chart(structureCtx, {
                type: 'bar',
                data: {
                    labels: ['الخصوم المتداولة', 'الخصوم طويلة الأجل', 'حقوق الملكية'],
                    datasets: [{
                        label: 'القيمة',
                        data: [Math.max(0, g.totals.currentLiabilities), Math.max(0, g.totals.nonCurrentLiabilities), Math.max(0, g.totals.totalEquity)],
                        backgroundColor: ['rgba(243, 156, 18, 0.8)', 'rgba(231, 76, 60, 0.8)', 'rgba(39, 174, 96, 0.8)'],
                        borderColor: ['rgba(243, 156, 18, 1)', 'rgba(231, 76, 60, 1)', 'rgba(39, 174, 96, 1)'],
                        borderWidth: 2
                    }]
                },
                options: {
                    responsive: true,
                    maintainAspectRatio: false,
                    plugins: {
                        legend: { display: false },
                        tooltip: {
                            callbacks: {
                                label: (context) => `${this.formatMoney(context.parsed.y)} ج.م`
                            }
                        }
                    },
                    scales: {
                        y: {
                            beginAtZero: true,
                            ticks: {
                                callback: (value) => value.toLocaleString('en-US') + ' ج.م',
                                font: { family: 'Tajawal' }
                            }
                        },
                        x: {
                            ticks: { font: { family: 'Tajawal' } }
                        }
                    }
                }
            });
        }
    }

    exportAsCsv(asExcel) {
        const rows = (this.data || []).map(r => {
            const n = this.normalizeRow(r);
            return [
                n.code,
                n.nameAr,
                n.nameEn,
                n.accountCategory,
                n.accountType,
                n.balance
            ];
        });

        const csv = this.toCsv([
            ['Code', 'NameAr', 'NameEn', 'AccountCategory', 'AccountType', 'Balance'],
            ...rows
        ]);

        const blob = new Blob([csv], { type: 'text/csv;charset=utf-8;' });
        const url = URL.createObjectURL(blob);
        const a = document.createElement('a');
        const date = (this.state.asOfDate || new Date().toISOString().split('T')[0]);
        a.href = url;
        a.download = `BalanceSheet_${date}.${asExcel ? 'xls' : 'csv'}`;
        document.body.appendChild(a);
        a.click();
        a.remove();
        URL.revokeObjectURL(url);
    }

    toCsv(table) {
        const escape = (v) => {
            const str = (v ?? '').toString();
            const needsQuotes = str.includes(',') || str.includes('\n') || str.includes('"');
            const escaped = str.replaceAll('"', '""');
            return needsQuotes ? `"${escaped}"` : escaped;
        };

        return (table || []).map(r => (r || []).map(escape).join(',')).join('\n');
    }

    normalizeRow(x) {
        return {
            code: x.Code ?? x.code ?? '',
            nameAr: x.NameAr ?? x.nameAr ?? '',
            nameEn: x.NameEn ?? x.nameEn ?? '',
            accountType: this.toNullableInt(x.AccountType ?? x.accountType),
            accountCategory: this.toInt(x.AccountCategory ?? x.accountCategory),
            parentId: x.ParentId ?? x.parentId ?? null,
            isPostingAccount: !!(x.IsPostingAccount ?? x.isPostingAccount),
            balance: Number(x.Balance ?? x.balance ?? 0)
        };
    }

    toInt(v) {
        const n = Number(v);
        return isFinite(n) ? n : 0;
    }

    toNullableInt(v) {
        if (v === null || v === undefined) return null;
        const n = Number(v);
        return isFinite(n) ? n : null;
    }

    async apiGet(url, params) {
        const fullUrl = `${url}${this.buildQueryString(params)}`;

        try {
            const res = await fetch(fullUrl, {
                method: 'GET',
                credentials: 'same-origin',
                headers: { 'Accept': 'application/json' }
            });

            const text = await res.text();
            try {
                return text ? JSON.parse(text) : null;
            } catch (err) {
                console.error('BalanceSheet: non-JSON response', {
                    url: fullUrl,
                    status: res.status,
                    statusText: res.statusText,
                    preview: (text || '').slice(0, 200),
                    err
                });
                return null;
            }
        } catch (err) {
            console.error('BalanceSheet: fetch failed', { url: fullUrl, err });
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
        const overlay = document.getElementById('bsLoadingOverlay');
        if (overlay) overlay.style.display = show ? 'flex' : 'none';
    }

    setText(id, value) {
        const el = document.getElementById(id);
        if (el) el.textContent = value;
    }

    formatMoney(value) {
        const n = Number(value);
        if (!isFinite(n)) return '0';
        return n.toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
    }

    formatDateInput(date) {
        const yyyy = date.getFullYear();
        const mm = String(date.getMonth() + 1).padStart(2, '0');
        const dd = String(date.getDate()).padStart(2, '0');
        return `${yyyy}-${mm}-${dd}`;
    }

    escapeHtml(s) {
        return (s ?? '').toString()
            .replaceAll('&', '&amp;')
            .replaceAll('<', '&lt;')
            .replaceAll('>', '&gt;')
            .replaceAll('"', '&quot;')
            .replaceAll("'", '&#39;');
    }
}

let balanceSheetPage;

document.addEventListener('DOMContentLoaded', () => {
    balanceSheetPage = new BalanceSheetPage();
});
