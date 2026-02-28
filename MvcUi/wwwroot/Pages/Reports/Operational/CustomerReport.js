class CustomerReportPage {
    constructor() {
        this.state = {
            searchTerm: '',
            pageNumber: 1,
            pageSize: 10
        };

        this.isLoading = false;

        this.currentItems = [];

        this.init();
    }

    init() {
        this.bindEvents();
        this.initExportMenu();
        this.loadKpis();
        this.loadPage();
    }

    bindEvents() {
        const applyBtn = document.getElementById('crApplyFilters');
        if (applyBtn) {
            applyBtn.addEventListener('click', () => {
                this.state.pageNumber = 1;
                this.readFilters();
                this.loadPage();
            });
        }

        const refreshBtn = document.getElementById('crRefresh');
        if (refreshBtn) {
            refreshBtn.addEventListener('click', () => {
                this.readFilters();
                this.loadKpis();
                this.loadPage();
            });
        }

        const pageSize = document.getElementById('crPageSizeSelect');
        if (pageSize) {
            pageSize.addEventListener('change', () => {
                this.state.pageSize = Number(pageSize.value || 10);
                this.state.pageNumber = 1;
                this.loadPage();
            });
        }

        document.addEventListener('click', (e) => {
            const a = e.target?.closest?.('.page-link[data-page]');
            if (!a) return;
            e.preventDefault();

            const page = Number(a.getAttribute('data-page'));
            if (!Number.isFinite(page) || page < 1) return;
            if (this.isLoading) return;

            this.state.pageNumber = page;
            this.loadPage();
        });

        const search = document.getElementById('crSearchTerm');
        if (search) {
            search.addEventListener('keydown', (e) => {
                if (e.key === 'Enter') {
                    this.state.pageNumber = 1;
                    this.readFilters();
                    this.loadPage();
                }
            });
        }
    }

    initExportMenu() {
        const ul = document.getElementById('crExportButtons');
        if (!ul) return;

        ul.innerHTML = '';

        ul.insertAdjacentHTML('beforeend', `
            <li>
                <button type="button" class="dropdown-item" id="crExportExcelBtn">
                    <i class="fas fa-file-excel me-2"></i>Excel
                </button>
            </li>
        `);

        ul.insertAdjacentHTML('beforeend', `
            <li>
                <button type="button" class="dropdown-item" id="crExportCsvBtn">
                    <i class="fas fa-file-csv me-2"></i>CSV
                </button>
            </li>
        `);

        ul.insertAdjacentHTML('beforeend', `
            <li>
                <button type="button" class="dropdown-item" id="crPrintBtn">
                    <i class="fas fa-print me-2"></i>Print
                </button>
            </li>
        `);

        const excelBtn = document.getElementById('crExportExcelBtn');
        if (excelBtn) {
            excelBtn.addEventListener('click', () => this.exportCurrentPageAsCsv(true));
        }

        const csvBtn = document.getElementById('crExportCsvBtn');
        if (csvBtn) {
            csvBtn.addEventListener('click', () => this.exportCurrentPageAsCsv(false));
        }

        const printBtn = document.getElementById('crPrintBtn');
        if (printBtn) {
            printBtn.addEventListener('click', () => this.printCurrentPage());
        }
    }

    readFilters() {
        const term = document.getElementById('crSearchTerm')?.value ?? '';
        this.state.searchTerm = term.trim();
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
                console.error('CustomerReport API returned non-JSON response', {
                    url: fullUrl,
                    status: res.status,
                    statusText: res.statusText,
                    contentType,
                    preview: (text || '').slice(0, 200),
                    err
                });
            }

            if (!res.ok) {
                console.error('CustomerReport API error', {
                    url: fullUrl,
                    status: res.status,
                    statusText: res.statusText,
                    contentType,
                    body: text
                });
            }

            return json;
        } catch (err) {
            console.error('CustomerReport fetch failed', { url: fullUrl, err });
            return null;
        }
    }

    async loadKpis() {
        const response = await this.apiGet('/api/CustomerReport/get-kpis', null);
        const data = (response && response.success && response.data) ? response.data : response;
        if (!data) return;

        this.setText('crKpiTotalCustomers', this.formatInt(data.TotalCustomers ?? data.totalCustomers));
        this.setText('crKpiTotalInvoices', this.formatMoney(data.TotalInvoices ?? data.totalInvoices));
        this.setText('crKpiTotalPaid', this.formatMoney(data.TotalPaid ?? data.totalPaid));
        this.setText('crKpiTotalReturns', this.formatMoney(data.TotalReturns ?? data.totalReturns));
        this.setText('crKpiTotalOutstanding', this.formatMoney(data.TotalOutstanding ?? data.totalOutstanding));

        this.setText('crKpiTotalCustomersChange', '');
        this.setText('crKpiTotalInvoicesChange', '');
        this.setText('crKpiTotalPaidChange', '');
        this.setText('crKpiTotalReturnsChange', '');
        this.setText('crKpiTotalOutstandingChange', '');
    }

    async loadPage() {
        const body = document.getElementById('crBody');
        if (!body) return;

        this.showLoading(true);

        this.currentItems = [];

        const query = {
            searchTerm: this.state.searchTerm,
            pageNumber: this.state.pageNumber,
            pageSize: this.state.pageSize
        };

        const response = await this.apiGet('/api/CustomerReport/search', query);
        const data = (response && response.success && response.data) ? response.data : response;

        const items = data?.Items ?? data?.items ?? [];
        const totalRecords = Number(data?.TotalRecords ?? data?.totalRecords ?? 0);
        const pageNumber = Number(data?.PageNumber ?? data?.pageNumber ?? this.state.pageNumber);
        const totalPages = Number(data?.TotalPages ?? data?.totalPages ?? 1);
        const pageSize = Number(data?.PageSize ?? data?.pageSize ?? this.state.pageSize);

        this.state.pageNumber = pageNumber;
        this.state.pageSize = pageSize;

        this.updateResultsSummary({ TotalRecords: totalRecords });
        this.updateCounters({
            TotalRecords: totalRecords,
            PageNumber: pageNumber,
            PageSize: pageSize
        });
        this.renderPagination({
            TotalPages: totalPages,
            PageNumber: pageNumber
        });

        if (!Array.isArray(items) || !items.length) {
            body.innerHTML = this.renderEmptyTableRow('No data', 7);
            this.showLoading(false);
            return;
        }

        this.currentItems = items;

        body.innerHTML = '';
        items.forEach(x => {
            const name = x.CustomerName ?? x.customerName ?? '-';
            const code = x.CustomerCode ?? x.customerCode ?? '-';
            const opening = Number(x.OpeningBalance ?? x.openingBalance ?? 0);
            const invoices = Number(x.TotalInvoices ?? x.totalInvoices ?? 0);
            const paid = Number(x.TotalPaid ?? x.totalPaid ?? 0);
            const returns = Number(x.TotalReturns ?? x.totalReturns ?? 0);
            const current = Number(x.CurrentBalance ?? x.currentBalance ?? 0);

            body.insertAdjacentHTML('beforeend', `
                <tr>
                    <td class="text-center">${this.escapeHtml(name)}</td>
                    <td class="text-center">${this.escapeHtml(code)}</td>
                    <td class="text-center amount-cell">${this.formatMoney(opening)}</td>
                    <td class="text-center amount-cell">${this.formatMoney(invoices)}</td>
                    <td class="text-center amount-cell">${this.formatMoney(paid)}</td>
                    <td class="text-center amount-cell">${this.formatMoney(returns)}</td>
                    <td class="text-center amount-cell">${this.formatMoney(current)}</td>
                </tr>
            `);
        });

        this.showLoading(false);
    }

    exportCurrentPageAsCsv(asExcel) {
        const items = Array.isArray(this.currentItems) ? this.currentItems : [];
        if (!items.length) return;

        const headers = [
            'CustomerName',
            'CustomerCode',
            'OpeningBalance',
            'TotalInvoices',
            'TotalPaid',
            'TotalReturns',
            'CurrentBalance'
        ];

        const rows = items.map(x => {
            const name = x.CustomerName ?? x.customerName ?? '';
            const code = x.CustomerCode ?? x.customerCode ?? '';
            const opening = Number(x.OpeningBalance ?? x.openingBalance ?? 0);
            const invoices = Number(x.TotalInvoices ?? x.totalInvoices ?? 0);
            const paid = Number(x.TotalPaid ?? x.totalPaid ?? 0);
            const returns = Number(x.TotalReturns ?? x.totalReturns ?? 0);
            const current = Number(x.CurrentBalance ?? x.currentBalance ?? 0);

            return [
                name,
                code,
                this.formatMoney(opening),
                this.formatMoney(invoices),
                this.formatMoney(paid),
                this.formatMoney(returns),
                this.formatMoney(current)
            ];
        });

        const csv = this.toCsv([
            ['CustomerName', 'CustomerCode', 'OpeningBalance', 'TotalInvoices', 'TotalPaid', 'TotalReturns', 'CurrentBalance'],
            ...rows
        ]);

        const mime = 'text/csv;charset=utf-8;';
        const blob = new Blob([csv], { type: mime });
        const url = URL.createObjectURL(blob);

        const a = document.createElement('a');
        const date = new Date().toISOString().split('T')[0];
        const ext = asExcel ? 'xls' : 'csv';
        a.href = url;
        a.download = `CustomerBalances_${date}.${ext}`;
        document.body.appendChild(a);
        a.click();
        a.remove();
        URL.revokeObjectURL(url);
    }

    toCsv(table) {
        const escape = (v) => {
            const s = (v ?? '').toString();
            const needsQuotes = s.includes(',') || s.includes('\n') || s.includes('"');
            const escaped = s.replaceAll('"', '""');
            return needsQuotes ? `"${escaped}"` : escaped;
        };

        return (table || [])
            .map(row => (row || []).map(escape).join(','))
            .join('\n');
    }

    printCurrentPage() {
        const items = Array.isArray(this.currentItems) ? this.currentItems : [];

        const date = new Date().toISOString().split('T')[0];
        const title = `Customer Balances (${date})`;

        const rowsHtml = items.length
            ? items.map(x => {
                const name = this.escapeHtml(x.CustomerName ?? x.customerName ?? '-');
                const code = this.escapeHtml(x.CustomerCode ?? x.customerCode ?? '-');
                const opening = this.formatMoney(Number(x.OpeningBalance ?? x.openingBalance ?? 0));
                const invoices = this.formatMoney(Number(x.TotalInvoices ?? x.totalInvoices ?? 0));
                const paid = this.formatMoney(Number(x.TotalPaid ?? x.totalPaid ?? 0));
                const returns = this.formatMoney(Number(x.TotalReturns ?? x.totalReturns ?? 0));
                const current = this.formatMoney(Number(x.CurrentBalance ?? x.currentBalance ?? 0));

                return `
                    <tr>
                        <td>${name}</td>
                        <td>${code}</td>
                        <td>${opening}</td>
                        <td>${invoices}</td>
                        <td>${paid}</td>
                        <td>${returns}</td>
                        <td>${current}</td>
                    </tr>
                `;
            }).join('')
            : `
                <tr>
                    <td colspan="7" style="text-align:center; padding: 12px; color: #6c757d;">No data</td>
                </tr>
            `;

        const html = `
            <!doctype html>
            <html lang="ar" dir="rtl">
            <head>
                <meta charset="utf-8" />
                <meta name="viewport" content="width=device-width, initial-scale=1" />
                <title>${title}</title>
                <style>
                    body { font-family: Cairo, Arial, sans-serif; padding: 16px; }
                    h2 { margin: 0 0 12px 0; }
                    table { width: 100%; border-collapse: collapse; }
                    th, td { border: 1px solid #dee2e6; padding: 8px; font-size: 12px; }
                    th { background: #f8f9fa; }
                </style>
            </head>
            <body>
                <h2>${title}</h2>
                <table>
                    <thead>
                        <tr>
                            <th>العميل</th>
                            <th>كود العميل</th>
                            <th>الرصيد الافتتاحي</th>
                            <th>إجمالي الفواتير</th>
                            <th>إجمالي المدفوع</th>
                            <th>إجمالي المرتجعات</th>
                            <th>الرصيد الحالي</th>
                        </tr>
                    </thead>
                    <tbody>
                        ${rowsHtml}
                    </tbody>
                </table>
                <script>
                    window.onload = function() { window.print(); };
                </script>
            </body>
            </html>
        `;

        const w = window.open('', '_blank');
        if (!w) return;
        w.document.open();
        w.document.write(html);
        w.document.close();
    }

    showLoading(show) {
        this.isLoading = !!show;
        const overlay = document.getElementById('crLoadingOverlay');
        if (overlay) overlay.style.display = show ? 'flex' : 'none';
    }

    updateResultsSummary(data) {
        const totalRecords = data?.TotalRecords ?? data?.totalRecords ?? 0;
        const el = document.getElementById('crResultsSummary');
        if (el) el.textContent = this.formatInt(totalRecords);
    }

    updateCounters(data) {
        const pageNumber = Number(data?.PageNumber ?? data?.pageNumber ?? 1);
        const pageSize = Number(data?.PageSize ?? data?.pageSize ?? 10);
        const totalRecords = Number(data?.TotalRecords ?? data?.totalRecords ?? 0);

        const startItem = totalRecords === 0 ? 0 : ((pageNumber - 1) * pageSize) + 1;
        const endItem = Math.min(pageNumber * pageSize, totalRecords);

        this.setText('crStartItem', this.formatInt(startItem));
        this.setText('crEndItem', this.formatInt(endItem));
        this.setText('crTotalRecords', this.formatInt(totalRecords));

        const pageSizeSelect = document.getElementById('crPageSizeSelect');
        if (pageSizeSelect) pageSizeSelect.value = String(pageSize);
    }

    renderPagination(data) {
        const ul = document.getElementById('crPaginationList');
        if (!ul) return;
        ul.innerHTML = '';

        const pageNumber = Number(data?.PageNumber ?? data?.pageNumber ?? 1);
        const totalPages = Number(data?.TotalPages ?? data?.totalPages ?? 0);
        if (totalPages <= 1) return;

        const prevDisabled = pageNumber <= 1;
        ul.insertAdjacentHTML('beforeend', `
            <li class="page-item prev ${prevDisabled ? 'disabled' : ''}">
                <a class="page-link" href="javascript:void(0);" data-page="${pageNumber - 1}" ${prevDisabled ? 'tabindex="-1" aria-disabled="true"' : ''}>
                    <i class="icon-base ri ri-skip-back-mini-line scaleX-n1-rtl icon-22px"></i>
                </a>
            </li>
        `);

        const maxVisiblePages = 5;
        let startPage = Math.max(1, pageNumber - Math.floor(maxVisiblePages / 2));
        let endPage = Math.min(totalPages, startPage + maxVisiblePages - 1);
        if (endPage - startPage + 1 < maxVisiblePages) {
            startPage = Math.max(1, endPage - maxVisiblePages + 1);
        }

        if (startPage > 1) {
            ul.insertAdjacentHTML('beforeend', `
                <li class="page-item">
                    <a class="page-link" href="javascript:void(0);" data-page="1">1</a>
                </li>
            `);
            if (startPage > 2) {
                ul.insertAdjacentHTML('beforeend', `
                    <li class="page-item disabled">
                        <a class="page-link" href="javascript:void(0);">...</a>
                    </li>
                `);
            }
        }

        for (let i = startPage; i <= endPage; i++) {
            ul.insertAdjacentHTML('beforeend', `
                <li class="page-item ${i === pageNumber ? 'active' : ''}">
                    <a class="page-link" href="javascript:void(0);" data-page="${i}">${i}</a>
                </li>
            `);
        }

        if (endPage < totalPages) {
            if (endPage < totalPages - 1) {
                ul.insertAdjacentHTML('beforeend', `
                    <li class="page-item disabled">
                        <a class="page-link" href="javascript:void(0);">...</a>
                    </li>
                `);
            }
            ul.insertAdjacentHTML('beforeend', `
                <li class="page-item">
                    <a class="page-link" href="javascript:void(0);" data-page="${totalPages}">${totalPages}</a>
                </li>
            `);
        }

        const nextDisabled = pageNumber >= totalPages;
        ul.insertAdjacentHTML('beforeend', `
            <li class="page-item next ${nextDisabled ? 'disabled' : ''}">
                <a class="page-link" href="javascript:void(0);" data-page="${pageNumber + 1}" ${nextDisabled ? 'tabindex="-1" aria-disabled="true"' : ''}>
                    <i class="icon-base ri ri-skip-forward-mini-line scaleX-n1-rtl icon-22px"></i>
                </a>
            </li>
        `);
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

    setText(id, text) {
        const el = document.getElementById(id);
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

let customerReportPage;

document.addEventListener('DOMContentLoaded', () => {
    console.log('CustomerReportPage init');
    customerReportPage = new CustomerReportPage();
});
