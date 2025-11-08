// WarehouseTransferForm.js
class WarehouseTransferForm {
    constructor(config) {
        this.resources = config.resources;
        this.transferItemIndex = config.initialItemCount || 0;
        this.init();
    }

    init() {
        this.updateWarehouseHeaders();
        this.setupEventListeners();
        this.setDefaultTransferDate();
        this.updateWarehouseOptions();
        this.initializeExistingItems();
    }

    updateWarehouseHeaders() {
        const sourceSelect = $('[name="WarehouseTransfer.SourceId"]');
        const destinationSelect = $('[name="WarehouseTransfer.DestinationId"]');

        const sourceText = sourceSelect.find('option:selected').text();
        const destinationText = destinationSelect.find('option:selected').text();

        const sourceHeader = $('.warehouse-source-name');
        if (sourceText && sourceSelect.val()) {
            sourceHeader.text(`(${sourceText})`).removeClass('d-none');
        } else {
            sourceHeader.text('{src-warehouse-name}').addClass('d-none');
        }

        const destHeader = $('.warehouse-dest-name');
        if (destinationText && destinationSelect.val()) {
            destHeader.text(`(${destinationText})`).removeClass('d-none');
        } else {
            destHeader.text('{dest-warehouse-name}').addClass('d-none');
        }
    }

    setupEventListeners() {
        const self = this;

        $('[name="WarehouseTransfer.SourceId"], [name="WarehouseTransfer.DestinationId"]').change(function () {
            self.updateWarehouseHeaders();
            self.clearTransferItems();
        });

        $(document).on('change', '.product-select', function () {
            self.handleProductChange($(this));
        });

        $('#addTransferItemBtn').click(function () {
            self.addTransferItem();
        });

        $(document).on('click', '.remove-transfer-item-btn', function () {
            self.removeTransferItem($(this));
        });

        $('#formValidationExamples').submit(function (e) {
            return self.validateForm(e);
        });

        $('input, select, textarea').on('input change', function () {
            $(this).removeClass('is-invalid');
        });

        $('#sourceWarehouse, #destinationWarehouse').change(function () {
            self.updateWarehouseOptions();
        });
    }

    setDefaultTransferDate() {
        if (!$('#transferDate').val()) {
            const today = new Date().toISOString().split('T')[0];
            $('#transferDate').val(today);
        }
    }

    handleProductChange($select) {
        const selectedOption = $select.find('option:selected');
        const unit = selectedOption.data('unit') || '';
        const row = $select.closest('.field-row');
        row.find('input[name$=".Unit"]').val(unit);

        const productId = $select.val();
        const sourceWarehouseId = $('[name="WarehouseTransfer.SourceId"]').val();
        const destinationWarehouseId = $('[name="WarehouseTransfer.DestinationId"]').val();

        if (!productId || !sourceWarehouseId || !destinationWarehouseId) {
            row.find('.source-qty').val('');
            row.find('.dest-qty').val('');
            return;
        }

        $.ajax({
            url: '/api/Inventories/GetByWarehouseId',
            type: 'GET',
            data: {
                SourceWarehouseId: sourceWarehouseId,
                DestinationWarehouseId: destinationWarehouseId,
                ProductId: productId
            },
            success: function (response) {
                if (response && response.success && response.data) {
                    row.find('.source-qty').val(response.data.sourceQuantity);
                    row.find('.dest-qty').val(response.data.destinationQuantity);
                } else {
                    row.find('.source-qty').val(0);
                    row.find('.dest-qty').val(0);
                }
            },
            error: function () {
                row.find('.source-qty').val('');
                row.find('.dest-qty').val('');
                alert('Error fetching warehouse quantities.');
            }
        });
    }

    addTransferItem() {
        const template = $('#transferItemTemplate').clone();
        template.attr('id', '');
        template.show();
        template.attr('data-index', this.transferItemIndex);

        template.find('input, select').each((index, element) => {
            const $element = $(element);
            const name = $element.attr('name');
            if (name) {
                $element.attr('name', name.replace('INDEX', this.transferItemIndex));
            }
            const dataIndex = $element.attr('data-index');
            if (dataIndex === 'INDEX') {
                $element.attr('data-index', this.transferItemIndex);
            }
        });

        $('#transferItemsContainer').append(template);
        this.transferItemIndex++;
    }

    removeTransferItem($button) {
        const row = $button.closest('.field-row');
        const self = this;

        alert.DeleteConfirmation(function (result) {
            row.remove();
            self.reindexTransferItems();

            Swal.fire({
                title: "تم الحذف!",
                text: "تم حذف المنتج من قائمة النقل",
                icon: "success",
                timer: 2000,
                showConfirmButton: false
            });
        });
    }

    clearTransferItems() {
        const rows = $('#transferItemsContainer .field-row').not('.field-header');

        if (rows.length > 0) {
            rows.remove();
            this.transferItemIndex = 0;

            const alertDiv = $(`<div class="alert alert-info" role="alert"><i class="fas fa-info-circle"></i> ${this.resources.restItems} </div>`);
            $('#transferItemsSection .card-body').prepend(alertDiv);

            setTimeout(function () {
                alertDiv.fadeOut(function () {
                    $(this).remove();
                });
            }, 3000);
        }
    }

    reindexTransferItems() {
        $('#transferItemsContainer .field-row').not('.field-header').each(function (index) {
            $(this).attr('data-index', index);
            $(this).find('input, select').each(function () {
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
        this.transferItemIndex = $('#transferItemsContainer .field-row').not('.field-header').length;
    }

    updateWarehouseOptions() {
        const sourceId = $('#sourceWarehouse').val();
        const destinationId = $('#destinationWarehouse').val();

        $('#destinationWarehouse option').each(function () {
            if ($(this).val() && $(this).val() === sourceId) {
                $(this).prop('disabled', true);
            } else {
                $(this).prop('disabled', false);
            }
        });

        $('#sourceWarehouse option').each(function () {
            if ($(this).val() && $(this).val() === destinationId) {
                $(this).prop('disabled', true);
            } else {
                $(this).prop('disabled', false);
            }
        });

        if ($('.selectpicker').length) {
            $('.selectpicker').selectpicker('refresh');
        }
    }

    validateForm(e) {
        let isValid = true;

        $('.is-invalid').removeClass('is-invalid');
        $('.alert-danger').remove();

        const requiredFields = [
            { field: 'WarehouseTransfer.SourceId', name: 'Source Warehouse' },
            { field: 'WarehouseTransfer.DestinationId', name: 'Destination Warehouse' }
        ];

        const missingFields = [];

        requiredFields.forEach((item) => {
            const input = $('[name="' + item.field + '"]');
            if (!input.val() || input.val() === '') {
                input.addClass('is-invalid');
                missingFields.push(item.name);
                isValid = false;
            }
        });

        const sourceId = $('[name="WarehouseTransfer.SourceId"]').val();
        const destinationId = $('[name="WarehouseTransfer.DestinationId"]').val();

        if (sourceId && destinationId && sourceId === destinationId) {
            $('[name="WarehouseTransfer.SourceId"], [name="WarehouseTransfer.DestinationId"]').addClass('is-invalid');
            const errorDiv = $(`<div class="alert alert-danger" role="alert"><i class="fas fa-exclamation-triangle"></i> ${this.resources.warehousesMustBeDifferent}</div>`);
            $('.card-body form').prepend(errorDiv);
            isValid = false;
        }

        const itemRows = $('#transferItemsContainer .field-row').not('.field-header');
        if (itemRows.length === 0) {
            const errorDiv = $(`<div class="alert alert-danger" role="alert"><i class="fas fa-exclamation-triangle"></i> ${this.resources.selectOneProductAtLeast}</div>`);
            $('#transferItemsSection .card-body').prepend(errorDiv);
            isValid = false;
        } else {
            itemRows.each((index, row) => {
                const $row = $(row);
                const productSelect = $row.find('.product-select');
                const quantityInput = $row.find('input[name$=".Quantity"]');

                if (!productSelect.val()) {
                    productSelect.addClass('is-invalid');
                    isValid = false;
                }

                if (!quantityInput.val() || parseFloat(quantityInput.val()) <= 0) {
                    quantityInput.addClass('is-invalid');
                    isValid = false;
                }
            });

            if ($('.product-select.is-invalid').length > 0 || $('input[name$=".Quantity"].is-invalid').length > 0) {
                const errorDiv = $(`<div class="alert alert-danger" role="alert"><i class="fas fa-exclamation-triangle"></i> ${this.resources.enterValidQuantitiesForAllTransferItems}</div>`);
                $('#transferItemsSection .card-body').prepend(errorDiv);
            }
        }

        if (!isValid) {
            e.preventDefault();

            if (missingFields.length > 0) {
                let errorMessage = `<div class="alert alert-danger" role="alert"><i class="fas fa-exclamation-triangle"></i> <strong>${this.resources.completeRequiredFields}</strong><ul class="mb-0 mt-2">`;
                missingFields.forEach((field) => {
                    errorMessage += '<li>' + field + '</li>';
                });
                errorMessage += '</ul></div>';
                $('.card-body form').prepend(errorMessage);
            }

            const firstInvalid = $('.is-invalid').first();
            if (firstInvalid.length > 0) {
                $('html, body').animate({
                    scrollTop: firstInvalid.offset().top - 100
                }, 500);
                firstInvalid.focus();
            }

            setTimeout(function () {
                $('.alert-danger').fadeOut();
            }, 10000);
        }

        return isValid;
    }

    initializeExistingItems() {
        $('.product-select').each(function () {
            $(this).trigger('change');
        });

        if ($('.selectpicker').length) {
            $('.selectpicker').selectpicker({
                noneSelectedText: 'Please Select'
            });
        }
    }
}

// ✅ Auto-initialize when DOM is ready
$(document).ready(function () {
    // Check if config exists (set by Razor page)
    if (typeof warehouseTransferConfig !== 'undefined') {
        window.warehouseTransferForm = new WarehouseTransferForm(warehouseTransferConfig);
    }
});