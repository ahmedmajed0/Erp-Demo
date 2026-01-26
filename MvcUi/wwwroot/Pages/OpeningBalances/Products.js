class ProductsOpeningBalancesForm {
    constructor() {
        this.lineIndex = this.getInitialLineCount();
        this.init();
    }

    init() {
        this.initSelect2($('#productOpeningBalancesForm'));
        this.setupEventListeners();
        this.syncIndexInputs();
        this.updateDisabledProductsByWarehouse();
    }

    setupEventListeners() {
        const self = this;

        $('#addOpeningBalanceLineBtn').on('click', function () {
            if (!self.validateLastRow()) return;
            self.addLineRow();
        });

        $(document).on('click', '.remove-ob-line-btn', function () {
            self.removeLineRow($(this));
        });

        $(document).on('change', '#obItemsContainer select[name*="OpeningBalancesRequest.Items"][name$=".WarehouseId"]', function () {
            self.clearSelectValidation($(this));
            self.updateDisabledProductsByWarehouse();
        });

        $(document).on('change', '#obItemsContainer select[name*="OpeningBalancesRequest.Items"][name$=".ProductId"]', function () {
            self.clearSelectValidation($(this));
            self.updateDisabledProductsByWarehouse();
        });

        $(document).on('input', '#obItemsContainer input[name*="OpeningBalancesRequest.Items"][name$=".UnitCost"]', function () {
            self.clearInputValidation($(this));
        });

        $(document).on('input', '#obItemsContainer input[name*="OpeningBalancesRequest.Items"][name$=".Amount"]', function () {
            self.clearInputValidation($(this));
        });
    }

    getInitialLineCount() {
        const $rows = $('#obItemsContainer .ob-line-row');
        return $rows.length;
    }

    addLineRow() {
        const template = $('#obLineTemplate').clone();
        template.attr('id', '').show();
        template.attr('data-index', this.lineIndex);

        template.find('span.select2').remove();
        template.find('select.select2-hidden-accessible')
            .removeClass('select2-hidden-accessible')
            .removeAttr('data-select2-id')
            .removeAttr('tabindex')
            .removeAttr('aria-hidden');
        template.find('option[data-select2-id]').removeAttr('data-select2-id');

        template.find('input, select').each((idx, el) => {
            const $el = $(el);
            const name = $el.attr('name');
            if (name) $el.attr('name', name.replace(/INDEX/g, this.lineIndex));
        });

        $('#obItemsContainer').append(template);
        this.lineIndex++;

        this.initSelect2(template);

        this.updateDisabledProductsByWarehouse();
        this.syncIndexInputs();
    }

    removeLineRow($btn) {
        const $rows = $('#obItemsContainer .ob-line-row');
        if ($rows.length <= 1) {
            return;
        }

        $btn.closest('.ob-line-row').remove();
        this.reindexRows();
        this.updateDisabledProductsByWarehouse();
        this.syncIndexInputs();
    }

    reindexRows() {
        $('#obItemsContainer .ob-line-row').each((i, row) => {
            const $row = $(row);
            $row.attr('data-index', i);

            $row.find('input, select').each(function () {
                const $el = $(this);
                const name = $el.attr('name');
                if (name && name.includes('OpeningBalancesRequest.Items[')) {
                    const newName = name.replace(/OpeningBalancesRequest\.Items\[\d+\]/, 'OpeningBalancesRequest.Items[' + i + ']');
                    $el.attr('name', newName);
                }
            });
        });

        this.lineIndex = $('#obItemsContainer .ob-line-row').length;
    }

    syncIndexInputs() {
        const $form = $('#productOpeningBalancesForm');
        if ($form.length === 0) return;

        $form.find('input[name="OpeningBalancesRequest.Items.index"]').remove();

        $('#obItemsContainer .ob-line-row').each((i) => {
            $('<input>', {
                type: 'hidden',
                name: 'OpeningBalancesRequest.Items.index',
                value: i
            }).appendTo($form);
        });
    }

    validateLastRow() {
        const $rows = $('#obItemsContainer .ob-line-row');
        if ($rows.length === 0) return true;

        const $lastRow = $rows.last();
        const $warehouseSelect = $lastRow.find('select[name*="OpeningBalancesRequest.Items"][name$=".WarehouseId"]');
        const $productSelect = $lastRow.find('select[name*="OpeningBalancesRequest.Items"][name$=".ProductId"]');
        const $unitCostInput = $lastRow.find('input[name*="OpeningBalancesRequest.Items"][name$=".UnitCost"]');
        const $amountInput = $lastRow.find('input[name*="OpeningBalancesRequest.Items"][name$=".Amount"]');

        let isValid = true;

        const warehouseVal = ($warehouseSelect.val() || '').toString().trim();
        if (!warehouseVal) {
            this.markSelectInvalid($warehouseSelect);
            isValid = false;
        }

        const productVal = ($productSelect.val() || '').toString().trim();
        if (!productVal) {
            this.markSelectInvalid($productSelect);
            isValid = false;
        }

        const unitCostRaw = ($unitCostInput.val() || '').toString().trim();
        const unitCostVal = unitCostRaw === '' ? NaN : Number(unitCostRaw);
        if (!Number.isFinite(unitCostVal)) {
            this.markInputInvalid($unitCostInput);
            isValid = false;
        }

        const amountRaw = ($amountInput.val() || '').toString().trim();
        const amountVal = amountRaw === '' ? NaN : Number(amountRaw);
        if (!Number.isFinite(amountVal)) {
            this.markInputInvalid($amountInput);
            isValid = false;
        }

        if (warehouseVal && productVal) {
            const key = warehouseVal + '::' + productVal;
            const seen = new Set();

            $('#obItemsContainer .ob-line-row').each(function () {
                const $row = $(this);
                const w = ($row.find('select[name*="OpeningBalancesRequest.Items"][name$=".WarehouseId"]').val() || '').toString().trim();
                const p = ($row.find('select[name*="OpeningBalancesRequest.Items"][name$=".ProductId"]').val() || '').toString().trim();
                if (!w || !p) return;

                const k = w + '::' + p;
                if (seen.has(k)) return;
                seen.add(k);
            });

            const occurrences = Array.from($('#obItemsContainer .ob-line-row')).filter((row) => {
                const $row = $(row);
                const w = ($row.find('select[name*="OpeningBalancesRequest.Items"][name$=".WarehouseId"]').val() || '').toString().trim();
                const p = ($row.find('select[name*="OpeningBalancesRequest.Items"][name$=".ProductId"]').val() || '').toString().trim();
                return (w && p && (w + '::' + p) === key);
            }).length;

            if (occurrences > 1) {
                this.markSelectInvalid($warehouseSelect);
                this.markSelectInvalid($productSelect);
                isValid = false;
            }
        }

        if (!isValid) {
            const $firstInvalid = $lastRow.find('.input-validation-error').first();
            if ($firstInvalid.length) {
                $firstInvalid.trigger('focus');
            }
        }

        return isValid;
    }

    markInputInvalid($input) {
        if (!$input || $input.length === 0) return;
        $input.addClass('input-validation-error');
    }

    clearInputValidation($input) {
        if (!$input || $input.length === 0) return;
        $input.removeClass('input-validation-error');
    }

    markSelectInvalid($select) {
        if (!$select || $select.length === 0) return;
        $select.addClass('input-validation-error');

        const $selection = $select.next('.select2-container').find('.select2-selection');
        if ($selection.length) {
            $selection.addClass('input-validation-error');
        }
    }

    clearSelectValidation($select) {
        if (!$select || $select.length === 0) return;
        $select.removeClass('input-validation-error');

        const $selection = $select.next('.select2-container').find('.select2-selection');
        if ($selection.length) {
            $selection.removeClass('input-validation-error');
        }
    }

    updateDisabledProductsByWarehouse() {
        const $rows = $('#obItemsContainer .ob-line-row');
        if ($rows.length === 0) return;

        const usedByWarehouse = new Map();

        $rows.each(function () {
            const $row = $(this);
            const w = ($row.find('select[name*="OpeningBalancesRequest.Items"][name$=".WarehouseId"]').val() || '').toString();
            const p = ($row.find('select[name*="OpeningBalancesRequest.Items"][name$=".ProductId"]').val() || '').toString();
            if (!w || !p) return;

            if (!usedByWarehouse.has(w)) usedByWarehouse.set(w, new Set());
            usedByWarehouse.get(w).add(p);
        });

        $rows.each(function () {
            const $row = $(this);
            const $warehouse = $row.find('select[name*="OpeningBalancesRequest.Items"][name$=".WarehouseId"]');
            const $product = $row.find('select[name*="OpeningBalancesRequest.Items"][name$=".ProductId"]');

            const w = ($warehouse.val() || '').toString();
            const currentProductVal = ($product.val() || '').toString();

            const usedSet = usedByWarehouse.get(w) || new Set();

            $product.find('option').each(function () {
                const $opt = $(this);
                const optVal = ($opt.attr('value') || '').toString();
                if (!optVal) return;

                const shouldDisable = w && usedSet.has(optVal) && optVal !== currentProductVal;
                $opt.prop('disabled', shouldDisable);
            });

            if ($product.hasClass('select2-hidden-accessible')) {
                $product.trigger('change.select2');
            }
        });
    }

    initSelect2($root) {
        if (!$root || $root.length === 0) return;
        if (typeof $.fn.select2 !== 'function') return;

        const $selects = $root.find('select.select2').filter(function () {
            return $(this).closest('#obLineTemplate').length === 0;
        });
        if ($selects.length === 0) return;

        $selects.each(function () {
            const $s = $(this);
            const placeholder = $s.data('placeholder') || $s.find('option:first').text() || '';

            try {
                if ($s.hasClass('select2-hidden-accessible')) {
                    $s.select2('destroy');
                }
            } catch (e) {
                // ignore
            }

            $s.select2({
                placeholder: placeholder,
                width: '100%'
            });
        });
    }
}

$(document).ready(function () {
    new ProductsOpeningBalancesForm();
});
