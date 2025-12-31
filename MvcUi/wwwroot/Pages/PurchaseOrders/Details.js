class PurchaseOrderForm {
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
    }

    setupEventListeners() {
        const self = this;

        // Add item
        $('#addPoItemBtn').on('click', function () {
            if (!self.canAddNewRow()) return;
            self.addItemRow();
        });

        // Remove item
        $(document).on('click', '.remove-item-btn', function () {
            self.removeItemRow($(this));
        });

        // Recalculate on input changes
        $(document).on('input change', '.quantity, .unit-price, .discount-rate, .tax-rate', function () {
            const row = $(this).closest('.erp-item-row');
            self.updateLine(row);
            self.updateTotals();
        });

        // Product change -> apply meta (UOM) and update duplicate visibility
        $(document).on('change', '.product-select', function () {
            const $row = $(this).closest('.erp-item-row');
            self.applyProductMeta($row);
            self.applyUnitPriceFromProduct($row);
            self.updateProductOptionsVisibility();
            self.updateLine($row);
            self.updateTotals();
        });

        // Supplier change -> load supplier data
        $(document).on('change', '[name="PurchaseOrder.SupplierId"]', function () {
            const id = $(this).val();
            self.renderSupplierInfoById(id);
        });

        // Tax change in a row -> set hidden tax-rate and recalc
        $(document).on('change', '.erp-item-row .tax-select', function () {
            const $row = $(this).closest('.erp-item-row');
            self.applyTaxRateFromSelect($row);
            self.updateLine($row);
            self.updateTotals();
        });

        // Is tax included toggle -> recalc
        $(document).on('change', '.erp-item-row .is-tax-included', function () {
            const $row = $(this).closest('.erp-item-row');
            self.updateLine($row);
            self.updateTotals();
        });

        // Discount type change -> recalc
        $(document).on('change', '.erp-item-row .discount-type', function () {
            const $row = $(this).closest('.erp-item-row');
            self.updateLine($row);
            self.updateTotals();
        });

        // Payment term change -> update due date
        $(document).on('change', '[name="PurchaseOrder.PaymentTermId"]', function () {
            self.updateDueDateFromPaymentTerm();
        });

        // Issue date change -> update due date (if payment term selected)
        $(document).on('change', '[name="PurchaseOrder.IssueDate"]', function () {
            self.updateDueDateFromPaymentTerm();
        });
    }

    updateDueDateFromPaymentTerm() {
        const $paymentTerm = $('[name="PurchaseOrder.PaymentTermId"]');
        const $issueDate = $('[name="PurchaseOrder.IssueDate"]');
        const $dueDate = $('[name="PurchaseOrder.DueDate"]');

        if ($paymentTerm.length === 0 || $issueDate.length === 0 || $dueDate.length === 0) return;

        const ptVal = $paymentTerm.val();
        if (!ptVal) return;

        const issueVal = $issueDate.val();
        if (!issueVal) return;

        const dueAfterDaysAttr = $paymentTerm.find('option:selected').data('due-after-days');
        const dueAfterDays = parseInt(dueAfterDaysAttr, 10);
        if (isNaN(dueAfterDays)) return;

        // Input type=date expects YYYY-MM-DD
        const base = new Date(issueVal);
        if (isNaN(base.getTime())) return;
        base.setDate(base.getDate() + dueAfterDays);
        const yyyy = base.getFullYear();
        const mm = String(base.getMonth() + 1).padStart(2, '0');
        const dd = String(base.getDate()).padStart(2, '0');
        $dueDate.val(`${yyyy}-${mm}-${dd}`).trigger('change');
    }

    canAddNewRow() {
        const $rows = $('#poItemsContainer .erp-item-row');
        if ($rows.length === 0) return true;

        const $lastRow = $rows.last();

        // Prefer the existing validation module defined in Details.cshtml
        if (window.PurchaseOrderItemValidation && typeof window.PurchaseOrderItemValidation.validateRow === 'function') {
            const ok = window.PurchaseOrderItemValidation.validateRow($lastRow, true);
            if (!ok) {
                if (typeof toastr !== 'undefined') toastr.warning('Please complete the current item before adding a new one');
            }
            return ok;
        }

        // Fallback: basic checks if validation module isn't available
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
        const selected = $('[name="PurchaseOrder.SupplierId"]').val();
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
        $('#poItemsContainer .erp-item-row').each(function () {
            const $row = $(this);
            self.populateProductSelect($row.find('.product-select'));
            self.applyProductMeta($row);
            self.applyTaxRateFromSelect($row);
            self.updateLine($row);
        });

        self.updateDeleteButtonVisibility();
    }

    addItemRow() {
        const template = $('#poItemTemplate').clone();
        template.attr('id', '').show();
        template.attr('data-index', this.itemIndex);

        // Clean cloned select2 containers if any
        template.find('.select2-container').remove();
        template.find('select.product-select')
            .removeClass('select2-hidden-accessible')
            .removeAttr('data-select2-id')
            .removeAttr('tabindex')
            .removeAttr('aria-hidden');

        // Replace INDEX with actual index in inputs/names
        template.find('input, select').each((idx, el) => {
            const $el = $(el);
            const name = $el.attr('name');
            if (name) $el.attr('name', name.replace(/INDEX/g, this.itemIndex));
            const dataIndex = $el.attr('data-index');
            if (dataIndex === 'INDEX') $el.attr('data-index', this.itemIndex);
        });

        $('#poItemsContainer').append(template);
        this.itemIndex++;

        // Populate products and init select2
        const $select = template.find('.product-select');
        this.populateProductSelect($select);
        this.applyProductMeta(template);

        // Start with zeroed values
        this.applyTaxRateFromSelect(template);
        this.updateLine(template);
        this.updateTotals();
        this.updateDeleteButtonVisibility();
    }

    removeItemRow($btn) {
        const $rows = $('#poItemsContainer .erp-item-row');
        if ($rows.length <= 1) {
            this.updateDeleteButtonVisibility();
            return;
        }

        $btn.closest('.erp-item-row').remove();
        this.reindexRows();
        this.updateTotals();
        this.updateDeleteButtonVisibility();
    }

    reindexRows() {
        $('#poItemsContainer .erp-item-row').each((i, row) => {
            const $row = $(row);
            $row.attr('data-index', i);
            $row.find('input, select').each(function () {
                const $el = $(this);
                const name = $el.attr('name');
                if (name && name.includes('PurchaseOrder.Items[')) {
                    const newName = name.replace(/PurchaseOrder\.Items\[\d+\]/, 'PurchaseOrder.Items[' + i + ']');
                    $el.attr('name', newName);
                }
                const dataIndex = $el.attr('data-index');
                if (dataIndex && !isNaN(dataIndex)) $el.attr('data-index', i);
            });
        });
        this.itemIndex = $('#poItemsContainer .erp-item-row').length;

        // Ensure model binder uses ONLY these indices (prevents ghost/extra items)
        this.syncItemsIndexInputs();
    }

    syncItemsIndexInputs() {
        const $form = $('#purchaseOrderForm');
        if ($form.length === 0) return;

        // Remove any previous index inputs
        $form.find('input[name="PurchaseOrder.Items.index"]').remove();

        // Add an index input for each row in order
        $('#poItemsContainer .erp-item-row').each((i) => {
            $('<input>', {
                type: 'hidden',
                name: 'PurchaseOrder.Items.index',
                value: i
            }).appendTo($form);
        });
    }

    populateProductSelect($select) {
        const placeholderText = $select.data('placeholder') || $select.find('option:first').text() || '';
        // preserve current value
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
            const unitTitle = p.UnitTitle || p.unitTitle || p.UnitTitleEn || p.unitTitleEn || p.UnitTitleAr || p.unitTitleAr || '';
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
        // refresh duplicate options across rows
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
        $('#poItemsContainer .product-select').each(function () {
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
        const discountType = String($row.find('.discount-type').val() || '1'); // '1' percentage, '2' fixed
        const taxRate = this.parseNum($row.find('.tax-rate').val());
        const isIncluded = $row.find('.is-tax-included').is(':checked');

        const subTotal = qty * price; // as entered, may include tax if isIncluded
        const discountAmount = (discountType === '2')
            ? Math.min(subTotal, discountInput)
            : subTotal * (discountInput / 100);
        const grossAfterDiscount = Math.max(0, subTotal - discountAmount);
        let taxAmount, total;
        let beforeTax;
        if (isIncluded && taxRate > 0) {
            // Price includes tax; extract tax portion from grossAfterDiscount
            taxAmount = grossAfterDiscount * (taxRate / (100 + taxRate));
            beforeTax = grossAfterDiscount - taxAmount;
            total = grossAfterDiscount; // already includes tax
        } else {
            taxAmount = grossAfterDiscount * (taxRate / 100);
            beforeTax = grossAfterDiscount;
            total = grossAfterDiscount + taxAmount;
        }

        // Display before-tax total (after discount)
        $row.find('.line-before-tax').val((beforeTax || 0).toFixed(2));

        $row.find('.line-subtotal').val(subTotal.toFixed(2));
        $row.find('.line-discount').val(discountAmount.toFixed(2));
        $row.find('.line-tax').val(taxAmount.toFixed(2));
        $row.find('.line-total').val(total.toFixed(2));
        
        // Update visible tax amount display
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

        $('#poItemsContainer .erp-item-row').each((i, row) => {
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

        // hidden inputs for form post
        $('#poSubTotal').val(subTxt);
        $('#poTotalDiscount').val(disTxt);
        $('#poTotalTax').val(taxTxt);
        $('#poNetTotal').val(netTxt);

        // visible summary text
        $('#poSubTotalText').text(subTxt);
        $('#poTotalDiscountText').text(disTxt);
        $('#poTotalTaxText').text(taxTxt);
        $('#poNetTotalText').text(netTxt);
    }

    updateProductOptionsVisibility() {
        const selectedIds = [];
        $('#poItemsContainer .product-select').each(function () {
            const v = $(this).val();
            if (v) selectedIds.push(String(v));
        });

        $('#poItemsContainer .product-select').each(function () {
            const $select = $(this);
            const currentVal = $select.val();
            $select.find('option').each(function () {
                const $opt = $(this);
                const val = $opt.val();
                if (!val) return; // placeholder
                if (val !== currentVal && selectedIds.includes(String(val))) {
                    $opt.prop('disabled', true).hide();
                } else {
                    $opt.prop('disabled', false).show();
                }
            });
        });
    }

    updateDeleteButtonVisibility() {
        const $rows = $('#poItemsContainer .erp-item-row');

        // Keep legacy class behavior (CSS hook)
        $rows.toggleClass('hide-delete', $rows.length <= 1);

        // Force button visibility as well (more reliable than CSS if DOM differs)
        const canDelete = $rows.length > 1;
        $('#poItemsContainer .remove-item-btn').toggle(canDelete);
    }

    ensureDefaultRow() {
        const $rows = $('#poItemsContainer .erp-item-row');
        
        // If no rows exist, add a default empty row
        if ($rows.length === 0) {
            this.addItemRow();
        }
    }
}

// Default Warehouse Management
(function () {
    const $doc = $(document);
    
    // Warehouse removed from purchase order items
})();

// Default Tax Management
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
            $select.val(taxId).trigger('change');
        }
    }

    function applyDefaultToExisting() {
        const defId = getDefaultTaxId();
        if (!defId) return;
        $('#poItemsContainer .erp-item-row').each(function () {
            setRowTax($(this), defId);
        });
    }

    function applyDefaultToTemplate() {
        const defId = getDefaultTaxId();
        if (!defId) return;
        const $tmpl = $('#poItemTemplate');
        const $sel = $tmpl.find('select.tax-select');
        if ($sel.length) {
            $sel.val(defId);
            // keep template's hidden tax-rate aligned
            const rate = parseFloat($sel.find('option:selected').data('rate'));
            $tmpl.find('.tax-rate').val(isNaN(rate) ? 0 : rate);
        }
    }

    // On default change -> apply to existing rows that are empty and to template
    $doc.on('change', '#defaultTax', function () {
        applyDefaultToExisting();
        applyDefaultToTemplate();
    });

    // Observe newly added rows and apply default
    const container = document.getElementById('poItemsContainer');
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

    // Initial apply on page load
    $(function () {
        applyDefaultToExisting();
        applyDefaultToTemplate();
    });
})();

// Tax Select Change Handler - Show/Hide Tax Included Checkbox
$(document).on("change", ".tax-select", function () {
    let row = $(this).closest("tr");
    
    if ($(this).val()) {
        // Tax selected → show checkbox
        row.find(".tax-included-wrapper").removeClass("d-none");
    } else {
        // No tax → hide checkbox and uncheck it
        row.find(".tax-included-wrapper").addClass("d-none");
        row.find(".is-tax-included").prop("checked", false);
    }
});

// Inline Calculation Functions (Alternative calculation logic)
(function () {
    const $doc = $(document);
    
    function parseNum(val) {
        const n = parseFloat(val);
        return isNaN(n) ? 0 : n;
    }
    
    function getDiscount(amount, rate, type) {
        // type: 1 = percentage, 2 = fixed
        if (type == 1) return amount * (rate / 100);
        if (type == 2) return rate;
        return 0;
    }
    
    function setTaxRateFromSelect($row) {
        const $taxSel = $row.find('select.tax-select');
        const $taxRate = $row.find('.tax-rate');
        const opt = $taxSel.find('option:selected');
        const rateAttr = opt.data('rate');
        if ($taxRate.length) {
            $taxRate.val(rateAttr ? rateAttr : 0);
        }
        return parseNum(rateAttr);
    }
    
    function recalcRow($row) {
        const qty = parseNum($row.find('.quantity').val());
        const uprice = parseNum($row.find('.unit-price').val());
        const discountRate = parseNum($row.find('.discount-rate').val());
        const discountType = parseInt($row.find('.discount-type').val() || '1');
        let taxRate = parseNum($row.find('.tax-rate').val());
        if (!taxRate) taxRate = setTaxRateFromSelect($row);
        const isTaxIncluded = $row.find('.is-tax-included').is(':checked');
        
        const subtotal = qty * uprice;
        const discountAmt = Math.min(getDiscount(subtotal, discountRate, discountType), subtotal);
        const base = Math.max(subtotal - discountAmt, 0);
        
        let taxAmt = 0, lineTotal = 0;
        if (isTaxIncluded) {
            const denom = 1 + (taxRate / 100);
            const netBeforeTax = denom > 0 ? base / denom : base;
            taxAmt = base - netBeforeTax;
            lineTotal = base; // already includes tax
        } else {
            taxAmt = base * (taxRate / 100);
            lineTotal = base + taxAmt;
        }
        
        // Update visible fields
        const $taxAmountInput = $row.find('input[name*=".TaxAmount"], input[name$="TaxAmount"]');
        if ($taxAmountInput.length) $taxAmountInput.val(taxAmt.toFixed(2));
        const $lineTotal = $row.find('.line-total');
        if ($lineTotal.length) $lineTotal.val(lineTotal.toFixed(2));
        
        // Update hidden helpers if present
        const $sub = $row.find('.line-subtotal'); if ($sub.length) $sub.val(subtotal.toFixed(2));
        const $disc = $row.find('.line-discount'); if ($disc.length) $disc.val(discountAmt.toFixed(2));
        const $ltax = $row.find('.line-tax'); if ($ltax.length) $ltax.val(taxAmt.toFixed(2));
        
        // Update visible tax amount display
        $row.find('.tax-amount-display').text(taxAmt.toFixed(2));
    }
    
    function recalcAll() {
        $('#poItemsContainer .erp-item-row').each(function () { recalcRow($(this)); });
    }
    
    // Bind events
    $doc.on('change keyup', '#poItemsContainer .quantity, #poItemsContainer .unit-price, #poItemsContainer .discount-rate', function () {
        recalcRow($(this).closest('.erp-item-row'));
    });
    
    $doc.on('change', '#poItemsContainer .discount-type, #poItemsContainer .is-tax-included', function () {
        recalcRow($(this).closest('.erp-item-row'));
    });
    
    $doc.on('change', '#poItemsContainer select.tax-select', function () {
        const $row = $(this).closest('.erp-item-row');
        setTaxRateFromSelect($row);
        recalcRow($row);
    });
    
    // Recalc when rows added (MutationObserver for calculations)
    const container = document.getElementById('poItemsContainer');
    if (container) {
        const observer = new MutationObserver(function (mutations) {
            mutations.forEach(m => {
                m.addedNodes.forEach(node => {
                    const $node = $(node);
                    if ($node.hasClass('erp-item-row')) recalcRow($node);
                    else if ($node.find) $node.find('.erp-item-row').each(function () { recalcRow($(this)); });
                });
            });
        });
        observer.observe(container, { childList: true, subtree: true });
    }
    
    // Initial calc
    $(function () { recalcAll(); });
})();

// ============================================
// Client-Side Validation for Purchase Order Items
// ============================================
(function () {
    'use strict';

    const resources = (window.purchaseOrderConfig && window.purchaseOrderConfig.resources)
        ? window.purchaseOrderConfig.resources
        : {};

    // Validation Helper Functions
    const ValidationHelper = {
        showError: function ($element, message) {
            // Add error class to input
            $element.addClass('input-validation-error');

            // Find or create validation span
            let $span = $element.closest('td').find('.field-validation-error, .field-validation-valid');
            if ($span.length === 0) {
                $span = $('<span class="text-danger small d-block field-validation-error"></span>');
                $element.closest('td').append($span);
            }

            // Update span
            $span.removeClass('field-validation-valid')
                .addClass('field-validation-error')
                .text(message)
                .show();
        },

        clearError: function ($element) {
            // Remove error class
            $element.removeClass('input-validation-error');

            // Clear validation span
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

    // Validation Rules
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
            const $rows = $('#poItemsContainer .erp-item-row');
            let hasValidItem = false;

            // Check if there's at least one valid item (with product selected)
            $rows.each(function () {
                const $row = $(this);
                const productId = $row.find('select[name$=".ProductId"]').val();

                // If product is selected, validate this row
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

    // Validate on blur
    $(document).on('blur', '#poItemsContainer select[name$=".ProductId"]', function () {
        ItemValidation.validateProduct($(this).closest('.erp-item-row'), false);
    });

    $(document).on('blur', '#poItemsContainer .quantity', function () {
        ItemValidation.validateQuantity($(this).closest('.erp-item-row'), false);
    });

    $(document).on('blur', '#poItemsContainer .unit-price', function () {
        ItemValidation.validateUnitPrice($(this).closest('.erp-item-row'), false);
    });

    // Validate on change
    $(document).on('change', '#poItemsContainer select[name$=".ProductId"]', function () {
        const $row = $(this).closest('.erp-item-row');
        const fieldName = $(this).attr('name');

        if (fieldName.includes('ProductId')) {
            ItemValidation.validateProduct($row, false);
        }
    });

    // Clear error on input
    $(document).on('input', '#poItemsContainer .quantity, #poItemsContainer .unit-price', function () {
        if ($(this).val()) {
            ValidationHelper.clearError($(this));
        }
    });

    // Validate form on submit
    $(document).on('submit', '#purchaseOrderForm', function (e) {
        // First validate the parent form fields
        const $supplierSelect = $('[name="PurchaseOrder.SupplierId"]');
        const $issueDate = $('[name="PurchaseOrder.IssueDate"]');
        const $dueDate = $('[name="PurchaseOrder.DueDate"]');

        let formIsValid = true;

        // Validate Supplier
        if (!$supplierSelect.val() || ValidationHelper.isEmptyGuid($supplierSelect.val())) {
            $supplierSelect.addClass('input-validation-error');
            $supplierSelect.next('.text-danger').show();
            formIsValid = false;
        } else {
            $supplierSelect.removeClass('input-validation-error');
        }

        // Validate Issue Date
        if (!$issueDate.val()) {
            $issueDate.addClass('input-validation-error');
            $issueDate.next('.text-danger').show();
            formIsValid = false;
        } else {
            $issueDate.removeClass('input-validation-error');
        }

        // Validate Due Date
        if (!$dueDate.val()) {
            $dueDate.addClass('input-validation-error');
            $dueDate.next('.text-danger').show();
            formIsValid = false;
        } else {
            $dueDate.removeClass('input-validation-error');
        }

        // Validate all items
        const itemsValid = ItemValidation.validateAllRows();

        if (!formIsValid || !itemsValid) {
            e.preventDefault();

            // Scroll to first error
            const $firstError = $('.input-validation-error:first');
            if ($firstError.length) {
                $('html, body').animate({
                    scrollTop: $firstError.offset().top - 100
                }, 300);
            }

            // Show notification
            if (typeof toastr !== 'undefined') {
                toastr.error('Please fix all validation errors before submitting');
            } else {
                alert('Please fix all validation errors before submitting');
            }

            return false;
        }

        // Ensure IsTaxIncluded posts as true/false (not depending on checkbox submission)
        $('#poItemsContainer .erp-item-row').each(function () {
            const $row = $(this);
            const $chk = $row.find('.is-tax-included');
            if ($chk.length === 0) return;

            const isChecked = $chk.is(':checked');

            // Ensure checkbox uses a boolean-friendly value
            $chk.val('true');

            // Keep (or create) the hidden field and make it match the checkbox state
            let $hidden = $row.find('input[type="hidden"][name$=".IsTaxIncluded"]');
            if ($hidden.length === 0) {
                $hidden = $('<input>', {
                    type: 'hidden',
                    name: $chk.attr('name'),
                    value: 'false'
                });
                $chk.before($hidden);
            }
            $hidden.val(isChecked ? 'true' : 'false');
        });
    });

    // Export for use in other scripts
    window.PurchaseOrderItemValidation = ItemValidation;
})();

// Initialize PurchaseOrderForm
$(document).ready(function () {
    if (typeof purchaseOrderConfig !== 'undefined') {
        window.purchaseOrderForm = new PurchaseOrderForm(purchaseOrderConfig);
    }
});
