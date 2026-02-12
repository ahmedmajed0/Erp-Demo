$(document).ready(function () {
    const roleSelect = $('#roleSelect');
    if (roleSelect.length === 0) return;

    const selectedRoleId = roleSelect.data('selected-role-id') || roleSelect.val();

    $.ajax({
        url: '/api/OrganizationRoles',
        type: 'GET',
        success: function (response) {
            let roles = [];

            if (response && response.success && response.data) {
                roles = response.data;
            } else if (Array.isArray(response)) {
                roles = response;
            }

            roleSelect.find('option:not(:first)').remove();

            roles.forEach(function (r) {
                const id = r.Id || r.id;
                const name = r.Name || r.name;
                if (!id) return;

                const option = $('<option></option>')
                    .attr('value', id)
                    .text(name || '-');

                roleSelect.append(option);
            });

            if (selectedRoleId) {
                roleSelect.val(selectedRoleId).trigger('change');
            }
        },
        error: function () {
        }
    });
});
