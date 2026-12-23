// Admin panelinin ortak kodları: DataTables + AJAX işlemleri

const tableLanguage = {
    search: 'Ara:',
    lengthMenu: 'Sayfada _MENU_ kayıt',
    info: '_TOTAL_ kayıttan _START_ - _END_ arası',
    infoEmpty: 'Kayıt yok',
    infoFiltered: '(toplam _MAX_ kayıt)',
    zeroRecords: 'Eşleşen kayıt bulunamadı',
    emptyTable: 'Henüz kayıt yok',
    processing: 'Yükleniyor...',
    paginate: { first: '«', previous: '‹', next: '›', last: '»' }
};

// Server-side çalışan bir DataTable oluşturur.
// url      : JSON dönen List action'ı
// columns  : gösterilecek sütunlar
// order    : başlangıç sıralaması, örnek [[0, 'asc']]
// filters  : tablo dışındaki filtre alanlarının değerlerini dönen fonksiyon
function createTable(selector, url, columns, order, filters) {
    columns.forEach(function (column) {
        // Kendi render'ı olmayan sütunlarda HTML'i etkisizleştir (XSS koruması)
        if (!column.render) {
            column.render = DataTable.render.text();
        }
    });

    return new DataTable(selector, {
        serverSide: true,   // Sayfalama, arama ve sıralama sunucuda yapılır
        processing: true,
        searchDelay: 400,
        language: tableLanguage,
        columns: columns,
        order: order,
        ajax: {
            url: url,
            type: 'GET',
            data: function (d) {
                const sort = d.order[0];

                // DataTables'ın verisini C#'taki DataTableRequest sınıfına uydur
                return $.extend({
                    draw: d.draw,
                    start: d.start,
                    length: d.length,
                    search: d.search.value,
                    orderColumn: sort ? d.columns[sort.column].data : '',
                    orderDir: sort ? sort.dir : 'asc'
                }, filters ? filters() : {});
            },
            error: function () {
                showMessage(false, 'Liste yüklenemedi. Sayfayı yenileyin.');
            }
        }
    });
}

// Durum rozetini çizen sütun (statusText ve statusClass sunucudan gelir)
function statusColumn(title) {
    return {
        data: 'status',
        title: title,
        defaultContent: '',
        render: function (data, type, row) {
            return '<span class="badge ' + row.statusClass + '">' + row.statusText + '</span>';
        }
    };
}

// İşlem düğmelerinin olduğu sütun
function actionColumn(render) {
    return {
        data: null,
        title: 'İşlem',
        orderable: false,
        className: 'text-end text-nowrap',
        render: function (data, type, row) {
            return render(row);
        }
    };
}

function linkButton(url, text) {
    return '<a class="btn btn-sm btn-outline-primary ms-1" href="' + url + '">' + text + '</a>';
}

function postButton(url, text, style, question) {
    return '<button type="button" class="btn btn-sm btn-' + style + ' ms-1 js-post"' +
        ' data-url="' + url + '" data-question="' + question + '">' + text + '</button>';
}

// Tablodaki POST düğmeleri: SweetAlert onayı -> AJAX POST -> sonucu göster -> tabloyu yenile
$(document).on('click', '.js-post', function () {
    const button = $(this);
    const table = new DataTable(button.closest('table'));

    askConfirm(button.data('question')).then(function (confirmed) {
        if (!confirmed) {
            return;
        }

        $.post(button.data('url'), {
            __RequestVerificationToken: $('input[name="__RequestVerificationToken"]').first().val()
        }).done(function (result) {
            showMessage(result.success, result.message);
            table.ajax.reload(null, false); // Bulunduğumuz sayfada kal
        }).fail(function () {
            showMessage(false, 'İşlem tamamlanamadı. Sayfayı yenileyip yeniden deneyin.');
        });
    });
});
