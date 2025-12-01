class InventoryCountForm {
    constructor(config) {
        this.initialItemCount = config.initialItemCount || 0;
        this.products = [];
        this.itemIndex = this.initialItemCount;
        this.init();
    }

    init() {
        this.setupEventListeners();
        this.setDefaultCountDate();

        const warehouseSelect = $('[name="InventoryCount.WarehouseId"]');
        const warehouseId = warehouseSelect.val();
        if (warehouseId) {
            this.loadProducts(warehouseId);
        }

        // Initialize differences for any existing rows
        this.updateAllDifferences();
        this.updateAddButtonVisibility();
    }

    setupEventListeners() {
        const self = this;

        // Warehouse change -> load products and clear items
        $(document).on('change', '[name="InventoryCount.WarehouseId"]', function () {
            const warehouseId = $(this).val();
            self.clearInventoryItems();
            if (warehouseId) {
                self.loadProducts(warehouseId);
            } else {
                self.products = [];
            }
        });

        // Add item button
        $('#addInventoryItemBtn').on('click', function () {
            self.addInventoryItem();
        });

        // Remove item button
        $(document).on('click', '.remove-inventory-item-btn', function () {
            self.removeInventoryItem($(this));
        });

        // Product change in a row
        $(document).on('change', '.product-select', function () {
            self.handleProductChange($(this));
        });

        // Actual quantity change -> update difference
        $(document).on('input change', '.actual-qty', function () {
            const row = $(this).closest('.field-row');
            self.updateDifference(row);
        });
    }

    setDefaultCountDate() {
        const $dateInput = $('[name="InventoryCount.CountDate"]');
        if ($dateInput.length && !$dateInput.val()) {
            const today = new Date().toISOString().split('T')[0];
            $dateInput.val(today);
        }
    }

    loadProducts(warehouseId) {
        const self = this;

        $.ajax({
            url: '/api/Products',
            type: 'GET',
            data: { warehouseId: warehouseId },
            success: function (response) {
                if (response && response.success && response.data) {
                    self.products = response.data || [];
                    self.refreshAllProductSelects();
                } else {
                    self.products = [];
                    self.refreshAllProductSelects();
                }
            },
            error: function () {
                self.products = [];
                self.refreshAllProductSelects();
                if (typeof alert !== 'undefined' && alert.Error2) {
                    alert.Error2('Failed to load products for this warehouse.');
                } else {
                    window.alert('Failed to load products for this warehouse.');
                }
            }
        });
        this.updateAddButtonVisibility();
    }

    clearInventoryItems() {
        const rows = $('#inventoryItemsContainer .field-row').not('.field-header');
        if (rows.length > 0) {
            rows.remove();
            this.itemIndex = 0;
        }
        this.updateAddButtonVisibility();
    }

    addInventoryItem() {
        if (!this.products || this.products.length === 0) {
            if (typeof alert !== 'undefined' && alert.Error2) {
                alert.Error2('Please select a warehouse with products first.');
            } else {
                window.alert('Please select a warehouse with products first.');
            }
            return;
        }
        // Limit maximum rows to number of products in this warehouse
        const currentRows = $('#inventoryItemsContainer .field-row').not('.field-header').length;
        if (this.products && currentRows >= this.products.length) {
            if (typeof alert !== 'undefined' && alert.Error2) {
                alert.Error2('You have already added all products for this warehouse.');
            } else {
                window.alert('You have already added all products for this warehouse.');
            }
            return;
        }

        // Check if there are any unselected products left
        const selectedIds = this.getSelectedProductIds();
        const availableProducts = this.products.filter(p => {
            const pid = p.ProductId || p.productId;
            return pid && !selectedIds.includes(String(pid));
        });

        if (availableProducts.length === 0) {
            if (typeof alert !== 'undefined' && alert.Error2) {
                alert.Error2('All products for this warehouse have already been added.');
            } else {
                window.alert('All products for this warehouse have already been added.');
            }
            return;
        }

        const template = $('#inventoryItemTemplate').clone();
        template.attr('id', '');
        template.show();
        template.attr('data-index', this.itemIndex);

        // Remove any cloned select2 containers/attributes from the template
        template.find('.select2-container').remove();
        template.find('select.product-select')
            .removeClass('select2-hidden-accessible')
            .removeAttr('data-select2-id')
            .removeAttr('tabindex')
            .removeAttr('aria-hidden');

        template.find('input, select').each((index, element) => {
            const $element = $(element);
            const name = $element.attr('name');
            if (name) {
                $element.attr('name', name.replace('INDEX', this.itemIndex));
            }
            const dataIndex = $element.attr('data-index');
            if (dataIndex === 'INDEX') {
                $element.attr('data-index', this.itemIndex);
            }
        });

        $('#inventoryItemsContainer').append(template);
        this.itemIndex++;

        // Populate products for this new row
        const $select = template.find('.product-select');
        this.populateProductSelect($select);
        this.updateProductOptionsVisibility();
        this.updateAddButtonVisibility();

        // Initialize difference value for the new row
        this.updateDifference(template);
    }

    removeInventoryItem($button) {
        const row = $button.closest('.field-row');
        row.remove();
        this.reindexInventoryItems();
        this.updateProductOptionsVisibility();
        this.updateAddButtonVisibility();
    }

    reindexInventoryItems() {
        $('#inventoryItemsContainer .field-row').not('.field-header').each((index, row) => {
            const $row = $(row);
            $row.attr('data-index', index);

            $row.find('input, select').each(function () {
                const $element = $(this);
                const name = $element.attr('name');
                if (name && name.includes('Items[')) {
                    const newName = name.replace(/Items\[\d+\]/, 'Items[' + index + ']');
                    $element.attr('name', newName);
                }
                const dataIndex = $element.attr('data-index');
                if (dataIndex && !isNaN(dataIndex)) {
                    $element.attr('data-index', index);
                }
            });
        });
        this.itemIndex = $('#inventoryItemsContainer .field-row').not('.field-header').length;
    }

    handleProductChange($select) {
        const productId = $select.val();
        const row = $select.closest('.field-row');

        if (!productId) {
            // If product is cleared, also clear system quantity
            row.find('.system-qty').val('');
            this.updateProductOptionsVisibility();
            return;
        }

        // Find product in loaded list (support PascalCase or camelCase)
        const product = this.products.find(p => {
            const pid = p.ProductId || p.productId;
            return String(pid) === String(productId);
        });

        if (product) {
            const availableQty = product.AvailableQuantity || product.availableQuantity || 0;
            // Only overwrite if we actually have inventory data for this product
            row.find('.system-qty').val(availableQty);
        }

        this.updateProductOptionsVisibility();
        this.updateDifference(row);
    }

    refreshAllProductSelects() {
        const self = this;
        // Only refresh selects inside the container, not the hidden template
        $('#inventoryItemsContainer .product-select').each(function () {
            self.populateProductSelect($(this));
        });
        this.updateProductOptionsVisibility();
        this.updateAddButtonVisibility();
    }

    populateProductSelect($select) {
        // Preferred source: explicit data-selected-product-id set by Razor for existing rows
        let currentValue = $select.data('selected-product-id');

        // Fallback: read current value BEFORE destroying select2 or emptying
        if (!currentValue) {
            currentValue = $select.val();
        }

        // If select2 is already initialized, get the value from select2
        if ($select.hasClass('select2-hidden-accessible')) {
            currentValue = $select.select2('val') || currentValue || $select.val();
            $select.select2('destroy');
        }

        $select.empty();

        // Add placeholder option so select2 shows the resource text instead of auto-selecting first product
        $select.append($('<option>', {
            value: '',
            text: $select.data('placeholder') || ''
        }));

        this.products.forEach(product => {
            const pid = product.ProductId || product.productId;
            const title = product.ProductTitle || product.productTitle || '';
            if (!pid) return;

            $select.append($('<option>', {
                value: pid,
                text: title
            }));
        });

        // Initialize select2 for this dropdown FIRST
        $select.select2({
            width: '100%',
            allowClear: true,
            placeholder: $select.data('placeholder') || ''
        });

        // THEN set the value using select2's API to ensure it's properly displayed
        if (currentValue) {
            $select.val(String(currentValue)).trigger('change');
        } else {
            $select.val('').trigger('change');
        }

        // Once we've applied the selection, clear the data-selected-product-id to avoid stale values
        $select.removeData('selected-product-id');
    }

    getSelectedProductIds() {
        const ids = [];
        $('.product-select').each(function () {
            const val = $(this).val();
            if (val) {
                ids.push(String(val));
            }
        });
        return ids;
    }

    updateProductOptionsVisibility() {
        const selectedIds = this.getSelectedProductIds();

        $('.product-select').each(function () {
            const $select = $(this);
            const currentVal = $select.val();

            $select.find('option').each(function () {
                const $option = $(this);
                const val = $option.val();
                if (!val) return; // skip placeholder

                if (val !== currentVal && selectedIds.includes(String(val))) {
                    $option.prop('disabled', true).hide();
                } else {
                    $option.prop('disabled', false).show();
                }
            });
        });
    }

    updateDifference(row) {
        const sys = parseFloat(row.find('.system-qty').val()) || 0;
        const actualRaw = row.find('.actual-qty').val();

        // If no actual value entered -> difference is 0
        if (actualRaw === '' || actualRaw === null || typeof actualRaw === 'undefined') {
            row.find('.difference-qty').val('0.00');
            return;
        }

        const act = parseFloat(actualRaw);
        const diff = sys - (isNaN(act) ? 0 : act);
        row.find('.difference-qty').val(diff.toFixed(2));
    }

    updateAllDifferences() {
        const self = this;
        $('#inventoryItemsContainer .field-row').not('.field-header').each(function () {
            self.updateDifference($(this));
        });
    }

    updateAddButtonVisibility() {
        const $btn = $('#addInventoryItemBtn');
        if (!$btn.length) return;

        // No products loaded -> hide
        if (!this.products || this.products.length === 0) {
            $btn.hide();
            return;
        }

        const currentRows = $('#inventoryItemsContainer .field-row').not('.field-header').length;
        if (this.products && currentRows >= this.products.length) {
            $btn.hide();
        } else {
            $btn.show();
        }
    }
}

// Auto-initialize when DOM is ready
$(document).ready(function () {
    if (typeof inventoryCountConfig !== 'undefined') {
        window.inventoryCountForm = new InventoryCountForm(inventoryCountConfig);
    }
});


