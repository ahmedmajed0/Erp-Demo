class PurchaseInvoiceForm {
    constructor(config) {
        this.initialItemCount = config.initialItemCount || 0;
        this.products = (config && Array.isArray(config.products)) ? config.products : [];
        this.itemIndex = this.initialItemCount;
        this.init();
    }

    init() {
        this.setupEventListeners();
        this.refreshAllProductSelects();
        this.initExistingRows();
        this.ensureDefaultRow();
        this.updateTotals();
        this.initSupplierInfo();
        this.updateDeleteButtonVisibility();
        this.updateAddButtonVisibility();
    }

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
            const $row = $(this).closest('.erp-item-row');
            self.applyProductMeta($row);
            self.applyUnitPriceFromProduct($row);
            self.updateProductOptionsVisibility();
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

    canAddNewRow() {
        const totalProducts = this.products.length;
        const selectedCount = $('#piItemsContainer .erp-item-row').length;
        if (selectedCount >= totalProducts) return false;

        const $rows = $('#piItemsContainer .erp-item-row');
        if ($rows.length === 0) return true;

        const $lastRow = $rows.last();

        if (window.PurchaseInvoiceItemValidation && typeof window.PurchaseInvoiceItemValidation.validateRow === 'function') {
            const ok = window.PurchaseInvoiceItemValidation.validateRow($lastRow, true);
            if (!ok) {
                if (typeof toastr !== 'undefined') toastr.warning('Please complete the current item before adding a new one');
            }
            return ok;
        }

        const productId = $lastRow.find('select[name$=".ProductId"]').val();
        const qty = this.parseNum($lastRow.find('.quantity').val());
        const price = this.parseNum($lastRow.find('.unit-price').val());

        const hasProduct = !!productId && String(productId) !== '00000000-0000-0000-0000-000000000000';
        const ok = hasProduct && qty > 0 && price > 0;

        if (!ok) {
            if (typeof toastr !== 'undefined') {
                toastr.warning('Please complete the current item before adding a new one');
            } else {
                alert('Please complete the current item before adding a new one');
            }
        }

        return ok;
    }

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

    initExistingRows() {
        const self = this;
        $('#piItemsContainer .erp-item-row').each(function () {
            const $row = $(this);
            self.populateProductSelect($row.find('.product-select'));
            self.applyProductMeta($row);
            self.applyTaxRateFromSelect($row);
            self.updateLine($row);
            self.initRowPickers($row);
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
        this.applyProductMeta(template);

        this.applyTaxRateFromSelect(template);
        this.updateLine(template);
        this.updateTotals();
        this.initRowPickers(template);
        this.updateDeleteButtonVisibility();
        this.updateAddButtonVisibility();
    }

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

    populateProductSelect($select) {
        const placeholderText = $select.data('placeholder') || $select.find('option:first').text() || '';
        let currentValue = $select.data('selected-product-id') || $select.val();

        if ($select.hasClass('select2-hidden-accessible')) {
            currentValue = $select.select2('val') || currentValue || $select.val();
            $select.select2('destroy');
        }
        $select.empty();
        $select.append($('<option>', { value: '', text: placeholderText }));

        this.products.forEach(p => {
            const pid = p.ProductId || p.productId;
            const title = p.ProductTitle || p.productTitle || '';
            if (!pid) return;
            const $opt = $('<option>', { value: pid, text: title });
            const unitId = p.UnitId || p.unitId;
            const unitTitle = p.unitTitle || p.UnitTitle || p.unitTitle || p.Unit || p.unit || p.UnitNameAr || p.unitNameAr || p.UnitNameEn || p.unitNameEn || '';
            const purchasePrice = p.PurchasePrice != null ? p.PurchasePrice : p.purchasePrice;
            if (unitId) $opt.attr('data-unit-id', unitId);
            if (unitTitle) $opt.attr('data-unit-title', unitTitle);
            if (purchasePrice != null) $opt.attr('data-purchase-price', purchasePrice);
            $select.append($opt);
        });

        $select.select2({ width: '100%', allowClear: true, placeholder: placeholderText });

        if (currentValue) {
            $select.val(String(currentValue)).trigger('change');
        } else {
            $select.val('').trigger('change');
        }
        $select.removeData('selected-product-id');
        this.updateProductOptionsVisibility();
    }

    applyTaxRateFromSelect($row) {
        const $taxSelect = $row.find('.tax-select');
        const rate = parseFloat($taxSelect.find('option:selected').data('rate'));
        const r = isNaN(rate) ? 0 : rate;
        $row.find('.tax-rate').val(r);
    }

    refreshAllProductSelects() {
        const self = this;
        $('#piItemsContainer .product-select').each(function () {
            self.populateProductSelect($(this));
        });
    }

    parseNum(v) {
        const n = parseFloat(v);
        return isNaN(n) ? 0 : n;
    }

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
        let taxAmount, total;
        let beforeTax;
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

    applyProductMeta($row) {
        const $select = $row.find('.product-select');
        const $opt = $select.find('option:selected');
        const unitTitle = $opt.data('unit-title') || '';
        const unitId = $opt.data('unit-id') || '';
        $row.find('.uom-suffix').text(unitTitle || '');
        $row.find('.unit-of-measure').val(unitTitle || '');
        $row.find('.unit-id').val(unitId || '');
    }

    applyUnitPriceFromProduct($row) {
        const $select = $row.find('.product-select');
        const $opt = $select.find('option:selected');
        const purchasePrice = $opt.data('purchase-price');
        if (typeof purchasePrice !== 'undefined') {
            $row.find('.unit-price').val(purchasePrice);
        }
    }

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

    updateProductOptionsVisibility() {
        const selectedIds = [];
        $('#piItemsContainer .product-select').each(function () {
            const v = $(this).val();
            if (v) selectedIds.push(String(v));
        });

        $('#piItemsContainer .product-select').each(function () {
            const $select = $(this);
            const currentVal = $select.val();
            $select.find('option').each(function () {
                const $opt = $(this);
                const val = $opt.val();
                if (!val) return;
                if (val !== currentVal && selectedIds.includes(String(val))) {
                    $opt.prop('disabled', true).hide();
                } else {
                    $opt.prop('disabled', false).show();
                }
            });
        });
    }

    updateDeleteButtonVisibility() {
        const $rows = $('#piItemsContainer .erp-item-row');
        $rows.toggleClass('hide-delete', $rows.length <= 1);
        const canDelete = $rows.length > 1;
        $('#piItemsContainer .remove-item-btn').toggle(canDelete);
    }

    updateAddButtonVisibility() {
        const totalProducts = this.products.length;
        const selectedCount = $('#piItemsContainer .erp-item-row').length;
        $('#addPiItemBtn').toggle(selectedCount < totalProducts);
    }

    ensureDefaultRow() {
        const $rows = $('#piItemsContainer .erp-item-row');
        if ($rows.length === 0) {
            this.addItemRow();
        }
    }
}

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

// Dropzone (attachments)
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
        if (typeof toastr !== 'undefined') toastr.warning(msg);
        else alert(msg);
    });

    dz.on('error', function (file, errorMessage) {
        const msg = (typeof errorMessage === 'string' && errorMessage) ? errorMessage : 'Upload failed';
        if (typeof toastr !== 'undefined') toastr.error(msg);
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

$(document).on("change", ".tax-select", function () {
    let row = $(this).closest("tr");

    if ($(this).val()) {
        row.find(".tax-included-wrapper").removeClass("d-none");
    } else {
        row.find(".tax-included-wrapper").addClass("d-none");
        row.find(".is-tax-included").prop("checked", false);
    }
});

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
                if (typeof toastr !== 'undefined') {
                    toastr.warning('Please add at least one item with a product selected');
                } else {
                    alert('Please add at least one item with a product selected');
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

$(function () {
    if (window.purchaseInvoiceConfig) {
        window.purchaseInvoiceForm = new PurchaseInvoiceForm(window.purchaseInvoiceConfig);
    }
});
