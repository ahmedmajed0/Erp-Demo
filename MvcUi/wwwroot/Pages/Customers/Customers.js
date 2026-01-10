class CustomersFormHandler {
    constructor() {
        this.contactIndex = window.customerConfig?.initialContactCount || 0;
        this.addressIndex = window.customerConfig?.initialAddressCount || 0;
        this.bankAccountIndex = window.customerConfig?.initialBankAccountCount || 0;
        this.init();
    }

    init() {
        this.setupEventListeners();
        this.initializeBusinessCustomerToggle();
    }

    setupEventListeners() {
        // Add contact button
        $('#addContactBtn').on('click', () => {
            this.addContact();
        });

        // Add address button
        $('#addAddressBtn').on('click', () => {
            this.addAddress();
        });

        // Add bank account button
        $('#addBankAccountBtn').on('click', () => {
            this.addBankAccount();
        });

        // Remove buttons (using event delegation for dynamic elements)
        $(document).on('click', '.remove-contact-btn', (e) => {
            this.removeContact(e.target.closest('.remove-contact-btn'));
        });

        $(document).on('click', '.remove-address-btn', (e) => {
            this.removeAddress(e.target.closest('.remove-address-btn'));
        });

        $(document).on('click', '.remove-bank-account-btn', (e) => {
            this.removeBankAccount(e.target.closest('.remove-bank-account-btn'));
        });
    }

    initializeBusinessCustomerToggle() {
        const $toggle = $('#isBusinessCustomerToggle');
        const $businessSection = $('#businessInformationSection');
        const $hint = $('#customerTypeHint');

        // Handle toggle change
        $toggle.on('change', () => {
            const isBusinessCustomer = $toggle.is(':checked');
            
            if (isBusinessCustomer) {
                this.showBusinessSection();
            } else {
                this.hideBusinessSection();
            }
        });

        // Check initial state
        if ($toggle.is(':checked')) {
            this.showBusinessSection(false); // No animation on initial load
        }
    }

    showBusinessSection(animate = true) {
        const $businessSection = $('#businessInformationSection');
        const $hint = $('#customerTypeHint');

        if (animate) {
            $businessSection.removeClass('hide').addClass('show').show();
        } else {
            $businessSection.show();
        }

        $hint.removeClass('customer-type-individual').addClass('customer-type-business')
            .text('Business customer');
    }

    hideBusinessSection() {
        const $businessSection = $('#businessInformationSection');
        const $hint = $('#customerTypeHint');

        $businessSection.removeClass('show').addClass('hide');
        
        setTimeout(() => {
            if ($businessSection.hasClass('hide')) {
                $businessSection.hide();
            }
        }, 300);

        $hint.removeClass('customer-type-business').addClass('customer-type-individual')
            .text('Individual customer');
    }

    addContact() {
        const template = $('#contactTemplate').clone();
        const newIndex = this.contactIndex++;
        
        // Update all data-name attributes
        template.find('[data-name]').each((index, element) => {
            const $element = $(element);
            const name = $element.data('name').replace('INDEX', newIndex);
            $element.attr('name', name);
        });

        // Remove data-name attributes and show the template
        template.removeAttr('id').removeAttr('style').show();
        template.find('[data-name]').removeAttr('data-name');

        // Add to container
        $('#contactsContainer').append(template);

        // Initialize tooltips if needed
        this.initializeTooltips();
    }

    addAddress() {
        const template = $('#addressTemplate').clone();
        const newIndex = this.addressIndex++;
        
        // Update all data-name attributes
        template.find('[data-name]').each((index, element) => {
            const $element = $(element);
            const name = $element.data('name').replace('INDEX', newIndex);
            $element.attr('name', name);
        });

        // Remove data-name attributes and show the template
        template.removeAttr('id').removeAttr('style').show();
        template.find('[data-name]').removeAttr('data-name');

        // Add to container
        $('#addressesContainer').append(template);

        // Initialize tooltips if needed
        this.initializeTooltips();
    }

    addBankAccount() {
        const template = $('#bankAccountTemplate').clone();
        const newIndex = this.bankAccountIndex++;
        
        // Update all data-name attributes
        template.find('[data-name]').each((index, element) => {
            const $element = $(element);
            const name = $element.data('name').replace('INDEX', newIndex);
            $element.attr('name', name);
        });

        // Remove data-name attributes and show the template
        template.removeAttr('id').removeAttr('style').show();
        template.find('[data-name]').removeAttr('data-name');

        // Add to container
        $('#bankAccountsContainer').append(template);

        // Initialize tooltips if needed
        this.initializeTooltips();
    }

    removeContact(button) {
        if (confirm(window.customerConfig?.resources?.deleteConfirmation || 'Are you sure you want to delete this contact?')) {
            $(button).closest('.field-row').remove();
        }
    }

    removeAddress(button) {
        if (confirm(window.customerConfig?.resources?.deleteConfirmation || 'Are you sure you want to delete this address?')) {
            $(button).closest('.field-row').remove();
        }
    }

    removeBankAccount(button) {
        if (confirm(window.customerConfig?.resources?.deleteConfirmation || 'Are you sure you want to delete this bank account?')) {
            $(button).closest('.field-row').remove();
        }
    }

    initializeTooltips() {
        // Initialize tooltips if any are present
        const tooltipTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toggle="tooltip"]'));
        tooltipTriggerList.map(function (tooltipTriggerEl) {
            return new bootstrap.Tooltip(tooltipTriggerEl);
        });
    }

    // Form validation helper
    validateForm() {
        const form = $('#customerForm')[0];
        if (!form.checkValidity()) {
            form.reportValidity();
            return false;
        }
        return true;
    }

    // Show success message
    showSuccess(message) {
        if (window.alert && window.alert.Success) {
            window.alert.Success(message);
        } else {
            alert(message);
        }
    }

    // Show error message
    showError(message) {
        if (window.alert && window.alert.Error) {
            window.alert.Error(message);
        } else {
            alert(message);
        }
    }
}

// Initialize when DOM is ready
$(document).ready(function() {
    new CustomersFormHandler();
});
