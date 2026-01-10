class SalesQuoteForm {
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
        this.initCustomerInfo();
        this.updateDeleteButtonVisibility();
    }

    setupEventListeners() {
        const self = this;

        $('#addSqItemBtn').on('click', function () {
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
            self.applyDefaultTaxToRowIfEmpty($row);
            self.updateProductOptionsVisibility();
            self.updateLine($row);
            self.updateTotals();
        });

        $(document).on('change', '[name="SalesQuote.CustomerId"]', function () {
            self.renderCustomerInfoFromSelect();
        });

        $(document).on('change', '.erp-item-row .tax-select', function () {
            const $row = $(this).closest('.erp-item-row');
            self.applyTaxRateFromSelect($row);
            self.updateLine($row);
            self.updateTotals();
        });

        // Default tax change -> apply to rows that have no tax selected
        $(document).on('change', '#defaultTax', function () {
            self.applyDefaultTaxToExistingRows();
            self.applyDefaultTaxToTemplate();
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
    }

    canAddNewRow() {
        const $rows = $('#sqItemsContainer .erp-item-row');
        if ($rows.length === 0) return true;

        const $lastRow = $rows.last();

        if (window.SalesQuoteItemValidation && typeof window.SalesQuoteItemValidation.validateRow === 'function') {
            const ok = window.SalesQuoteItemValidation.validateRow($lastRow, true);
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

    initCustomerInfo() {
        this.renderCustomerInfoFromSelect();
    }

    renderCustomerInfoFromSelect() {
        const $sel = $('#customerSelect');
        if ($sel.length === 0) return;

        const $opt = $sel.find('option:selected');
        const id = $sel.val();

        if (!id) {
            this.clearCustomerText();
            return;
        }

        $('#cusNameText').text($opt.text() || '');
        $('#cusPhoneText').text($opt.data('phone') || '');
        $('#cusEmailText').text($opt.data('email') || '');
        $('#cusVATText').text($opt.data('vat') || '');
    }

    clearCustomerText() {
        $('#cusNameText, #cusPhoneText, #cusEmailText, #cusVATText').text('');
    }

    initExistingRows() {
        const self = this;
        $('#sqItemsContainer .erp-item-row').each(function () {
            const $row = $(this);
            self.populateProductSelect($row.find('.product-select'));
            self.applyProductMeta($row);
            self.applyTaxRateFromSelect($row);
            self.updateLine($row);
        });

        self.updateDeleteButtonVisibility();
    }

    addItemRow() {
        const template = $('#sqItemTemplate').clone();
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

        $('#sqItemsContainer').append(template);
        this.itemIndex++;

        const $select = template.find('.product-select');
        this.populateProductSelect($select);
        this.applyProductMeta(template);

        // If default tax is set, apply it automatically to new row (if tax empty)
        this.applyDefaultTaxToRowIfEmpty(template);

        this.applyTaxRateFromSelect(template);
        this.updateLine(template);
        this.updateTotals();
        this.updateDeleteButtonVisibility();

        this.syncItemsIndexInputs();
    }

    removeItemRow($btn) {
        const $rows = $('#sqItemsContainer .erp-item-row');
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
        $('#sqItemsContainer .erp-item-row').each((i, row) => {
            const $row = $(row);
            $row.attr('data-index', i);
            $row.find('input, select').each(function () {
                const $el = $(this);
                const name = $el.attr('name');
                if (name && name.includes('SalesQuote.Items[')) {
                    const newName = name.replace(/SalesQuote\.Items\[\d+\]/, 'SalesQuote.Items[' + i + ']');
                    $el.attr('name', newName);
                }
                const dataIndex = $el.attr('data-index');
                if (dataIndex && !isNaN(dataIndex)) $el.attr('data-index', i);
            });
        });
        this.itemIndex = $('#sqItemsContainer .erp-item-row').length;
        this.syncItemsIndexInputs();
    }

    syncItemsIndexInputs() {
        const $form = $('#salesQuoteForm');
        if ($form.length === 0) return;

        $form.find('input[name="SalesQuote.Items.index"]').remove();

        $('#sqItemsContainer .erp-item-row').each((i) => {
            $('<input>', {
                type: 'hidden',
                name: 'SalesQuote.Items.index',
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
            const pid = p.productId || p.ProductId;
            const title = p.productTitle || p.ProductTitle || '';
            if (!pid) return;
            const $opt = $('<option>', { value: pid, text: title });
            const unitId = p.unitId || p.UnitId;
            const unitTitle = p.unitTitle || p.UnitTitle || '';
            const salesPrice = p.salesPrice != null ? p.salesPrice : p.SalesPrice;
            if (unitId) $opt.attr('data-unit-id', unitId);
            if (unitTitle) $opt.attr('data-unit-title', unitTitle);
            if (salesPrice != null) $opt.attr('data-sales-price', salesPrice);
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
        $('#sqItemsContainer .product-select').each(function () {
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
        const salesPrice = $opt.data('sales-price');
        if (typeof salesPrice !== 'undefined') {
            $row.find('.unit-price').val(salesPrice);
        }
    }

    updateTotals() {
        let subTotal = 0, totalDiscount = 0, totalTax = 0, netTotal = 0;

        $('#sqItemsContainer .erp-item-row').each((i, row) => {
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

        $('#sqSubTotal').val(subTxt);
        $('#sqTotalDiscount').val(disTxt);
        $('#sqTotalTax').val(taxTxt);
        $('#sqNetTotal').val(netTxt);

        $('#sqSubTotalText').text(subTxt);
        $('#sqTotalDiscountText').text(disTxt);
        $('#sqTotalTaxText').text(taxTxt);
        $('#sqNetTotalText').text(netTxt);
    }

    updateProductOptionsVisibility() {
        const selectedIds = [];
        $('#sqItemsContainer .product-select').each(function () {
            const v = $(this).val();
            if (v) selectedIds.push(String(v));
        });

        $('#sqItemsContainer .product-select').each(function () {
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
        const $rows = $('#sqItemsContainer .erp-item-row');
        $rows.toggleClass('hide-delete', $rows.length <= 1);
        const canDelete = $rows.length > 1;
        $('#sqItemsContainer .remove-item-btn').toggle(canDelete);
    }

    ensureDefaultRow() {
        const $rows = $('#sqItemsContainer .erp-item-row');
        if ($rows.length === 0) {
            this.addItemRow();
        } else {
            this.syncItemsIndexInputs();
        }
    }

    getDefaultTaxId() {
        const $def = $('#defaultTax');
        if ($def.length === 0) return null;
        const v = $def.val();
        return v ? String(v) : null;
    }

    applyDefaultTaxToRowIfEmpty($row) {
        const defId = this.getDefaultTaxId();
        if (!defId) return;

        const $select = $row.find('select.tax-select');
        if ($select.length === 0) return;

        const current = $select.val();
        if (!current) {
            $select.val(defId).trigger('change');
        }
    }

    applyDefaultTaxToExistingRows() {
        const self = this;
        const defId = this.getDefaultTaxId();
        if (!defId) return;
        $('#sqItemsContainer .erp-item-row').each(function () {
            self.applyDefaultTaxToRowIfEmpty($(this));
        });
    }

    applyDefaultTaxToTemplate() {
        const defId = this.getDefaultTaxId();
        if (!defId) return;

        const $tmpl = $('#sqItemTemplate');
        if ($tmpl.length === 0) return;

        const $sel = $tmpl.find('select.tax-select');
        if ($sel.length) {
            // Keep template preselected so new rows inherit it visually
            $sel.val(defId);
            const rate = parseFloat($sel.find('option:selected').data('rate'));
            $tmpl.find('.tax-rate').val(isNaN(rate) ? 0 : rate);
        }
    }
}

// Tax Select Change Handler - Show/Hide Tax Included Checkbox
$(document).on("change", ".tax-select", function () {
    let row = $(this).closest("tr");

    if ($(this).val()) {
        row.find(".tax-included-wrapper").removeClass("d-none");
    } else {
        row.find(".tax-included-wrapper").addClass("d-none");
        row.find(".is-tax-included").prop("checked", false);
    }
});

// ============================================
// Client-Side Validation for Sales Quote Items
// ============================================
(function () {
    'use strict';

    const resources = (window.salesQuoteConfig && window.salesQuoteConfig.resources)
        ? window.salesQuoteConfig.resources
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

            if (value < 0.01 || value > 99999999999) {
                ValidationHelper.showError($priceInput, resources.positiveRange || 'Unit price must be between 0.01 and 99999999999');
                return false;
            }

            ValidationHelper.clearError($priceInput);
            return true;
        },

        validateTax: function ($row, force) {
            const $taxSelect = $row.find('select[name$=".TaxId"]');
            const value = $taxSelect.val();

            const isEmpty = (!value || ValidationHelper.isEmptyGuid(value));
            if (isEmpty) {
                if (force) {
                    ValidationHelper.showError($taxSelect, resources.fieldRequired || 'Tax is required');
                    return false;
                }
                ValidationHelper.clearError($taxSelect);
                return true;
            }

            ValidationHelper.clearError($taxSelect);
            return true;
        },

        validateRow: function ($row, force) {
            let isValid = true;

            isValid = this.validateProduct($row, force) && isValid;
            isValid = this.validateQuantity($row, force) && isValid;
            isValid = this.validateUnitPrice($row, force) && isValid;
            isValid = this.validateTax($row, force) && isValid;

            return isValid;
        },

        validateAllRows: function () {
            let isValid = true;
            const $rows = $('#sqItemsContainer .erp-item-row');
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

    window.SalesQuoteItemValidation = ItemValidation;

    $(document).on('blur', '#sqItemsContainer select[name$=".ProductId"]', function () {
        ItemValidation.validateProduct($(this).closest('.erp-item-row'), false);
    });

    $(document).on('blur', '#sqItemsContainer .quantity', function () {
        ItemValidation.validateQuantity($(this).closest('.erp-item-row'), false);
    });

    $(document).on('blur', '#sqItemsContainer .unit-price', function () {
        ItemValidation.validateUnitPrice($(this).closest('.erp-item-row'), false);
    });

    $(document).on('change', '#sqItemsContainer select[name$=".ProductId"]', function () {
        ItemValidation.validateProduct($(this).closest('.erp-item-row'), false);
    });

    $(document).on('change', '#sqItemsContainer select[name$=".TaxId"]', function () {
        ItemValidation.validateTax($(this).closest('.erp-item-row'), false);
    });

    const form = document.getElementById('salesQuoteForm');
    if (form) {
        form.addEventListener('submit', function (e) {
            if (!ItemValidation.validateAllRows()) {
                e.preventDefault();
                e.stopPropagation();
                return false;
            }
            return true;
        });
    }
})();

let salesQuoteForm;
$(document).ready(() => {
    const cfg = window.salesQuoteConfig || {};
    salesQuoteForm = new SalesQuoteForm(cfg);

    // Initial default tax apply (existing rows + template) + observe new rows
    if (salesQuoteForm) {
        salesQuoteForm.applyDefaultTaxToExistingRows();
        salesQuoteForm.applyDefaultTaxToTemplate();

        const container = document.getElementById('sqItemsContainer');
        if (container) {
            const observer = new MutationObserver(function (mutations) {
                mutations.forEach(m => {
                    m.addedNodes.forEach(node => {
                        const $node = $(node);
                        if ($node.hasClass('erp-item-row')) {
                            salesQuoteForm.applyDefaultTaxToRowIfEmpty($node);
                        } else {
                            const $rows = $node.find ? $node.find('.erp-item-row') : $();
                            $rows.each(function () { salesQuoteForm.applyDefaultTaxToRowIfEmpty($(this)); });
                        }
                    });
                });
            });
            observer.observe(container, { childList: true, subtree: true });
        }
    }
});
