let ProductsDt;

$(document).ready(function () {
    generateDatatable();
})
function generateDatatable() {
    var template = "<'d-flex justify-content-between align-items-center my-dt-header 'Bf<'btn-clean'>>" +
        "<'overflow-x slim-scroll-w'tr>" +
        "<'d-flex justify-content-between align-items-center my-dt-footer'lpi>";

    if ($('#Products').length !== 0) {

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
        CategoriesDt = $('#Products').DataTable({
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
                url: '/Products/LoadDatatable',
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
                        let actionbtns = `
                        <a class="dropdown-item" href="/Products/Edit/${row.Id}"> Edit </a>
                        <a class="dropdown-item" href="/ProductSettings/Edit/${row.Id}"> Product Settings </a>
                        <a class="dropdown-item" href="/ProductPrices/Index/${row.Id}"> Manage Prices </a>
                        <a class="dropdown-item" onclick='DeleteProduct(${row.Id})'>Delete</a>
                        `;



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
                }, {
                    data: "Category",
                    title: "Category",
                    name: "co",
                },
                {
                    data: "Template",
                    title: "Template",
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
                    data: "Quantity",
                    title: "Quantity",
                    name: "co",
                }, {
                    data: "Available",
                    title: "Available",
                    name: "co",
                },
                {
                    data: "Reserved",
                    title: "Reserved",
                    name: "co",
                },
                {
                    data: "Sold",
                    title: "Sold",
                    name: "co",
                },
                {
                    data: "Damaged",
                    title: "Damaged",
                    name: "co",
                },
                {
                    data: "GroupPrices",
                    title: "GroupPrices",
                    name: "co",
                },

                {
                    data: "picture",
                    title: "picture",
                    name: "co",

                    render: function (data) {
                        if (data)
                            return `<img src="` + data + `?h=75&scale=both" class="img-fluid" />`;
                        return ``;

                    }
                },
                {
                    data: "DesignTemplatePDF",
                    title: "Design Template PDF",
                    name: "co",

                    render: function (data) {
                        if (data)
                            return `<a href="`+data+`" target="_blank" class="btn btn-dark small rounded">Template</a>`;
                        return ``;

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
            $('#Products thead tr:last th:eq(' + index + ') input')
                .on('keyup',
                    function (e) {
                        if (e.keyCode === 13) {
                            table.column($(this).parent().index() + ':visible').search(this.value).draw();
                        }
                    });

            $('#Products thead tr:last th:eq(' + index + ') input')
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
    $('#Products').DataTable().ajax.url('/Products/LoadDatatable?' + formData).load();
}

$('#Products_filter_frm').click(function (e) {
    e.preventDefault();
})

$('#Products_filter_btn').click(function (e) {
    e.preventDefault();
    let form = $('#Products_filter_frm').serialize();
    reloadIsReady(form);
})
function DeleteProduct(id) {
    swal({
        title: "Product will be deleted!",
        text: "Are you sure to proceed?",
        type: "warning",
        buttons: true,
        showCancelButton: true,
        cancelButtonColor: "#DD6B55",
        confirmButtonColor: "#DD6B55",
        confirmButtonText: "Remove it!",
        cancelButtonText: "I am not sure!",
        closeOnConfirm: false,
        closeOnCancel: false
    }).then((isConfirm) => {
        if (isConfirm) {
            $.ajax({
                type: "POST",
                url: `/Products/JsonDelete/${id}`,
                success: function (data) {
                    if (data == "Removed") {
                        swal("Product removed", "Product removed", "success");
                        $('#Products_filter_btn').click();

                    } else if (data == "Failed") {
                        swal("failed", "Product is not removed", "error");

                    }

                }
            });

        } else {
            swal("failed", "Product is not removed", "error");
        }
    });

}