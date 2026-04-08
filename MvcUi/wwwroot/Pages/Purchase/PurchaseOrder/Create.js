
const PRODUCT_SEARCH_MIN_CHARS = 2;
const PRODUCT_PAGE_SIZE = 10;

function buildProductSelect2Options($select) {
    const placeholderText = $select.data('placeholder') || '';

    const cfg = (window.purchaseOrderConfig && window.purchaseOrderConfig.resources)
        ? window.purchaseOrderConfig.resources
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

                if (page === 1 && !term) {
                    if ($select.data('first-page-cache')) {
                        return success($select.data('first-page-cache'));
                    }

                    if (window._productFirstPageCache) {
                        $select.data('first-page-cache', window._productFirstPageCache);
                        return success(window._productFirstPageCache);
                    }

                    return $.ajax(params)
                        .then(function (res) {
                            $select.data('first-page-cache', res);
                            success(res);
                        })
                        .fail(failure);
                }

                if (term && term.length < PRODUCT_SEARCH_MIN_CHARS) {
                    return;
                }

                $.ajax(params).then(success).fail(failure);
            }
        }
    };
}

const resources = (window.purchaseOrderConfig && window.purchaseOrderConfig.resources) || {};
class PurchaseOrderForm {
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
            const $select = $(this);
            const $row = $select.closest('.erp-item-row');
            const selectedId = $select.val();

            if (!selectedId) {
                self.clearProductMeta($row);
                self.updateLine($row);
                self.updateTotals();
                return;
            }

            let isDuplicate = false;
            $('#poItemsContainer .product-select').each(function () {
                if ($(this).is($select)) return;
                const otherId = $(this).val();
                if (otherId && otherId === selectedId) {
                    isDuplicate = true;
                    return false;
                }
            });

            if (isDuplicate) {
                const cfg = (window.purchaseOrderConfig && window.purchaseOrderConfig.resources)
                    ? window.purchaseOrderConfig.resources : {};
                const msg = cfg.duplicateProduct || 'هذا المنتج مضاف بالفعل';

                if (typeof alert !== 'undefined' && typeof alert.Warning === 'function') {
                    alert.Warning(msg);
                } else if (typeof toastr !== 'undefined') {
                    toastr.warning(msg);
                } else {
                    window.alert(msg);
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
        //$(document).on('change', '.erp-item-row .discount-type', function () {
        //    const $row = $(this).closest('.erp-item-row');
        //    self.updateLine($row);
        //    self.updateTotals();
        //});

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

        if (window.PurchaseOrderItemValidation && typeof window.PurchaseOrderItemValidation.validateRow === 'function') {
            const ok = window.PurchaseOrderItemValidation.validateRow($lastRow, true);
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
                    $('#supCodeText').text(s.referenceCode || s.ReferenceCode || '');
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
            self.applyTaxRateFromSelect($row);
            self.updateLine($row);
            self.initRowPickers($row); 
        });

        self.updateDeleteButtonVisibility();
    }

    addItemRow() {
        const template = $('#poItemTemplate').clone();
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

        $('#poItemsContainer').append(template);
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

    removeItemRow($btn) {
        const $rows = $('#poItemsContainer .erp-item-row');
        if ($rows.length <= 1) {
            this.updateDeleteButtonVisibility();
            return;
        }

        const self = this;
        alert.GenericConfirmation({
            title: resources.deleteConfirmationTitle,
            text: resources.deleteConfirmationMessage,
            icon: "warning",
            confirmButtonColor: "#d33",
            confirmButtonText: resources.confirmDeleteButton,
            cancelButtonText: resources.cancelButton
        }, function () {
            $btn.closest('.erp-item-row').remove();
            self.reindexRows();
            self.updateTotals();
            self.updateDeleteButtonVisibility();
            self.updateAddButtonVisibility();
        });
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
        this.syncItemsIndexInputs();
    }

    syncItemsIndexInputs() {
        const $form = $('#purchaseOrderForm');
        if ($form.length === 0) return;

        $form.find('input[name="PurchaseOrder.Items.index"]').remove();

        $('#poItemsContainer .erp-item-row').each((i) => {
            $('<input>', {
                type: 'hidden',
                name: 'PurchaseOrder.Items.index',
                value: i
            }).appendTo($form);
        });
    }

    populateProductSelect($select) {
        const currentValue = $select.data('selected-product-id') || $select.val();

        if ($select.hasClass('select2-hidden-accessible')) {
            $select.select2('destroy');
        }

        $select.empty().append($('<option>', { value: '', text: $select.data('placeholder') || '' }));

        if (window._productFirstPageCache) {
            $select.data('first-page-cache', window._productFirstPageCache);
        }

        $select.select2(buildProductSelect2Options($select));

        if (currentValue && String(currentValue) !== '00000000-0000-0000-0000-000000000000') {
            const existingItems = (window.purchaseOrderConfig && window.purchaseOrderConfig.existingItems)
                ? window.purchaseOrderConfig.existingItems
                : [];

            const found = existingItems.find(p => String(p.productId) === String(currentValue));

            if (found) {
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

    applyTaxRateFromSelect($row) {
        const $taxSelect = $row.find('.tax-select');
        const rate = parseFloat($taxSelect.find('option:selected').data('rate'));
        const r = isNaN(rate) ? 0 : rate;
        $row.find('.tax-rate').val(r);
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
        const discountType = parseInt($row.find('select.discount-type').val() || '1');
        const taxRate = this.parseNum($row.find('.tax-rate').val());
        const isIncluded = $row.find('.is-tax-included').is(':checked');

        const subTotal = qty * price;
        const discountAmount = (discountType === 2)  // ✅ number مش string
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

    applyUnitPriceFromProduct($row) {
        const $select = $row.find('.product-select');
        const data = $select.select2('data');

        if (!data || !data[0] || !data[0].id) return;

        const purchasePrice = data[0].purchasePrice;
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

        $('#poSubTotal').val(subTxt);
        $('#poTotalDiscount').val(disTxt);
        $('#poTotalTax').val(taxTxt);
        $('#poNetTotal').val(netTxt);

        $('#poSubTotalText').text(subTxt);
        $('#poTotalDiscountText').text(disTxt);
        $('#poTotalTaxText').text(taxTxt);
        $('#poNetTotalText').text(netTxt);
    }

    updateDeleteButtonVisibility() {
        const $rows = $('#poItemsContainer .erp-item-row');
        $rows.toggleClass('hide-delete', $rows.length <= 1);
        const canDelete = $rows.length > 1;
        $('#poItemsContainer .remove-item-btn').toggle(canDelete);
    }

    updateAddButtonVisibility() {
        $('#addPoItemBtn').show();
    }

    ensureDefaultRow() {
        const $rows = $('#poItemsContainer .erp-item-row');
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
            $select.val(taxId);

            // ✅ لو selectpicker استخدم selectpicker val
            if ($select.data('selectpicker')) {
                $select.selectpicker('val', taxId);
            }

            // trigger change عشان الـ tax rate يتحسب
            $select.trigger('change');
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
            const rate = parseFloat($sel.find('option:selected').data('rate'));
            $tmpl.find('.tax-rate').val(isNaN(rate) ? 0 : rate);
        }
    }

    $doc.on('change', '#defaultTax', function () {
        applyDefaultToExisting();
        applyDefaultToTemplate();
    });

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

    $(function () {
        applyDefaultToExisting();
        applyDefaultToTemplate();
    });
})();

// Tax Select Change Handler - Show/Hide Tax Included Checkbox
//$(document).on("change", ".tax-select", function () {
//    let row = $(this).closest("tr");
//    if ($(this).val()) {
//        row.find(".tax-included-wrapper").removeClass("d-none");
//    } else {
//        row.find(".tax-included-wrapper").addClass("d-none");
//        row.find(".is-tax-included").prop("checked", false);
//    }
//});



// ============================================
// Client-Side Validation for Purchase Order Items
// ============================================
(function () {
    'use strict';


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
            const $rows = $('#poItemsContainer .erp-item-row');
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

    $(document).on('blur', '#poItemsContainer select[name$=".ProductId"]', function () {
        ItemValidation.validateProduct($(this).closest('.erp-item-row'), false);
    });

    $(document).on('blur', '#poItemsContainer .quantity', function () {
        ItemValidation.validateQuantity($(this).closest('.erp-item-row'), false);
    });

    $(document).on('blur', '#poItemsContainer .unit-price', function () {
        ItemValidation.validateUnitPrice($(this).closest('.erp-item-row'), false);
    });

    $(document).on('change', '#poItemsContainer select[name$=".ProductId"]', function () {
        const $row = $(this).closest('.erp-item-row');
        const fieldName = $(this).attr('name');
        if (fieldName.includes('ProductId')) {
            ItemValidation.validateProduct($row, false);
        }
    });

    $(document).on('input', '#poItemsContainer .quantity, #poItemsContainer .unit-price', function () {
        if ($(this).val()) {
            ValidationHelper.clearError($(this));
        }
    });

    $(document).on('submit', '#purchaseOrderForm', function (e) {
        const $supplierSelect = $('[name="PurchaseOrder.SupplierId"]');
        const $issueDate = $('[name="PurchaseOrder.IssueDate"]');
        const $dueDate = $('[name="PurchaseOrder.DueDate"]');

        let formIsValid = true;

        if (!$supplierSelect.val() || ValidationHelper.isEmptyGuid($supplierSelect.val())) {
            $supplierSelect.addClass('input-validation-error');
            $supplierSelect.next('.text-danger').show();
            formIsValid = false;
        } else {
            $supplierSelect.removeClass('input-validation-error');
        }

        if (!$issueDate.val()) {
            $issueDate.addClass('input-validation-error');
            $issueDate.next('.text-danger').show();
            formIsValid = false;
        } else {
            $issueDate.removeClass('input-validation-error');
        }

        if (!$dueDate.val()) {
            $dueDate.addClass('input-validation-error');
            $dueDate.next('.text-danger').show();
            formIsValid = false;
        } else {
            $dueDate.removeClass('input-validation-error');
        }

        const itemsValid = ItemValidation.validateAllRows();

        if (!formIsValid || !itemsValid) {
            e.preventDefault();

            const $firstError = $('.input-validation-error:first');
            if ($firstError.length) {
                $('html, body').animate({
                    scrollTop: $firstError.offset().top - 100
                }, 300);
            }

            if (typeof toastr !== 'undefined') {
                toastr.error('Please fix all validation errors before submitting');
            } else {
                alert('Please fix all validation errors before submitting');
            }

            return false;
        }

        $('#poItemsContainer .erp-item-row').each(function () {
            const $row = $(this);
            const $chk = $row.find('.is-tax-included');
            if ($chk.length === 0) return;

            const isChecked = $chk.is(':checked');
            $chk.val('true');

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

    window.PurchaseOrderItemValidation = ItemValidation;
})();

// Initialize PurchaseOrderForm
$(document).ready(function () {
    $.get('/api/Products/search', { PageNumber: 1, PageSize: PRODUCT_PAGE_SIZE }, function (res) {
        if (res && res.success && res.data) {
            window._productFirstPageCache = res;
        }
    });

    if (typeof purchaseOrderConfig !== 'undefined') {
        window.purchaseOrderForm = new PurchaseOrderForm(purchaseOrderConfig);
    }
});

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

    $(function () {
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

        const hiddenFilesInput = document.getElementById('poAttachmentsInput');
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

        const form = document.getElementById('purchaseOrderForm');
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

        const existing = (window.purchaseOrderConfig && window.purchaseOrderConfig.attachments) ? window.purchaseOrderConfig.attachments : [];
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
            const $form = $('#purchaseOrderForm');
            if ($form.length === 0) return;

            $form.find('input[name="PurchaseOrder.Attachments.index"]').remove();

            $('.po-existing-attachment').each(function (i) {
                const $wrap = $(this);
                $wrap.attr('data-index', i);
                $wrap.find('input').each(function () {
                    const $inp = $(this);
                    const name = $inp.attr('name');
                    if (!name) return;
                    const newName = name.replace(/PurchaseOrder\.Attachments\[\d+\]/, 'PurchaseOrder.Attachments[' + i + ']');
                    $inp.attr('name', newName);
                });

                $('<input>', { type: 'hidden', name: 'PurchaseOrder.Attachments.index', value: i }).appendTo($form);
            });
        }

        syncExistingAttachmentsIndexInputs();

        dz.on('removedfile', function (file) {
            if (file && file.attachmentId) {
                $('.po-existing-attachment[data-attachment-id="' + file.attachmentId + '"]').remove();
                syncExistingAttachmentsIndexInputs();
            }
            syncFilesInput();
        });
    });
})();