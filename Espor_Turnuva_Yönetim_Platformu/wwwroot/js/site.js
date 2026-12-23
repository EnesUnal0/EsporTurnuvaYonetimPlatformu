// Public site ve Admin panelinin ortak kodları (jQuery + SweetAlert)

$(function () {
    // 1) Controller'dan gelen başarı / hata mesajını göster
    const notification = $('#notification');

    if (notification.length > 0) {
        showMessage(notification.data('type') === 'success', notification.data('message'));
    }

    // 2) data-confirm özelliği olan formları göndermeden önce onay iste
    $(document).on('submit', 'form[data-confirm]', function (event) {
        event.preventDefault();
        const form = this;

        askConfirm($(form).data('confirm')).then(function (confirmed) {
            if (confirmed) {
                // form.submit() bu olayı yeniden tetiklemez
                form.submit();
            }
        });
    });
});

function showMessage(success, message) {
    if (success) {
        Swal.fire({
            toast: true,
            position: 'top-end',
            icon: 'success',
            title: message,
            showConfirmButton: false,
            timer: 4000,
            timerProgressBar: true
        });
    } else {
        Swal.fire({ icon: 'error', text: message, confirmButtonText: 'Tamam' });
    }
}

function askConfirm(question) {
    return Swal.fire({
        icon: 'question',
        text: question,
        showCancelButton: true,
        confirmButtonText: 'Evet',
        cancelButtonText: 'Vazgeç'
    }).then(function (result) {
        return result.isConfirmed;
    });
}
