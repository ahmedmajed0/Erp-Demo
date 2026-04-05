// ============================================================
// ⚙️ Config
// ============================================================
const PRODUCT_SEARCH_MIN_CHARS = 2;
const PRODUCT_PAGE_SIZE = 10;

// ============================================================
// 🔧 Product Select2 Helper
// ============================================================
function buildProductSelect2Options($select) {
    const placeholderText = $select.data('placeholder') || '';

    const cfg = (window.purchaseInvoiceConfig && window.purchaseInvoiceConfig.resources)
        ? window.purchaseInvoiceConfig.resources
        : {};

    return {
        width: '100%',
        allowClear: true,
        placeholder: placeholderText,
        minimumInputLength: 0,
        language: {
            searching: function () { return cfg.searching || 'جاري البحث...'; },
            noResults: function () { return cfg.noResults || 'لا توجد نتائج'; },
            loadingMore: function () { return cfg.loadingMore || 'جاري تحميل المزيد...'; }
        },
        ajax: {
            url: '/api/Products/search',
            dataType: 'json',
            delay: 300,
            data: function (params) {
                return {
                    ProductName: params.term || '',
                    PageNumber: params.page || 1,
                    PageSize: PRODUCT_PAGE_SIZE
                };
            },
            processResults: function (response, params) {
                params.page = params.page || 1;
                if (!response.success || !response.data) {
                    return { results: [], pagination: { more: false } };
                }
                return {
                    results: response.data.items.map(p => ({
                        id: p.productId,
                        text: p.productName,
                        unitId: p.unitId,
                        unitTitle: p.unit,
                        purchasePrice: p.purchasePrice
                    })),
                    pagination: { more: response.data.hasNexPage }
                };
            },
            transport: function (params, success, failure) {
                const term = params.data.ProductName;
                const page = params.data.PageNumber;

                // First page without search → fetch once and cache on the element
                if (page === 1 && !term) {
                    if ($select.data('first-page-cache')) {
                        return success($select.data('first-page-cache'));
                    }

                    // If prefetch is available, use it and store it on the element
                    if (window._productFirstPageCache) {
                        $select.data('first-page-cache', window._productFirstPageCache);
                        return success(window._productFirstPageCache);
                    }
                    // If not yet loaded → make a call and cache it
                    return $.ajax(params)
                        .then(function (res) {
                            $select.data('first-page-cache', res);
                            success(res);
                        })
                        .fail(failure);
                }

                // Search term below minimum length → skip call
                if (term && term.length < PRODUCT_SEARCH_MIN_CHARS) {
                    return;
                }

                // Anything else → real API call
                $.ajax(params).then(success).fail(failure);
            }
        }
    };
}

class PurchaseInvoiceForm {
    constructor(config) {
        this.initialItemCount = config.initialItemCount || 0;
        this.itemIndex = this.initialItemCount;
        this.init();
    }

    init() {
        this.setupEventListeners();
        this.initExistingRows();
        this.ensureDefaultRow();
        this.updateTotals();
        this.initSupplierInfo();
        this.updateDeleteButtonVisibility();
        this.updateAddButtonVisibility();
    }

    // ─── Bind all events ────────────────────────────────────────────────────────
    setupEventListeners() {
        const self = this;

        $('#addPiItemBtn').on('click', function () {
            if (!self.canAddNewRow()) return;
            self.addItemRow();
        });

        $(document).on('click', '.remove-item-btn', function () {
            self.removeItemRow($(this));
        });

        $(document).on('input change', '.quantity, .unit-price, .discount-rate, .tax-rate', function () {
            const row = $(this).closest('.erp-item-row');
            self.updateLine(row);
            self.updateTotals();
        });

        $(document).on('change', '.product-select', function () {

            const $select = $(this);
            const $row = $select.closest('.erp-item-row');
            const selectedId = $select.val();

            if (!selectedId) {
                self.clearProductMeta($row);
                self.updateLine($row);
                self.updateTotals();
                return;
            }

            // Check for duplicate
            let isDuplicate = false;
            $('#piItemsContainer .product-select').each(function () {
                if ($(this).is($select)) return; // Skip the same select, not the same row
                const otherId = $(this).val();
                if (otherId && otherId === selectedId) {
                    isDuplicate = true;
                    return false;
                }
            });



            if (isDuplicate) {
                const cfg = (window.purchaseInvoiceConfig && window.purchaseInvoiceConfig.resources)
                    ? window.purchaseInvoiceConfig.resources : {};

                const msg = cfg.duplicateProduct || 'هذا المنتج مضاف بالفعل';

                if (typeof alert !== 'undefined' && typeof alert.Warning === 'function') {
                    alert.Warning(msg);
                }

                setTimeout(function () {
                    $select.val(null).trigger('change');
                }, 0);
                return;
            }

            self.applyProductMeta($row);
            self.applyUnitPriceFromProduct($row);
            self.updateLine($row);
            self.updateTotals();
        });

        $(document).on('change', '[name="PurchaseInvoice.SupplierId"]', function () {
            const id = $(this).val();
            self.renderSupplierInfoById(id);
        });

        $(document).on('change', '.erp-item-row .tax-select', function () {
            const $row = $(this).closest('.erp-item-row');
            self.applyTaxRateFromSelect($row);
            self.updateLine($row);
            self.updateTotals();
        });

        $(document).on('change', '.erp-item-row .is-tax-included', function () {
            const $row = $(this).closest('.erp-item-row');
            self.updateLine($row);
            self.updateTotals();
        });

        $(document).on('change', '.erp-item-row .discount-type', function () {
            const $row = $(this).closest('.erp-item-row');
            self.updateLine($row);
            self.updateTotals();
        });

        $(document).on('change', '[name="PurchaseInvoice.PaymentTermId"]', function () {
            self.updateDueDateFromPaymentTerm();
        });

        $(document).on('change', '[name="PurchaseInvoice.IssueDate"]', function () {
            self.updateDueDateFromPaymentTerm();
        });
    }

    // ─── Payment term due date ───────────────────────────────────────────────────
    updateDueDateFromPaymentTerm() {
        const $paymentTerm = $('[name="PurchaseInvoice.PaymentTermId"]');
        const $issueDate = $('[name="PurchaseInvoice.IssueDate"]');
        const $dueDate = $('[name="PurchaseInvoice.DueDate"]');

        if ($paymentTerm.length === 0 || $issueDate.length === 0 || $dueDate.length === 0) return;

        const ptVal = $paymentTerm.val();
        if (!ptVal) return;

        const issueVal = $issueDate.val();
        if (!issueVal) return;

        const dueAfterDaysAttr = $paymentTerm.find('option:selected').data('due-after-days');
        const dueAfterDays = parseInt(dueAfterDaysAttr, 10);
        if (isNaN(dueAfterDays)) return;

        const base = new Date(issueVal);
        if (isNaN(base.getTime())) return;
        base.setDate(base.getDate() + dueAfterDays);
        const yyyy = base.getFullYear();
        const mm = String(base.getMonth() + 1).padStart(2, '0');
        const dd = String(base.getDate()).padStart(2, '0');
        $dueDate.val(`${yyyy}-${mm}-${dd}`).trigger('change');
    }

    // ─── Can add new row ─────────────────────────────────────────────────────────
    canAddNewRow() {
        const $rows = $('#piItemsContainer .erp-item-row');
        if ($rows.length === 0) return true;

        const $lastRow = $rows.last();

        if (window.PurchaseInvoiceItemValidation && typeof window.PurchaseInvoiceItemValidation.validateRow === 'function') {
            const ok = window.PurchaseInvoiceItemValidation.validateRow($lastRow, true);
            if (!ok && typeof alert !== 'undefined' && typeof alert.Warning === 'function') {
                alert.Warning('Please complete the current item before adding a new one');
            }
            return ok;
        }

        const productId = $lastRow.find('select[name$=".ProductId"]').val();
        const qty = this.parseNum($lastRow.find('.quantity').val());
        const price = this.parseNum($lastRow.find('.unit-price').val());
        const hasProduct = !!productId && String(productId) !== '00000000-0000-0000-0000-000000000000';
        const ok = hasProduct && qty > 0 && price > 0;

        if (!ok) {
            if (typeof alert !== 'undefined' && typeof alert.Warning === 'function') {
                alert.Warning('Please add at least one item with a product selected');
            } else {
                alert('Please complete the current item before adding a new one');
            }
        }

        return ok;
    }

    // ─── Supplier info ───────────────────────────────────────────────────────────
    initSupplierInfo() {
        const selected = $('[name="PurchaseInvoice.SupplierId"]').val();
        this.renderSupplierInfoById(selected);
    }

    renderSupplierInfoById(id) {
        const $container = $('#supplierInfo');
        if (!id) {
            this.clearSupplierText();
            $container.show();
            return;
        }
        $.ajax({
            url: '/api/Suppliers/' + id,
            type: 'GET',
            success: function (res) {
                if (res && res.success && res.data) {
                    const s = res.data;
                    $('#supNameText').text(s.name || s.Name || '');
                    $('#supBusinessNameText').text(s.businessName || s.BusinessName || '');
                    $('#supReferenceText').text(s.referenceCode || s.ReferenceCode || '');
                    $('#supPhoneText').text(s.phone || s.Phone || '');
                    $('#supEmailText').text(s.email || s.Email || '');
                    $('#supVATText').text(s.vatNumber || s.VATNumber || '');
                    $('#supWebsiteText').text(s.websiteURL || s.WebsiteURL || '');
                    $container.show();
                } else {
                    $('#supNameText, #supBusinessNameText, #supReferenceText, #supPhoneText, #supEmailText, #supVATText, #supWebsiteText').text('');
                    $container.show();
                }
            },
            error: function () {
                $('#supNameText, #supBusinessNameText, #supReferenceText, #supPhoneText, #supEmailText, #supVATText, #supWebsiteText').text('');
                $container.show();
            }
        });
    }

    clearSupplierText() {
        $('#supNameText, #supBusinessNameText, #supReferenceText, #supPhoneText, #supEmailText, #supVATText, #supWebsiteText').text('');
    }

    // ─── Init existing rows (edit mode) ─────────────────────────────────────────
    initExistingRows() {
        const self = this;
        $('#piItemsContainer .erp-item-row').each(function () {
            const $row = $(this);
            self.populateProductSelect($row.find('.product-select')); // ← First
            self.applyTaxRateFromSelect($row);
            self.updateLine($row);
            self.initRowPickers($row); // ← Always seconed
        });

        self.updateDeleteButtonVisibility();
    }

    initRowPickers($row) {
        $row.find('.tax-picker').each(function () {
            const width = $(this).data('width') || '80px';
            $(this).selectpicker({
                container: 'body',
                style: 'btn-default btn-sm',
                width: width
            });
        });
    }

    // ─── Add new row ─────────────────────────────────────────────────────────────
    addItemRow() {
        const template = $('#piItemTemplate').clone();
        template.attr('id', '').show();
        template.attr('data-index', this.itemIndex);

        template.find('.select2-container').remove();
        template.find('select.product-select')
            .removeClass('select2-hidden-accessible')
            .removeAttr('data-select2-id')
            .removeAttr('tabindex')
            .removeAttr('aria-hidden');

        template.find('input, select').each((idx, el) => {
            const $el = $(el);
            const name = $el.attr('name');
            if (name) $el.attr('name', name.replace(/INDEX/g, this.itemIndex));
            const dataIndex = $el.attr('data-index');
            if (dataIndex === 'INDEX') $el.attr('data-index', this.itemIndex);
        });

        $('#piItemsContainer').append(template);
        this.itemIndex++;

        const $select = template.find('.product-select');
        this.populateProductSelect($select);

        this.applyTaxRateFromSelect(template);
        this.updateLine(template);
        this.updateTotals();
        this.initRowPickers(template);
        this.updateDeleteButtonVisibility();
        this.updateAddButtonVisibility();
    }

    // ─── Remove row ──────────────────────────────────────────────────────────────
    removeItemRow($btn) {
        const $rows = $('#piItemsContainer .erp-item-row');
        if ($rows.length <= 1) {
            this.updateDeleteButtonVisibility();
            return;
        }

        const self = this;
        const res = (window.purchaseInvoiceConfig && window.purchaseInvoiceConfig.resources) ? window.purchaseInvoiceConfig.resources : {};

        alert.GenericConfirmation({
            title: res.deleteConfirmationTitle,
            text: res.deleteConfirmationMessage,
            icon: 'warning',
            confirmButtonColor: '#d33',
            confirmButtonText: res.confirmDeleteButton,
            cancelButtonText: res.cancelButton
        }, function () {
            $btn.closest('.erp-item-row').remove();
            self.reindexRows();
            self.updateTotals();
            self.updateDeleteButtonVisibility();
            self.updateAddButtonVisibility();
        });
    }

    // ─── Reindex rows after remove ───────────────────────────────────────────────
    reindexRows() {
        $('#piItemsContainer .erp-item-row').each((i, row) => {
            const $row = $(row);
            $row.attr('data-index', i);
            $row.find('input, select').each(function () {
                const $el = $(this);
                const name = $el.attr('name');
                if (name && name.includes('PurchaseInvoice.Items[')) {
                    const newName = name.replace(/PurchaseInvoice\.Items\[\d+\]/, 'PurchaseInvoice.Items[' + i + ']');
                    $el.attr('name', newName);
                }
                const dataIndex = $el.attr('data-index');
                if (dataIndex && !isNaN(dataIndex)) $el.attr('data-index', i);
            });
        });
        this.itemIndex = $('#piItemsContainer .erp-item-row').length;
        this.syncItemsIndexInputs();
    }

    syncItemsIndexInputs() {
        const $form = $('#purchaseInvoiceForm');
        if ($form.length === 0) return;

        $form.find('input[name="PurchaseInvoice.Items.index"]').remove();

        $('#piItemsContainer .erp-item-row').each((i) => {
            $('<input>', {
                type: 'hidden',
                name: 'PurchaseInvoice.Items.index',
                value: i
            }).appendTo($form);
        });
    }

    // ─── Populate product select with AJAX Select2 ───────────────────────────────
    populateProductSelect($select) {
        const currentValue = $select.data('selected-product-id') || $select.val();

        // Destroy if already initialized
        if ($select.hasClass('select2-hidden-accessible')) {
            $select.select2('destroy');
        }

        $select.empty().append($('<option>', { value: '', text: $select.data('placeholder') || '' }));

        // Use prefetch cache if available
        if (window._productFirstPageCache) {
            $select.data('first-page-cache', window._productFirstPageCache);
        }

        // Init Select2 with AJAX
        $select.select2(buildProductSelect2Options($select));

        // Restore selected value in edit mode
        if (currentValue && String(currentValue) !== '00000000-0000-0000-0000-000000000000') {

            // Look in existingItems config first → no extra API call needed
            const existingItems = (window.purchaseInvoiceConfig && window.purchaseInvoiceConfig.existingItems)
                ? window.purchaseInvoiceConfig.existingItems
                : [];

            const found = existingItems.find(p => String(p.productId) === String(currentValue));

            if (found) {
                // Found in config → restore directly without API call
                const option = new Option(found.productName, found.productId, true, true);
                $(option).data('unit-id', found.unitId);
                $(option).data('unit-title', found.unitOfMeasure);
                $(option).data('purchase-price', found.purchasePrice);
                $select.append(option).trigger('change');

                const $row = $select.closest('.erp-item-row');
                if ($row.length) {
                    $row.find('.uom-suffix').text(found.unitOfMeasure || '');
                    $row.find('.unit-of-measure').val(found.unitOfMeasure || '');
                    $row.find('.unit-id').val(found.unitId || '');
                }
            } else {
                // Not found in config → fallback API call
                $.get('/api/Products/search', { ProductName: '', PageNumber: 1, PageSize: 100 }, function (res) {
                    if (!res.success || !res.data) return;

                    const p = res.data.items.find(p => String(p.productId) === String(currentValue));
                    if (!p) return;

                    const option = new Option(p.productName, p.productId, true, true);
                    $(option).data('unit-id', p.unitId);
                    $(option).data('unit-title', p.unit);
                    $(option).data('purchase-price', p.purchasePrice);
                    $select.append(option).trigger('change');

                    const $row = $select.closest('.erp-item-row');
                    if ($row.length) {
                        $row.find('.uom-suffix').text(p.unit || '');
                        $row.find('.unit-of-measure').val(p.unit || '');
                        $row.find('.unit-id').val(p.unitId || '');
                    }
                });
            }
        }

        $select.removeData('selected-product-id');
    }

    // ─── Apply product meta to row ───────────────────────────────────────────────
    applyProductMeta($row) {
        const $select = $row.find('.product-select');
        const data = $select.select2('data');

        if (!data || !data[0] || !data[0].id) return;

        const item = data[0];
        $row.find('.uom-suffix').text(item.unitTitle || '');
        $row.find('.unit-of-measure').val(item.unitTitle || '');
        $row.find('.unit-id').val(item.unitId || '');
    }

    clearProductMeta($row) {
        $row.find('.uom-suffix').text('');
        $row.find('.unit-of-measure').val('');
        $row.find('.unit-id').val('');
    }

    // ─── Apply unit price from selected product ──────────────────────────────────
    applyUnitPriceFromProduct($row) {
        const $select = $row.find('.product-select');
        const data = $select.select2('data');

        if (!data || !data[0] || !data[0].id) return;

        const purchasePrice = data[0].purchasePrice;
        if (typeof purchasePrice !== 'undefined') {
            $row.find('.unit-price').val(purchasePrice);
        }
    }

    // ─── Tax ─────────────────────────────────────────────────────────────────────
    applyTaxRateFromSelect($row) {
        const $taxSelect = $row.find('.tax-select');
        const rate = parseFloat($taxSelect.find('option:selected').data('rate'));
        const r = isNaN(rate) ? 0 : rate;
        $row.find('.tax-rate').val(r);
    }

    // ─── Helpers ─────────────────────────────────────────────────────────────────
    parseNum(v) {
        const n = parseFloat(v);
        return isNaN(n) ? 0 : n;
    }

    // ─── Line calculation ────────────────────────────────────────────────────────
    updateLine($row) {
        const qty = this.parseNum($row.find('.quantity').val());
        const price = this.parseNum($row.find('.unit-price').val());
        const discountInput = this.parseNum($row.find('.discount-rate').val());
        const discountType = String($row.find('.discount-type').val() || '1');
        const taxRate = this.parseNum($row.find('.tax-rate').val());
        const isIncluded = $row.find('.is-tax-included').is(':checked');

        const subTotal = qty * price;
        const discountAmount = (discountType === '2')
            ? Math.min(subTotal, discountInput)
            : subTotal * (discountInput / 100);
        const grossAfterDiscount = Math.max(0, subTotal - discountAmount);

        let taxAmount, total, beforeTax;
        if (isIncluded && taxRate > 0) {
            taxAmount = grossAfterDiscount * (taxRate / (100 + taxRate));
            beforeTax = grossAfterDiscount - taxAmount;
            total = grossAfterDiscount;
        } else {
            taxAmount = grossAfterDiscount * (taxRate / 100);
            beforeTax = grossAfterDiscount;
            total = grossAfterDiscount + taxAmount;
        }

        $row.find('.line-before-tax').val((beforeTax || 0).toFixed(2));
        $row.find('.line-subtotal').val(subTotal.toFixed(2));
        $row.find('.line-discount').val(discountAmount.toFixed(2));
        $row.find('.line-tax').val(taxAmount.toFixed(2));
        $row.find('.line-total').val(total.toFixed(2));
        $row.find('.tax-amount-display').text(taxAmount.toFixed(2));
    }

    // ─── Totals ──────────────────────────────────────────────────────────────────
    updateTotals() {
        let subTotal = 0, totalDiscount = 0, totalTax = 0, netTotal = 0;

        $('#piItemsContainer .erp-item-row').each((i, row) => {
            const $row = $(row);
            subTotal += this.parseNum($row.find('.line-subtotal').val());
            totalDiscount += this.parseNum($row.find('.line-discount').val());
            totalTax += this.parseNum($row.find('.line-tax').val());
            netTotal += this.parseNum($row.find('.line-total').val());
        });

        const subTxt = subTotal.toFixed(2);
        const disTxt = totalDiscount.toFixed(2);
        const taxTxt = totalTax.toFixed(2);
        const netTxt = netTotal.toFixed(2);

        $('#piSubTotal').val(subTxt);
        $('#piTotalDiscount').val(disTxt);
        $('#piTotalTax').val(taxTxt);
        $('#piNetTotal').val(netTxt);

        $('#piSubTotalText').text(subTxt);
        $('#piTotalDiscountText').text(disTxt);
        $('#piTotalTaxText').text(taxTxt);
        $('#piNetTotalText').text(netTxt);
    }

    // ─── UI visibility ───────────────────────────────────────────────────────────
    updateDeleteButtonVisibility() {
        const $rows = $('#piItemsContainer .erp-item-row');
        $rows.toggleClass('hide-delete', $rows.length <= 1);
        const canDelete = $rows.length > 1;
        $('#piItemsContainer .remove-item-btn').toggle(canDelete);
    }

    updateAddButtonVisibility() {
        // No longer limited by products array size — always show add button
        $('#addPiItemBtn').show();
    }

    ensureDefaultRow() {
        const $rows = $('#piItemsContainer .erp-item-row');
        if ($rows.length === 0) {
            this.addItemRow();
        }
    }
}

// ─── Default Tax ─────────────────────────────────────────────────────────────────
(function () {
    const $doc = $(document);

    function getDefaultTaxId() {
        return $('#defaultTax').val();
    }

    function setRowTax($row, taxId) {
        if (!taxId) return;
        const $select = $row.find('select.tax-select');
        if ($select.length === 0) return;

        const current = $select.val();
        if (!current) {
            $select.val(taxId);
            if ($select.data('selectpicker')) {
                $select.selectpicker('val', taxId);
            }
            $select.trigger('change');
        }
    }

    function applyDefaultToExisting() {
        const defId = getDefaultTaxId();
        if (!defId) return;
        $('#piItemsContainer .erp-item-row').each(function () {
            setRowTax($(this), defId);
        });
    }

    function applyDefaultToTemplate() {
        const defId = getDefaultTaxId();
        if (!defId) return;
        const $tmpl = $('#piItemTemplate');
        const $sel = $tmpl.find('select.tax-select');
        if ($sel.length) {
            $sel.val(defId);
            const rate = parseFloat($sel.find('option:selected').data('rate'));
            $tmpl.find('.tax-rate').val(isNaN(rate) ? 0 : rate);
        }
    }

    $doc.on('change', '#defaultTax', function () {
        applyDefaultToExisting();
        applyDefaultToTemplate();
    });

    const container = document.getElementById('piItemsContainer');
    if (container) {
        const observer = new MutationObserver(function (mutations) {
            const defId = getDefaultTaxId();
            if (!defId) return;
            mutations.forEach(m => {
                m.addedNodes.forEach(node => {
                    const $node = $(node);
                    if ($node.hasClass('erp-item-row')) {
                        setRowTax($node, defId);
                    } else {
                        const $rows = $node.find ? $node.find('.erp-item-row') : $();
                        $rows.each(function () { setRowTax($(this), defId); });
                    }
                });
            });
        });
        observer.observe(container, { childList: true, subtree: true });
    }

    $(function () {
        applyDefaultToExisting();
        applyDefaultToTemplate();
    });
})();

// ─── Dropzone (attachments) ──────────────────────────────────────────────────────
(function () {
    if (typeof Dropzone === 'undefined') return;
    Dropzone.autoDiscover = false;

    const previewTemplate = `<div class="dz-preview dz-file-preview">
<div class="dz-details">
  <div class="dz-thumbnail">
    <img data-dz-thumbnail>
    <span class="dz-nopreview">No preview</span>
    <div class="dz-success-mark"></div>
    <div class="dz-error-mark"></div>
    <div class="dz-error-message"><span data-dz-errormessage></span></div>
    <div class="progress">
      <div class="progress-bar progress-bar-primary" role="progressbar" aria-valuemin="0" aria-valuemax="100" data-dz-uploadprogress></div>
    </div>
  </div>
  <div class="dz-filename" data-dz-name></div>
  <div class="dz-size" data-dz-size></div>
</div>
</div>`;

    function isImageFileName(name) {
        const n = (name || '').toLowerCase();
        return n.endsWith('.png') || n.endsWith('.jpg') || n.endsWith('.jpeg') || n.endsWith('.gif') || n.endsWith('.webp');
    }

    const el = document.querySelector('#dropzone-multi');
    if (!el || el.dropzone) return;

    const dz = new Dropzone(el, {
        url: el.getAttribute('action') || el.getAttribute('data-url') || '/upload',
        previewTemplate: previewTemplate,
        parallelUploads: 1,
        maxFilesize: 5,
        maxFiles: 6,
        autoProcessQueue: false,
        addRemoveLinks: true,
        acceptedFiles: '.pdf,.jpg,.jpeg,.png,.doc,.docx,.xls,.xlsx',
        dictMaxFilesExceeded: 'You can upload up to 6 files only',
        dictFileTooBig: 'File is too big ({{filesize}}MB). Max allowed size: {{maxFilesize}}MB.'
    });

    const hiddenFilesInput = document.getElementById('piAttachmentsInput');

    function syncFilesInput() {
        if (!hiddenFilesInput) return;
        const dt = new DataTransfer();
        dz.files
            .filter(f => f && f.accepted && (f instanceof Blob) && typeof f.name === 'string')
            .forEach(f => dt.items.add(f));
        hiddenFilesInput.files = dt.files;
    }

    dz.on('addedfile', function () { syncFilesInput(); });
    dz.on('removedfile', function () { syncFilesInput(); });

    dz.on('addedfile', function (file) {
        if (!file || !file.previewElement) return;
        const bar = file.previewElement.querySelector('[data-dz-uploadprogress]');
        if (bar) bar.style.width = '100%';
        file.previewElement.classList.add('dz-success', 'dz-complete');
    });

    const form = document.getElementById('purchaseInvoiceForm');
    if (form) {
        form.addEventListener('submit', function () {
            syncFilesInput();
        });
    }

    dz.on('maxfilesexceeded', function (file) {
        this.removeFile(file);
        const msg = this.options.dictMaxFilesExceeded || 'You can upload up to 6 files only';
        if (typeof alert !== 'undefined' && typeof alert.Warning === 'function') {
            alert.Warning(msg);
        } else {
            window.alert(msg);
        }
    });

    dz.on('error', function (file, errorMessage) {
        const msg = (typeof errorMessage === 'string' && errorMessage) ? errorMessage : 'Upload failed';
        if (typeof alert !== 'undefined' && typeof alert.Error2 === 'function') {
            alert.Error2(msg);
        }
    });

    const existing = (window.purchaseInvoiceConfig && window.purchaseInvoiceConfig.attachments) ? window.purchaseInvoiceConfig.attachments : [];
    if (Array.isArray(existing)) {
        existing.forEach(function (a) {
            if (!a || !a.fileName) return;
            const mockFile = { name: a.fileName, size: 0, accepted: true, attachmentId: a.id };
            dz.emit('addedfile', mockFile);
            if (isImageFileName(a.fileName) && a.url) {
                dz.emit('thumbnail', mockFile, a.url);
            }
            dz.emit('complete', mockFile);
            dz.files.push(mockFile);
        });
    }

    function syncExistingAttachmentsIndexInputs() {
        const $form = $('#purchaseInvoiceForm');
        if ($form.length === 0) return;

        $form.find('input[name="PurchaseInvoice.Attachments.index"]').remove();

        $('.pi-existing-attachment').each(function (i) {
            const $wrap = $(this);
            $wrap.attr('data-index', i);
            $wrap.find('input').each(function () {
                const $inp = $(this);
                const name = $inp.attr('name');
                if (!name) return;
                const newName = name.replace(/PurchaseInvoice\.Attachments\[\d+\]/, 'PurchaseInvoice.Attachments[' + i + ']');
                $inp.attr('name', newName);
            });

            $('<input>', { type: 'hidden', name: 'PurchaseInvoice.Attachments.index', value: i }).appendTo($form);
        });
    }

    syncExistingAttachmentsIndexInputs();

    dz.on('removedfile', function (file) {
        if (file && file.attachmentId) {
            $('.pi-existing-attachment[data-attachment-id="' + file.attachmentId + '"]').remove();
            syncExistingAttachmentsIndexInputs();
        }
        syncFilesInput();
    });
})();

// ─── Tax included toggle ─────────────────────────────────────────────────────────
$(document).on('change', '.tax-select', function () {
    let row = $(this).closest('tr');
    if ($(this).val()) {
        row.find('.tax-included-wrapper').removeClass('d-none');
    } else {
        row.find('.tax-included-wrapper').addClass('d-none');
        row.find('.is-tax-included').prop('checked', false);
    }
});

// ─── Validation ──────────────────────────────────────────────────────────────────
(function () {
    'use strict';

    const resources = (window.purchaseInvoiceConfig && window.purchaseInvoiceConfig.resources)
        ? window.purchaseInvoiceConfig.resources
        : {};

    const ValidationHelper = {
        showError: function ($element, message) {
            $element.addClass('input-validation-error');
            let $span = $element.closest('td').find('.field-validation-error, .field-validation-valid');
            if ($span.length === 0) {
                $span = $('<span class="text-danger small d-block field-validation-error"></span>');
                $element.closest('td').append($span);
            }
            $span.removeClass('field-validation-valid')
                .addClass('field-validation-error')
                .text(message)
                .show();
        },

        clearError: function ($element) {
            $element.removeClass('input-validation-error');
            let $span = $element.closest('td').find('.field-validation-error');
            $span.removeClass('field-validation-error')
                .addClass('field-validation-valid')
                .text('')
                .hide();
        },

        isEmptyGuid: function (value) {
            if (!value) return true;
            const emptyGuid = '00000000-0000-0000-0000-000000000000';
            return String(value).toLowerCase() === emptyGuid.toLowerCase();
        }
    };

    const ItemValidation = {
        validateProduct: function ($row, force) {
            const $productSelect = $row.find('select[name$=".ProductId"]');
            const value = $productSelect.val();
            const isEmpty = (!value || ValidationHelper.isEmptyGuid(value));
            if (isEmpty) {
                if (force) {
                    ValidationHelper.showError($productSelect, resources.productRequired);
                    return false;
                }
                ValidationHelper.clearError($productSelect);
                return true;
            }
            ValidationHelper.clearError($productSelect);
            return true;
        },

        validateQuantity: function ($row, force) {
            const $quantityInput = $row.find('.quantity');
            const value = parseFloat($quantityInput.val());
            if (!$quantityInput.val() || isNaN(value)) {
                if (force) {
                    ValidationHelper.showError($quantityInput, resources.fieldRequired || 'Quantity is required');
                    return false;
                }
                ValidationHelper.clearError($quantityInput);
                return true;
            }
            if (value < 1 || value > 99999999999) {
                ValidationHelper.showError($quantityInput, resources.positiveRange || 'Quantity must be between 1 and 99999999999');
                return false;
            }
            ValidationHelper.clearError($quantityInput);
            return true;
        },

        validateUnitPrice: function ($row, force) {
            const $priceInput = $row.find('.unit-price');
            const value = parseFloat($priceInput.val());
            if (!$priceInput.val() || isNaN(value)) {
                if (force) {
                    ValidationHelper.showError($priceInput, resources.fieldRequired || 'Unit price is required');
                    return false;
                }
                ValidationHelper.clearError($priceInput);
                return true;
            }
            if (value < 1 || value > 99999999999) {
                ValidationHelper.showError($priceInput, resources.positiveRange || 'Unit price must be between 1 and 99999999999');
                return false;
            }
            ValidationHelper.clearError($priceInput);
            return true;
        },

        validateRow: function ($row, force) {
            let isValid = true;
            isValid = this.validateProduct($row, force) && isValid;
            isValid = this.validateQuantity($row, force) && isValid;
            isValid = this.validateUnitPrice($row, force) && isValid;
            return isValid;
        },

        validateAllRows: function () {
            let isValid = true;
            const $rows = $('#piItemsContainer .erp-item-row');
            let hasValidItem = false;

            $rows.each(function () {
                const $row = $(this);
                const productId = $row.find('select[name$=".ProductId"]').val();
                if (productId && productId !== '' && productId !== '00000000-0000-0000-0000-000000000000') {
                    hasValidItem = true;
                    if (!ItemValidation.validateRow($row, true)) {
                        isValid = false;
                    }
                }
            });

            if (!hasValidItem) {
                if (typeof alert !== 'undefined' && typeof alert.Warning === 'function') {
                    alert.Warning(resources.selectAtLeastOneProduct || 'Please add at least one item with a product selected');
                } else {
                    window.alert(resources.selectAtLeastOneProduct || 'Please add at least one item with a product selected');
                }
                return false;
            }

            return isValid;
        }
    };

    window.PurchaseInvoiceItemValidation = ItemValidation;

    $(document).on('blur', '#piItemsContainer select[name$=".ProductId"]', function () {
        ItemValidation.validateProduct($(this).closest('.erp-item-row'), false);
    });

    $(document).on('blur', '#piItemsContainer .quantity', function () {
        ItemValidation.validateQuantity($(this).closest('.erp-item-row'), false);
    });

    $(document).on('blur', '#piItemsContainer .unit-price', function () {
        ItemValidation.validateUnitPrice($(this).closest('.erp-item-row'), false);
    });

    $(document).on('change', '#piItemsContainer select[name$=".ProductId"]', function () {
        const $row = $(this).closest('.erp-item-row');
        const fieldName = $(this).attr('name');
        if (fieldName.includes('ProductId')) {
            ItemValidation.validateProduct($row, false);
        }
    });
})();

// ─── Bootstrap ───────────────────────────────────────────────────────────────────
$(function () {
    // Prefetch the first page of products in the background
    $.get('/api/Products/search', { PageNumber: 1, PageSize: PRODUCT_PAGE_SIZE }, function (res) {
        if (res.success && res.data) {
            window._productFirstPageCache = res;
        }
    });

    if (window.purchaseInvoiceConfig) {
        window.purchaseInvoiceForm = new PurchaseInvoiceForm(window.purchaseInvoiceConfig);
    }
});