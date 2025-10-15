let CategoriesDt;

$(document).ready(function () {
    generateDatatable();
})
function generateDatatable() {
    var template = "<'d-flex justify-content-between align-items-center my-dt-header 'Bf<'btn-clean'>>" +
        "<'overflow-x slim-scroll-w'tr>" +
        "<'d-flex justify-content-between align-items-center my-dt-footer'lpi>";

    if ($('#Categories').length !== 0) {

        function loadFinish(data) {
            $(".reload_table i").removeClass("fa-spin")
        }
        $.fn.dataTable.ext.buttons.reload = {
            text: 'Reload',
            action: function (e, dt, node, config) {
                $(".reload_table i").addClass("fa-spin")
                dt.ajax.reload(loadFinish);
            }
        };
        CategoriesDt = $('#Categories').DataTable({
            language: {
                processing: "Loading Data...",
                zeroRecords: "No matching records found"
            },
            processing: true,
            serverSide: true,
            orderCellsTop: true,
            autoWidth: true,
            deferRender: true,
            lengthMenu: [50, 100, 1000],
            order: [[0, "desc"]],
            dom: template,
            buttons: [
                { extend: 'reload', className: 'btn my_btn btn-sm reload_table mx-2', exportOptions: { columns: [$('thead th:not(.noexport):not(:empty)')] }, text: '<i class="fa fa-refresh"></i>' },

            ],
            ajax: {
                type: "POST",
                url: '/Categories/LoadDatatable',
                contentType: "application/json; charset=utf-8",
                async: true,
                headers: {
                    "XSRF-TOKEN": document.querySelector('[name="__RequestVerificationToken"]').value
                },
                data: function (data) {
                    let additionalValues = [];
                    data.AdditionalValues = additionalValues;

                    return JSON.stringify(data);
                }
            },
            columns: [
                {
                    data: "Id",
                    name: "co",
                    render: function (data, type, row) {
                        let actionbtns = ``;

                        actionbtns = ` <a class="dropdown-item" href="/Categories/Edit/${row.Id}"> Edit </a>`




                        return `<div class="dropdown data-table-dropdown">
                                <button type="button" class="btn btn-sm btn-secondary btn-sm dropdown-toggle" data-toggle="dropdown"
                                        aria-haspopup="true" aria-expanded="false">
                                    Action
                                </button>
                                <div class="dropdown-menu dropdown-menu-right">
                                    ${actionbtns}
                                </div>
                            </div>`
                    },
                },
                {
                    data: "EnglishName",
                    title: "English Name",
                    name: "co",
                },
                {
                    data: "ArabicName",
                    title: "Arabic Name",
                    name: "co",
                },

                {
                    data: "picture",
                    title: "Picture",
                    name: "co",

                    render: function (data) {
                        if (data)
                            return `<img src="` + data + `?h=75&scale=both" class="img-fluid" />`;

                        return '';

                    }
                }, {
                    data: "displayorder",
                    title: "Display Order",
                    name: "co",
                },
                {
                    data: "Hidden",
                    title: "Hidden",
                    name: "co",
                    render: function (data) {
                        if (data) {
                            return '<input type="checkbox" checked disabled>';
                        } else {
                            return '<input type="checkbox" disabled>';
                        }
                    }
                },



                {
                    data: "CreatedByName",
                    title: "Created By",
                    name: "co",
                },
                {
                    data: "UpdatedByName",
                    title: "Updated By",
                    name: "co",
                }

            ]
        });

        CategoriesDt.columns().every(function (index) {
            $('#Categories thead tr:last th:eq(' + index + ') input')
                .on('keyup',
                    function (e) {
                        if (e.keyCode === 13) {
                            table.column($(this).parent().index() + ':visible').search(this.value).draw();
                        }
                    });

            $('#Categories thead tr:last th:eq(' + index + ') input')
                .on('blur',
                    function () {
                        table.column($(this).parent().index() + ':visible').search(this.value).draw();
                    });
            if ($(".btn.my_btn.btn-clean").length > 0) {
                $("div.btn-clean").html($(".btn.my_btn.btn-clean"));
            }
        });
    }
}


function reloadIsReady(formData) {
    $('#Categories').DataTable().ajax.url('/Categories/LoadDatatable?' + formData).load();
}

$('#Categories_filter_frm').click(function (e) {
    e.preventDefault();
})

$('#Categories_filter_btn').click(function (e) {
    e.preventDefault();
    let form = $('#Categories_filter_frm').serialize();
    reloadIsReady(form);
})
