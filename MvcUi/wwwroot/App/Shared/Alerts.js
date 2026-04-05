let alert = {
    DeleteConfirmation: function (callback) {
        Swal.fire({
            title: "هل انت متأكد؟ ",
            text: "لن تتمكن من الرجوع في هذا القرار!",
            icon: "warning",
            showCancelButton: true,
            confirmButtonColor: "#3085d6",
            cancelButtonColor: "#d33",
            confirmButtonText: "نعم, قم بالتنفيذ",
            cancelButtonText: "إلغاء",
        }).then((result) => {
            if (result.isConfirmed) {
                callback(result);
            }
        });
    },

    GenericConfirmation: function (options, callback) {
        Swal.fire({
            title: options.title || "هل انت متأكد؟",
            text: options.text || "لن تتمكن من الرجوع في هذا القرار!",
            icon: "warning",
            showCancelButton: true,
            confirmButtonColor: options.confirmButtonColor || "#3085d6",
            cancelButtonColor: options.cancelButtonColor || "#6c757d",
            confirmButtonText: options.confirmButtonText || "نعم, احذف",
            cancelButtonText: options.cancelButtonText || "إلغاء",
        }).then((result) => {
            if (result.isConfirmed) {
                callback(result);
            }
        });
    },


    ApproveConfirmation: function (callback) {
        Swal.fire({
            title: "تأكيد الموافقة",
            text: "هل تريد الموافقة علي جرد المخزون؟",
            icon: "question",
            showCancelButton: true,
            confirmButtonColor: "#28a745",
            cancelButtonColor: "#6c757d",
            confirmButtonText: "نعم, موافقة ",
            cancelButtonText: "إلغاء",
        }).then((result) => {
            if (result.isConfirmed) {
                callback(result);
            }
        });
    },



    ApproveSalesInvoiceConfirmation: function (callback) {
        Swal.fire({
            title: "تأكيد الموافقة",
            text: "هل تريد الموافقة علي فاتورة المبيعات؟",
            icon: "question",
            showCancelButton: true,
            confirmButtonColor: "#28a745",
            cancelButtonColor: "#6c757d",
            confirmButtonText: "نعم, موافقة ",
            cancelButtonText: "إلغاء",
        }).then((result) => {
            if (result.isConfirmed) {
                callback(result);
            }
        });
    },

    ApproveSQConfirmation: function (callback) {
        Swal.fire({
            title: "تأكيد الموافقة",
            text: "هل تريد الموافقة علي عرض السعر؟",
            icon: "question",
            showCancelButton: true,
            confirmButtonColor: "#28a745",
            cancelButtonColor: "#6c757d",
            confirmButtonText: "نعم, موافقة ",
            cancelButtonText: "إلغاء",
        }).then((result) => {
            if (result.isConfirmed) {
                callback(result);
            }
        });
    },


    ConvertToSalesInvoiceConfirmation: function (callback) {
        Swal.fire({
            title: "تأكيد فوترة عرض السعر",
            text: "سيتم تحويل عرض السعر إلى فاتورة ولا يمكن التراجع عن هذه العملية. هل ترغب في المتابعة؟",
            icon: "warning",
            showCancelButton: true,
            confirmButtonColor: "#0d6efd", // blue
            cancelButtonColor: "#6c757d",  // gray
            confirmButtonText: "نعم، متابعة",
            cancelButtonText: "إلغاء"
        }).then((result) => {
            if (result.isConfirmed) {
                callback(result);
            }
        });
    },

    ReceiveConfirmation: function (callback) {
        Swal.fire({
            title: "تأكيد الاستلام",
            text: "هل تريد تأكيد استلام هذا التحويل؟",
            icon: "question",
            showCancelButton: true,
            confirmButtonColor: "#28a745",
            cancelButtonColor: "#6c757d",
            confirmButtonText: "نعم, استلم التحويل",
            cancelButtonText: "إلغاء",
        }).then((result) => {
            if (result.isConfirmed) {
                callback(result);
            }
        });
    },



    Success: function (title, text) {
        Swal.fire({
            title: title,
            text: text,
            icon: "success"
        });
    },

    Success: function (title, text) {
        Swal.fire({
            title: title,
            text: text,
            icon: "success"
        });
    },

    Success2: function (titleText) {
        const Toast = Swal.mixin({
            toast: true,
            position: "top-end",
            showConfirmButton: false,
            timer: 3000,
            background: '#d4edda', // Light green background
            timerProgressBar: true,
            didOpen: (toast) => {
                toast.onmouseenter = Swal.stopTimer;
                toast.onmouseleave = Swal.resumeTimer;
            }
        });
        Toast.fire({
            icon: "success",
            title: titleText,
            iconColor: '#28a745' // Bootstrap success green
        });
    },



    Warning: function (titleText) {
        const Toast = Swal.mixin({
            toast: true,
            position: "top-end",
            showConfirmButton: false,
            timer: 3000,
            background: '#fff3cd', // Light yellow background
            timerProgressBar: true,
            didOpen: (toast) => {
                toast.onmouseenter = Swal.stopTimer;
                toast.onmouseleave = Swal.resumeTimer;
            }
        });
        Toast.fire({
            icon: "warning",
            title: titleText,
            iconColor: '#ffc107'
        });
    },


    //Success2: function (titleText) {
    //    const Toast = Swal.mixin({
    //        toast: true,
    //        position: "top-end",
    //        showConfirmButton: false,
    //        timer: 4000, // Increased timer for more attention
    //        timerProgressBar: true,
    //        background: '#d4edda', // Light green background
    //        color: '#155724', // Dark green text
    //        customClass: {
    //            container: 'swal-toast-container',
    //            popup: 'swal-success-toast',
    //            timerProgressBar: 'swal-success-progress'
    //        },
    //        didOpen: (toast) => {
    //            toast.onmouseenter = Swal.stopTimer;
    //            toast.onmouseleave = Swal.resumeTimer;
    //            // Set very high z-index to appear above everything
    //            toast.style.zIndex = '999999';
    //            // Add pulsing animation for attention
    //            toast.style.animation = 'pulse-green 0.6s ease-in-out';
    //        }
    //    });
    //    Toast.fire({
    //        icon: "success",
    //        title: titleText,
    //        iconColor: '#28a745' // Bootstrap success green
    //    });
    //},


    Error2: function (titleText) {
        const Toast = Swal.mixin({
            toast: true,
            position: "top-end",
            showConfirmButton: false,
            timer: 3000,
            background: '#f8d7da', // Light red background for error
            timerProgressBar: true,
            didOpen: (toast) => {
                toast.onmouseenter = Swal.stopTimer;
                toast.onmouseleave = Swal.resumeTimer;
            }
        });
        Toast.fire({
            icon: "error",
            title: titleText,
            iconColor: '#dc3545' // Red for error
        });
    },

    Error: function (title, text) {
        Swal.fire({
            title: title,
            text: text,
            icon: "error"
        });
    },



}


