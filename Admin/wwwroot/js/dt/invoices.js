let invoicesDt;

$(document).ready(function () {
    generateDatatable();
})
function generateDatatable() {
    var template = "<'d-flex justify-content-between align-items-center my-dt-header 'Bf<'btn-clean'>>" +
        "<'overflow-x slim-scroll-w'tr>" +
        "<'d-flex justify-content-between align-items-center my-dt-footer'lpi>";

    if ($('#invoices').length !== 0) {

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
        invoicesDt = $('#invoices').DataTable({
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
                url: '/Invoices/LoadDatatable',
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
                  
                        if (row.InvoiceStepValue == invoiceStepEnum.Draft) {
                            actionbtns = ` <a class="dropdown-item" href="/Invoices/Edit/${row.Id}"> Edit </a>`
                        }
                        let salesWithPublishInvoiceStatus = isSales && row.InvoiceStepValue == invoiceStepEnum.Published;

                        if (!salesWithPublishInvoiceStatus && (row.InvoiceStepValue == invoiceStepEnum.Submitted || row.InvoiceStepValue == invoiceStepEnum.Published || row.InvoiceStepValue == invoiceStepEnum.Completed || row.InvoiceStepValue == invoiceStepEnum.PartiallyCompleted || row.InvoiceStepValue == invoiceStepEnum.Canceled)) {
                            actionbtns += `<a class="dropdown-item"href="/Invoices/ManageInvoice/${row.Id}" > Manage Invoice </a>`
                        }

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
                    data: "InvoiceNumber",
                    title: "Invoice Number",
                    name: "co",
                },
                {
                    data: "PartnerName",
                    title: "Partner Name",
                    name: "co",
                },
                {
                    data: "WarehouseName",
                    title: "Warehouse Name",
                    name: "co",
                },
                {
                    data: "DeliveryDate",
                    title: "Delivery Date",
                    name: "co",
                },
                {
                    data: "InvoiceStatusName",
                    title: "Invoice Status",
                    name: "co",
                    render: function (data, type, row) {

                        return `<span class="badge badge-dark p-2 rounded">${data}</span>`
                    },
                },
                {
                    data: "InvoiceStepName",
                    title: "Invoice Step",
                    name: "co",
                    render: function (data, type, row) {

                        return ` <span class="badge badge-dark p-2 rounded">${data}</span>`
                    },
                },
                {
                    data: "InvoicePayTypeName",
                    title: "InvoicePayType",
                    name: "co",
                    render: function (data, type, row) {

                        return ` <span class="badge badge-dark p-2 rounded">${data}</span>`
                    },
                },
                {
                    data: "SubTotal",
                    title: "Sub Total",
                    name: "co",
                },
                {
                    data: "Discount",
                    title: "Discount",
                    name: "co",
                },
                {
                    data: "RemainingAmount",
                    title: "Remaining Amount",
                    name: "co",
                },
                {
                    data: "PaidAmount",
                    title: "Paid Amount",
                    name: "co",
                },
                {
                    data: "Total",
                    title: "Total",
                    name: "co",
                },
                {
                    data: "ReferenceInvoiceNumber",
                    title: "Reference InvoiceNumber",
                    name: "co",
                },
                {
                    data: "ItemsCount",
                    title: "Items Count",
                    name: "co",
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
                },
                {
                    data: "CreatedOnUtc",
                    title: "Created On Utc",
                    render: function (data, type, row) {
                        if (data)
                            return window.moment(data).format("DD/MM/YYYY hh:mm a");
                        else
                            return null;
                    },
                    name: "co",
                },
                {
                    data: "UpdatedOnUtc",
                    title: "Updated On Utc",
                    render: function (data, type, row) {
                        if (data)
                            return window.moment(data).format("DD/MM/YYYY hh:mm a");
                        else
                            return null;
                    },
                    name: "co",
                }

            ]
        });

        invoicesDt.columns().every(function (index) {
            $('#invoices thead tr:last th:eq(' + index + ') input')
                .on('keyup',
                    function (e) {
                        if (e.keyCode === 13) {
                            table.column($(this).parent().index() + ':visible').search(this.value).draw();
                        }
                    });

            $('#invoices thead tr:last th:eq(' + index + ') input')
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
    $('#invoices').DataTable().ajax.url('/Invoices/LoadDatatable?' + formData).load();
}

$('#invoices_filter_frm').click(function (e) {
    e.preventDefault();
})

$('#invoices_filter_btn').click(function (e) {
    e.preventDefault();
    let form = $('#invoices_filter_frm').serialize();
    reloadIsReady(form);
})
