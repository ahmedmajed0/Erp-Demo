// ============================================================
//  GenericPagination — reusable class for all pages
//  المسؤولية: عرض الجدول، بحث، pagination، export فقط
//  الـ Add/Edit/Delete مسؤولية كل صفحة لوحدها
// ============================================================
class GenericPagination {
    constructor(config) {
        this.config = {
            // Table
            tableId: config.tableId || 'dataTable',
            tbodyId: config.tbodyId || 'dataTableBody',
            // API
            apiBase: config.apiBase,
            extraQueryParams: config.extraQueryParams || null, // object OR () => object
            // Export
            reportTitle: config.reportTitle || 'Report',
            exportFilename: config.exportFilename || 'Export',
            exportMenuId: config.exportMenuId || '#exportButtons',
            printLabel: config.printLabel || 'طباعة',
            // UI IDs
            searchFormId: config.searchFormId || '#searchForm',
            searchInputId: config.searchInputId || '#searchInput',
            pageSizeId: config.pageSizeId || '#pageSizeSelect',
            paginationId: config.paginationId || '#paginationList',
            loadingId: config.loadingId || '#loadingOverlay',
            startItemId: config.startItemId || '#startItem',
            endItemId: config.endItemId || '#endItem',
            totalRecordsId: config.totalRecordsId || '#totalRecords',
            // Text
            noDataMessage: config.noDataMessage || 'No records found',
            noDataSubtext: config.noDataSubtext || 'Try adjusting your search or filter',
            noDataIcon: config.noDataIcon || 'fas fa-inbox',
            isSearchingFn: config.isSearchingFn || null,
            noDataAction: config.noDataAction || null, // { label: 'Add New', icon: 'fas fa-plus', onClick: fn }
            // Callback
            renderRow: config.renderRow,      // fn(item, index, rowNumber) → HTML string
        };

        this.currentState = { pageNumber: 1, pageSize: 10, searchTerm: '' };
        this.sortState = { column: null, direction: null };
        this.dataTable = null;

        this._init();
    }

    // ─── Private: bootstrap everything ───────────────────────
    _init() {
        this._loadData(this.currentState);

        setTimeout(() => this._initDataTable(), 100);

        $(this.config.searchFormId).on('submit', (e) => {
            e.preventDefault();
            const $searchInput = $(this.config.searchInputId);
            const rawSearchTerm = $searchInput.length ? $searchInput.val() : '';
            this.currentState.searchTerm = (rawSearchTerm || '').toString().trim();
            this.currentState.pageNumber = 1;
            this._loadData(this.currentState);
        });

        $(this.config.pageSizeId).on('change', (e) => {
            this.currentState.pageSize = $(e.target).val();
            this.currentState.pageNumber = 1;
            this._loadData(this.currentState);
        });

        $(document).on('click', '.page-link[data-page]', (e) => {
            e.preventDefault();
            const p = parseInt($(e.currentTarget).data('page'));
            if (!isNaN(p)) {
                this.currentState.pageNumber = p;
                this._loadData(this.currentState);
            }
        });

        // No-data action button
        $(document).on('click', '.gp-nodata-action', () => {
            this.config.noDataAction?.onClick?.();
        });

        // Sorting
        $(document).on(
            'click',
            `#${this.config.tableId} thead th.sorting,
             #${this.config.tableId} thead th.sorting_asc,
             #${this.config.tableId} thead th.sorting_desc`,
            (e) => {
                const $th = $(e.currentTarget);
                if ($th.hasClass('no-sort')) return;
                const col = $th.index();
                if (this.sortState.column === col) {
                    this.sortState.direction = this.sortState.direction === 'asc' ? 'desc' : 'asc';
                } else {
                    this.sortState.column = col;
                    this.sortState.direction = 'asc';
                }
                this._applySortClasses();
                this._sortTableBody();
            }
        );
    }

    // ─── Public: reload data (useful after add/edit/delete) ──
    reload() {
        this._loadData(this.currentState);
    }

    // ─── Sort helpers ─────────────────────────────────────────
    _applySortClasses() {
        $(`#${this.config.tableId} thead th`).each((i, th) => {
            const $th = $(th);
            if ($th.hasClass('no-sort')) return;
            $th.removeClass('sorting_asc sorting_desc').addClass('sorting');
            if (this.sortState.column !== null && i === this.sortState.column) {
                $th.removeClass('sorting').addClass(
                    this.sortState.direction === 'asc' ? 'sorting_asc' : 'sorting_desc'
                );
            }
        });
    }

    _sortTableBody() {
        if (this.sortState.column === null) return;
        const $tbody = $(`#${this.config.tbodyId}`);
        const $rows = $tbody.find('tr').not(':has(td[colspan])').toArray();
        if (!$rows.length) return;
        const { column: col, direction: dir } = this.sortState;
        $rows.sort((a, b) => {
            const $aTd = $(a).find('td').eq(col);
            const $bTd = $(b).find('td').eq(col);
            
            // Get raw text and check if it's a number, date, or text
            let aText = $aTd.text().trim();
            let bText = $bTd.text().trim();
            
            // Check if it's a number (remove commas and formatting)
            const aNum = parseFloat(aText.replace(/,/g, ''));
            const bNum = parseFloat(bText.replace(/,/g, ''));
            
            if (!isNaN(aNum) && !isNaN(bNum)) {
                // Both are numbers - compare as numbers
                return dir === 'asc' ? aNum - bNum : bNum - aNum;
            }
            
            // Check if it's a date (try to parse it)
            const aDate = new Date(aText);
            const bDate = new Date(bText);
            
            if (!isNaN(aDate.getTime()) && !isNaN(bDate.getTime())) {
                // Both are dates - compare as dates
                return dir === 'asc' ? aDate - bDate : bDate - aDate;
            }
            
            // Treat as text
            aText = aText.toLowerCase();
            bText = bText.toLowerCase();
            if (aText < bText) return dir === 'asc' ? -1 : 1;
            if (aText > bText) return dir === 'asc' ? 1 : -1;
            return 0;
        });
        $tbody.append($rows);
    }

    // ─── DataTable (export / print only) ─────────────────────
    _initDataTable() {
        const cfg = this.config;
        this.dataTable = $(`#${cfg.tableId}`).DataTable({
            paging: false, searching: false, info: false,
            ordering: true, serverSide: false, destroy: true,
            order: [],
            columnDefs: [{ targets: '_all', orderable: false }],
            dom: 'Bfrtip',
            buttons: [
                {
                    extend: 'excel', text: '<i class="fas fa-file-excel me-2"></i>Excel',
                    className: 'dropdown-item', title: cfg.reportTitle,
                    filename: () => `${cfg.exportFilename}_${new Date().toISOString().split('T')[0]}`,
                    exportOptions: { columns: ':not(:last-child)' }
                },
                {
                    extend: 'csvHtml5', text: '<i class="fas fa-file-csv me-2"></i>CSV',
                    className: 'dropdown-item', title: cfg.reportTitle, bom: true,
                    filename: () => `${cfg.exportFilename}_${new Date().toISOString().split('T')[0]}`,
                    exportOptions: { columns: ':not(:last-child)' }
                },
                {
                    extend: 'print', text: '<i class="fas fa-print me-2"></i>Print',
                    className: 'dropdown-item', title: cfg.reportTitle,
                    exportOptions: { columns: ':not(:last-child)' },
                    customize: (win) => {
                        const $b = $(win.document.body);
                        $b.css({
                            'font-size': '12pt', background: '#fff',
                            '-webkit-print-color-adjust': 'exact', 'print-color-adjust': 'exact'
                        });
                        const $t = $b.find('table');
                        $t.css({ 'font-size': 'inherit', width: '100%', 'border-collapse': 'collapse' });
                        $t.find('th,td').css({ border: '1px solid #dee2e6', padding: '8px 10px', 'vertical-align': 'middle' });
                        $t.find('thead th').css({ 'background-color': '#4a148c', color: '#fff', 'border-color': '#3a106d' });
                        $t.find('tbody tr:nth-child(even) td').css('background-color', '#faf8ff');
                        $b.prepend(`<div style="text-align:right;margin-bottom:20px;font-size:10pt;color:#666;">
                                        Printed on: ${new Date().toLocaleDateString()}</div>`);
                    }
                }
            ],
            initComplete: function () {
                const api = this.api();
                const $menu = $(cfg.exportMenuId);
                $menu.empty()
                    .append(`<li><button type="button" class="dropdown-item" id="gp-print-btn">
                                <i class="fa-solid fa-print me-2"></i>${cfg.printLabel}</button></li>`)
                    .append('<li><hr class="dropdown-divider"></li>')
                    .append(`<li><button type="button" class="dropdown-item" id="gp-excel-btn">
                                <i class="fa-solid fa-file-excel me-2"></i>Excel</button></li>`)
                    .append(`<li><button type="button" class="dropdown-item" id="gp-csv-btn">
                                <i class="fa-solid fa-file-csv me-2"></i>CSV</button></li>`);

                $('#gp-print-btn').off('click').on('click', () => api.button(2).trigger());
                $('#gp-excel-btn').off('click').on('click', () => api.button(0).trigger());
                $('#gp-csv-btn').off('click').on('click', () => api.button(1).trigger());
                $('.dt-buttons').hide();
            }
        });
        this._applySortClasses();
    }

    // ─── Data loading ─────────────────────────────────────────
    _loadData(state) {
        $(this.config.loadingId).show();

        const extraParams =
            typeof this.config.extraQueryParams === 'function'
                ? (this.config.extraQueryParams() || {})
                : (this.config.extraQueryParams || {});

        $.ajax({
            url: `${this.config.apiBase}/search`, type: 'GET',
            data: {
                pageNumber: state.pageNumber,
                pageSize: state.pageSize,
                searchTerm: state.searchTerm,
                ...extraParams
            },
            success: (response) => {
                let actualData = {}, items = [];

                if (response?.success && response.data) {
                    actualData = response.data;
                    items = response.data.items || response.data.Items || [];
                } else if (Array.isArray(response)) {
                    items = response;
                    actualData = {
                        items, totalRecords: response.length,
                        pageNumber: state.pageNumber, pageSize: state.pageSize,
                        totalPages: Math.ceil(response.length / state.pageSize)
                    };
                }

                if (response?.success) {
                    const pn = actualData.pageNumber || actualData.PageNumber || state.pageNumber;
                    const ps = actualData.pageSize || actualData.PageSize || state.pageSize;
                    const startIndex = (pn - 1) * ps;

                    this._renderTable(items, startIndex);
                    this._renderPagination(actualData);
                    this._updateCounters(actualData);
                    this._applySortClasses();
                    this._sortTableBody();
                } else {
                    this._renderTable([]);
                    alert.Error2?.(response?.message);
                }
            },
            error: (xhr, status, err) => {
                console.error('Load error:', err);
                toastr?.error('Failed to load data. Please try again.');
            },
            complete: () => $(this.config.loadingId).hide()
        });
    }

    // ─── Render ───────────────────────────────────────────────
    _renderTable(items, startIndex = 0) {
        const $tbody = $(`#${this.config.tbodyId}`);
        $tbody.empty();

        if (!items?.length) {

            // لو في بحث → متعرضش الزرار
            const isSearching = this.config.isSearchingFn
                ? this.config.isSearchingFn()
                : (() => {
                    const $searchInput = $(this.config.searchInputId);
                    const rawSearchTerm = $searchInput.length ? $searchInput.val() : '';
                    return (rawSearchTerm || '').toString().trim() !== '';
                })();

            $tbody.append(`
    <tr>
        <td colspan="100" class="text-center py-3">
            <div class="d-flex flex-column align-items-center">
                <i class="${isSearching ? 'fas fa-search' : this.config.noDataIcon} text-muted" style="font-size: 5rem; opacity: 0.6; padding: 10px"></i>
                <h5 class="text-muted">${this.config.noDataMessage}</h5>
                ${isSearching
                    ? `<p class="text-muted mb-0" style="font-size: 0.875rem; opacity: 0.7;">${this.config.noDataSubtext}</p>`
                    : (this.config.noDataAction
                        ? `<button type="button" class="btn btn-primary btn-sm mt-3 gp-nodata-action">
                       <i class="${this.config.noDataAction.icon || 'fas fa-plus'} me-1"></i>
                       ${this.config.noDataAction.label || 'Add New'}
                      </button>`
                     : '') }

            </div>
        </td>
    </tr>`);
            return;
        }

        items.forEach((item, index) => {
            $tbody.append(this.config.renderRow(item, index, startIndex + index + 1));
        });
    }

    _updateCounters(data) {
        const pn = data.pageNumber || data.PageNumber || 1;
        const ps = data.pageSize || data.PageSize || 10;
        const tot = data.totalRecords || data.TotalRecords || 0;
        $(this.config.startItemId).text(tot === 0 ? 0 : (pn - 1) * ps + 1);
        $(this.config.endItemId).text(Math.min(pn * ps, tot));
        $(this.config.totalRecordsId).text(tot);
        $(this.config.pageSizeId).val(ps);
    }

    _renderPagination(data) {
        const $list = $(this.config.paginationId);
        const pn = data.pageNumber || data.PageNumber || 1;
        const totalPages = data.totalPages || data.TotalPages || 0;
        $list.empty();
        if (totalPages <= 1) return;

        const prevDis = pn <= 1 ? 'disabled' : '';
        $list.append(`<li class="page-item prev ${prevDis}">
            <a class="page-link" href="javascript:void(0);" data-page="${pn - 1}"
               ${prevDis ? 'tabindex="-1" aria-disabled="true"' : ''}>
                <i class="icon-base ri ri-skip-back-mini-line scaleX-n1-rtl icon-22px"></i>
            </a></li>`);

        const max = 5;
        let sp = Math.max(1, pn - Math.floor(max / 2));
        let ep = Math.min(totalPages, sp + max - 1);
        if (ep - sp + 1 < max) sp = Math.max(1, ep - max + 1);

        if (sp > 1) {
            $list.append(`<li class="page-item"><a class="page-link" href="javascript:void(0);" data-page="1">1</a></li>`);
            if (sp > 2) $list.append(`<li class="page-item disabled"><a class="page-link">...</a></li>`);
        }

        for (let i = sp; i <= ep; i++) {
            $list.append(`<li class="page-item ${i === pn ? 'active' : ''}">
                <a class="page-link" href="javascript:void(0);" data-page="${i}">${i}</a></li>`);
        }

        if (ep < totalPages) {
            if (ep < totalPages - 1) $list.append(`<li class="page-item disabled"><a class="page-link">...</a></li>`);
            $list.append(`<li class="page-item"><a class="page-link" href="javascript:void(0);" data-page="${totalPages}">${totalPages}</a></li>`);
        }

        const nextDis = pn >= totalPages ? 'disabled' : '';
        $list.append(`<li class="page-item next ${nextDis}">
            <a class="page-link" href="javascript:void(0);" data-page="${pn + 1}"
               ${nextDis ? 'tabindex="-1" aria-disabled="true"' : ''}>
                <i class="icon-base ri ri-skip-forward-mini-line scaleX-n1-rtl icon-22px"></i>
            </a></li>`);
    }

    // ─── Utility ──────────────────────────────────────────────
    _parseError(xhr, fallback) {
        try { return JSON.parse(xhr.responseText)?.message || fallback; }
        catch { return fallback; }
    }
}