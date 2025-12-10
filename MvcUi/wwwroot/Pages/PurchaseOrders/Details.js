class PurchaseOrderForm {
    constructor(config) {
        this.initialItemCount = config.initialItemCount || 0;
        this.products = [];
        this.itemIndex = this.initialItemCount;
        this.init();
    }

    init() {
        this.setupEventListeners();
        this.loadProducts();
        this.initExistingRows();
        this.updateTotals();
        this.initSupplierInfo();
    }

    setupEventListeners() {
        const self = this;

        // Add item
        $('#addPoItemBtn').on('click', function () {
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

        // Warehouse change in a row -> load inventory products for that warehouse
        $(document).on('change', '.erp-item-row select[name$=".WarehouseId"]', function () {
            const $row = $(this).closest('.erp-item-row');
            const warehouseId = $(this).val();
            if (!warehouseId) {
                const $select = $row.find('.product-select');
                self.populateProductSelectWithItems($select, []);
                return;
            }
            self.fetchInventoryProducts(warehouseId)
                .then(items => {
                    const $select = $row.find('.product-select');
                    self.populateProductSelectWithItems($select, items);
                })
                .catch(() => {
                    const $select = $row.find('.product-select');
                    self.populateProductSelectWithItems($select, []);
                });
        });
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

    loadProducts() {
        const self = this;
        $.ajax({
            url: '/api/Products',
            type: 'GET',
            success: function (response) {
                if (response && response.success && response.data) {
                    self.products = response.data || [];
                } else {
                    self.products = [];
                }
                self.refreshAllProductSelects();
            },
            error: function () {
                self.products = [];
                self.refreshAllProductSelects();
            }
        });
    }

    initExistingRows() {
        const self = this;
        $('#poItemsContainer .erp-item-row').each(function () {
            const $row = $(this);
            const warehouseId = $row.find('select[name$=".WarehouseId"]').val();
            if (warehouseId) {
                self.fetchInventoryProducts(warehouseId)
                    .then(items => {
                        self.populateProductSelectWithItems($row.find('.product-select'), items);
                        self.applyProductMeta($row);
                    })
                    .catch(() => {
                        self.populateProductSelect($row.find('.product-select'));
                    })
                    .finally(() => {
                        self.applyTaxRateFromSelect($row);
                        self.updateLine($row);
                    });
            } else {
                self.populateProductSelect($row.find('.product-select'));
                self.applyTaxRateFromSelect($row);
                self.updateLine($row);
            }
        });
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
    }

    removeItemRow($btn) {
        $btn.closest('.erp-item-row').remove();
        this.reindexRows();
        this.updateTotals();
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
    }

    populateProductSelect($select) {
        // preserve current value
        let currentValue = $select.data('selected-product-id') || $select.val();

        if ($select.hasClass('select2-hidden-accessible')) {
            currentValue = $select.select2('val') || currentValue || $select.val();
            $select.select2('destroy');
        }
        $select.empty();
        $select.append($('<option>', { value: '', text: $select.data('placeholder') || '' }));

        this.products.forEach(p => {
            const pid = p.ProductId || p.productId;
            const title = p.ProductTitle || p.productTitle || '';
            if (!pid) return;
            $select.append($('<option>', { value: pid, text: title }));
        });

        $select.select2({ width: '100%', allowClear: true, placeholder: $select.data('placeholder') || '' });

        if (currentValue) {
            $select.val(String(currentValue)).trigger('change');
        } else {
            $select.val('').trigger('change');
        }
        $select.removeData('selected-product-id');
        // refresh duplicate options across rows
        this.updateProductOptionsVisibility();
    }

    populateProductSelectWithItems($select, items) {
        let currentValue = $select.data('selected-product-id') || $select.val();
        if ($select.hasClass('select2-hidden-accessible')) {
            currentValue = $select.select2('val') || currentValue || $select.val();
            $select.select2('destroy');
        }
        $select.empty();
        $select.append($('<option>', { value: '', text: $select.data('placeholder') || '' }));

        (items || []).forEach(p => {
            const pid = p.ProductId || p.productId;
            const title = p.ProductTitle || p.productTitle || '';
            const available = (p.AvailableQuantity != null ? p.AvailableQuantity : p.availableQuantity);
            const unitId = p.UnitId || p.unitId;
            const unitTitle = p.UnitTitleEn || p.unitTitleEn || p.UnitTitleAr || p.unitTitleAr || '';
            const purchasePrice = p.PurchasePrice != null ? p.PurchasePrice : p.purchasePrice;
            if (!pid) return;
            const text = title + ' - ' + (available != null ? available : '0');
            const $opt = $('<option>', { value: pid, text: text });
            if (unitId) $opt.attr('data-unit-id', unitId);
            if (unitTitle) $opt.attr('data-unit-title', unitTitle);
            if (purchasePrice != null) $opt.attr('data-purchase-price', purchasePrice);
            $select.append($opt);
        });

        $select.select2({ width: '100%', allowClear: true, placeholder: $select.data('placeholder') || '' });

        if (currentValue) {
            $select.val(String(currentValue)).trigger('change');
        } else {
            $select.val('').trigger('change');
        }
        $select.removeData('selected-product-id');
        // refresh duplicate options across rows
        this.updateProductOptionsVisibility();
    }

    fetchInventoryProducts(warehouseId) {
        return new Promise((resolve, reject) => {
            $.ajax({
                url: '/api/InventoryProducts',
                type: 'GET',
                data: { id: warehouseId },
                success: function (res) {
                    if (res && res.success && res.data) {
                        resolve(res.data);
                    } else {
                        resolve([]);
                    }
                },
                error: function () { resolve([]); }
            });
        });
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
        if (isIncluded && taxRate > 0) {
            // Price includes tax; extract tax portion from grossAfterDiscount
            taxAmount = grossAfterDiscount * (taxRate / (100 + taxRate));
            total = grossAfterDiscount; // already includes tax
        } else {
            taxAmount = grossAfterDiscount * (taxRate / 100);
            total = grossAfterDiscount + taxAmount;
        }

        $row.find('.line-subtotal').val(subTotal.toFixed(2));
        $row.find('.line-discount').val(discountAmount.toFixed(2));
        $row.find('.line-tax').val(taxAmount.toFixed(2));
        $row.find('.line-total').val(total.toFixed(2));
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
}

$(document).ready(function () {
    if (typeof purchaseOrderConfig !== 'undefined') {
        window.purchaseOrderForm = new PurchaseOrderForm(purchaseOrderConfig);
    }
});
