class PurchaseReturnForm {
    constructor(config) {
        this.itemsCount = (config && config.itemsCount) ? parseInt(config.itemsCount, 10) : 0;
        this.removedRows = new Map();
        this.temporarilyRemovedRows = [];
        this.init();
    }

    init() {
        this.bindEvents();
        this.moveHiddenRemovedRowsToRemovedSection();
        this.recalcAll();
    }

    // ─── Move rows that were hidden in edit mode into the removedRows map ───────
    moveHiddenRemovedRowsToRemovedSection() {
        const self = this;
        $('#returnItemsBody tr[data-removed="true"]').each(function () {
            self.removeRow($(this), true);
        });
        self.closeAddItemDropdown();
    }

    // ─── Bind all events ────────────────────────────────────────────────────────
    bindEvents() {
        const self = this;

        // Recalc when returned quantity changes
        $(document).on('input change', '.returned-qty', function () {
            const $row = $(this).closest('.return-item-row');
            self.recalcRow($row);
            self.recalcTotals();
        });

        // Remove row
        $(document).on('click', '.remove-return-item', function (e) {
            e.preventDefault();
            const $row = $(this).closest('.return-item-row');
            self.removeRow($row);
        });

        // Restore row via button (if used elsewhere)
        $(document).on('click', '.restore-return-item', function (e) {
            e.preventDefault();
            const key = $(this).data('key');
            self.restoreRow(key);
        });

        // Show add-item dropdown
        $(document).on('click', '#showAddItemDropdown', function () {
            self.populateAddItemDropdown();
            $('#addItemDropdown').show();
            $(this).hide();
        });

        // Restore item from dropdown selection
        $(document).on('change', '#itemToAddSelect', function () {
            const key = $(this).val();
            if (key) {
                self.restoreRow(key);
                self.closeAddItemDropdown();
            }
        });

        // Form submit validation
        $('#purchaseReturnForm').on('submit', function (e) {
            if (!self.validateForm()) {
                e.preventDefault();
                e.stopImmediatePropagation();
                return;
            }
            self.prepareFormForSubmit();
        });

        // Also catch button clicks (some validators bypass submit event)
        $('#purchaseReturnForm').on('click', 'button[type="submit"], input[type="submit"]', function (e) {
            if (!self.validateForm()) {
                e.preventDefault();
                e.stopImmediatePropagation();
                self.restoreTemporarilyRemovedRows();
            }
        });
    }

    // ─── Helpers ────────────────────────────────────────────────────────────────
    parseNum(val) {
        const n = parseFloat(val);
        return isNaN(n) ? 0 : n;
    }

    formatMoney(val) {
        const n = this.parseNum(val);
        return n.toLocaleString(undefined, { minimumFractionDigits: 2, maximumFractionDigits: 2 });
    }

    getRowKey($row) {
        const $idInput = $row.find('input[name*="OriginalInvoiceItemId"]');
        return $idInput.val() || String($row.data('index'));
    }

    // ─── Recalc a single row ────────────────────────────────────────────────────
    recalcRow($row) {


        const available = parseInt($row.find('.available-qty').data('available'), 10) || 0;
        let qty = parseInt($row.find('.returned-qty').val(), 10) || 0;

        // Clamp
        if (qty < 0) qty = 0;
        if (qty > available) qty = available;
        $row.find('.returned-qty').val(qty);

        const unitPrice = this.parseNum($row.find('.unit-price').val());
        const taxRate = this.parseNum($row.find('.tax-rate').val());
        const discountRate = this.parseNum($row.find('.discount-rate').val());
        const discountType = parseInt($row.find('.discount-type').val(), 10) || 0;
        const isTaxIncluded = String($row.find('.is-tax-included').val()).toLowerCase() === 'true';

        // ── Subtotal & Tax (mirrors PurchaseReturnService.CalculateItemTotals) ──
        let subTotal, taxAmount;
        if (isTaxIncluded && taxRate > 0) {
            const gross = unitPrice * qty;
            const rate = taxRate / 100.0;
            subTotal = gross / (1 + rate);
            taxAmount = gross - subTotal;
        } else {
            subTotal = unitPrice * qty;
            taxAmount = subTotal * (taxRate / 100.0);
        }
        subTotal = Math.round(subTotal * 100) / 100;
        taxAmount = Math.round(taxAmount * 100) / 100;

        // ── Discount (DiscountType: 0 = Percentage, else = Fixed Amount) ────────
        let discountAmount = discountType === 0
            ? Math.round(subTotal * (discountRate / 100.0) * 100) / 100
            : Math.round(discountRate * 100) / 100;

        const total = Math.round((subTotal + taxAmount - discountAmount) * 100) / 100;

        // Write hidden inputs (sent to server)
        $row.find('.line-subtotal').val(subTotal);
        $row.find('.line-tax').val(taxAmount);
        $row.find('.line-discount').val(discountAmount);
        $row.find('.line-total').val(total);

        // Update visible text cells
        $row.find('.line-subtotal-text').text(this.formatMoney(subTotal));
        $row.find('.line-tax-text').text(this.formatMoney(taxAmount));
        $row.find('.line-discount-text').text(this.formatMoney(discountAmount));
        $row.find('.line-total-text').text(this.formatMoney(total));

        // Inline qty error
        const $err = $row.find('.qty-error');

        if (qty <= 0) {
            $err.text('من فضلك أدخل كمية أكبر من صفر').removeClass('d-none');
            $row.find('.returned-qty').addClass('is-invalid');
        }
        else if (qty > available) {
            $err.text('الكمية أكبر من المتاح').removeClass('d-none');
            $row.find('.returned-qty').addClass('is-invalid');
        }
        else {
            $err.text('').addClass('d-none');
            $row.find('.returned-qty').removeClass('is-invalid');
        }
    }

    // ─── Recalc all rows then totals ────────────────────────────────────────────
    recalcAll() {
        const self = this;
        $('#returnItemsBody .return-item-row').each(function () {
            self.recalcRow($(this));
        });
        this.recalcTotals();
    }

    // ─── Recalc summary totals ──────────────────────────────────────────────────
    recalcTotals() {
        let subTotal = 0, tax = 0, discount = 0, net = 0;

        $('#returnItemsBody .return-item-row').each(function () {
            const $row = $(this);
            if ($row.data('removed') === true) return;

            const qty = parseInt($row.find('.returned-qty').val(), 10) || 0;
            if (qty <= 0) return;

            subTotal += parseFloat($row.find('.line-subtotal').val()) || 0;
            tax += parseFloat($row.find('.line-tax').val()) || 0;
            discount += parseFloat($row.find('.line-discount').val()) || 0;
            net += parseFloat($row.find('.line-total').val()) || 0;
        });

        subTotal = Math.round(subTotal * 100) / 100;
        tax = Math.round(tax * 100) / 100;
        discount = Math.round(discount * 100) / 100;
        net = Math.round(net * 100) / 100;

        // Update display (same IDs as PurchaseInvoice for consistency)
        $('#piSubTotalText').text(this.formatMoney(subTotal));
        $('#piTotalTaxText').text(this.formatMoney(tax));
        $('#piTotalDiscountText').text(this.formatMoney(discount));
        $('#piNetTotalText').text(this.formatMoney(net));

        // Update hidden inputs
        $('#piSubTotal').val(subTotal);
        $('#piTotalTax').val(tax);
        $('#piTotalDiscount').val(discount);
        $('#piNetTotal').val(net);
    }

    // ─── Remove a row (move to removedRows map) ─────────────────────────────────
    removeRow($row, skipDetach = false) {
        const key = this.getRowKey($row);
        if (!key || this.removedRows.has(key)) return;

        // Zero out qty and recalc before hiding
        $row.data('removed', true);
        $row.find('.returned-qty').val(0);
        this.recalcRow($row);
        this.disableRowInputs($row);

        if (skipDetach) {
            $row.hide();
            this.removedRows.set(key, $row);
        } else {
            this.removedRows.set(key, $row.detach());
        }

        this.updateRemovedItemsSummary();
        $('#removedItemsSection').show();
        this.recalcTotals();
        this.renumberMainRows();
    }

    // ─── Restore a row back into the table ──────────────────────────────────────
    restoreRow(key) {
        if (!key) return;
        const $row = this.removedRows.get(String(key));
        if (!$row) return;

        $row.data('removed', false);
        this.enableRowInputs($row);
        $row.show();
        $('#returnItemsBody').append($row);
        this.removedRows.delete(String(key));

        if (this.removedRows.size === 0) {
            $('#removedItemsSection').hide();
        } else {
            this.updateRemovedItemsSummary();
        }

        this.recalcRow($row);
        this.recalcTotals();
        this.renumberMainRows();
    }

    // ─── Enable / disable row inputs ────────────────────────────────────────────
    disableRowInputs($row) {
        $row.find('input:not([type="hidden"]), select, textarea').prop('disabled', true);
    }

    enableRowInputs($row) {
        $row.find('input:not([type="hidden"]), select, textarea').prop('disabled', false);
    }

    // ─── Renumber visible rows ───────────────────────────────────────────────────
    renumberMainRows() {
        $('#returnItemsBody .return-item-row:visible').each(function (i) {
            $(this).find('td').first().text(i + 1);
        });
    }

    // ─── Populate the "add back" dropdown ───────────────────────────────────────
    populateAddItemDropdown() {
        const $select = $('#itemToAddSelect');
        $select.empty().append('<option value="">-- Select --</option>');
        this.removedRows.forEach(($row, key) => {
            const name = $row.find('.fw-semibold').first().text().trim();
            const unit = $row.find('.available-qty').parent().text().trim();
            $select.append(`<option value="${key}">${name} (${unit})</option>`);
        });
    }

    closeAddItemDropdown() {
        $('#addItemDropdown').hide();
        $('#showAddItemDropdown').show();
        $('#itemToAddSelect').val('');
    }

    // ─── Removed items summary text ─────────────────────────────────────────────
    updateRemovedItemsSummary() {
        const count = this.removedRows.size;
        const $summary = $('#removedItemsSummary');

        if (count === 0) {
            $summary.text('');
            return;
        }

        const items = Array.from(this.removedRows.values()).map($row => {
            const name = $row.find('.fw-semibold').first().text().trim();
            const unit = $row.find('.available-qty').parent().text().trim();
            return `${name} (${unit})`;
        });

        $summary.html(`<strong>${resources.selectItemsToAddToReturn} `);
    }

    // ─── Validation ─────────────────────────────────────────────────────────────
    validateForm() {
        let anySelected = false;
        let hasInvalid = false;

        $('#returnItemsBody .return-item-row').each(function () {
            const $row = $(this);
            if ($row.data('removed') === true) return;

            const qty = parseFloat($row.find('.returned-qty').val()) || 0;
            const available = parseFloat($row.find('.available-qty').data('available')) || 0;

            const $err = $row.find('.qty-error');

            if (qty > 0) anySelected = true;

            if (qty <= 0) {
                $err.text('الكمية يجب أن تكون أكبر من صفر').removeClass('d-none');
                $row.find('.returned-qty').addClass('is-invalid');
                hasInvalid = true;
            }
            else if (qty > available) {
                $err.text('الكمية لا يمكن أن تتجاوز المتاح').removeClass('d-none');
                $row.find('.returned-qty').addClass('is-invalid');
                hasInvalid = true;
            }
        });

        if (hasInvalid) {
            toastr.error('يرجى تصحيح الكميات غير الصحيحة');
            return false;
        }

        if (!anySelected) {
            toastr.warning('يجب اختيار صنف واحد على الأقل لإرجاعه');
            return false;
        }

        return true;
    }

    // ─── Before submit: detach zero-qty rows so they are not posted ─────────────
    prepareFormForSubmit() {
        this.temporarilyRemovedRows = [];

        $('#returnItemsBody .return-item-row').each((_, el) => {
            const $row = $(el);
            const qty = parseInt($row.find('.returned-qty').val(), 10) || 0;
            const removed = $row.data('removed') === true;

            if (qty === 0 || removed) {
                $row.detach();
                this.temporarilyRemovedRows.push($row);
            }
        });
    }

    // ─── Restore rows that were temporarily removed on validation failure ────────
    restoreTemporarilyRemovedRows() {
        if (!this.temporarilyRemovedRows || !this.temporarilyRemovedRows.length) return;
        this.temporarilyRemovedRows.forEach($row => $('#returnItemsBody').append($row));
        this.temporarilyRemovedRows = [];
    }
}

// ─── Bootstrap ──────────────────────────────────────────────────────────────────
$(document).ready(function () {
    window.purchaseReturnForm = new PurchaseReturnForm(window.PurchaseReturnConfig || {});
});