let ExpensesDt;
let expensesParams = !isAdmin ? `?salesId=${salesId}&` : `?`;
let expensesTableUrl = `/Expense/LoadDatatable${expensesParams}`;
$(document).ready(function () {
    generateDatatable();
})
function generateDatatable() {
    var template = "<'d-flex justify-content-between align-items-center my-dt-header 'Bf<'btn-clean'>>" +
        "<'overflow-x slim-scroll-w'tr>" +
        "<'d-flex justify-content-between align-items-center my-dt-footer'lpi>";

    if ($('#Expenses').length !== 0) {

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
        CategoriesDt = $('#Expenses').DataTable({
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
                url: expensesTableUrl,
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
                        if (row.Status.Key == requestStatusEnum.Pending) {
                            actionbtns += `<a class="dropdown-item" href="/Expense/Edit/${row.Id}"> Edit </a>`;
                            if (isAdmin) {
                                actionbtns += `<a class="dropdown-item" onclick='ApproveRow(${row.Id})'>Approve </a>`;
                                actionbtns += `<a class="dropdown-item" onclick='CancelRow("/Expense/Canceled/${row.Id}")'>Cancel </a>`;
                            }
                            actionbtns += `<a class="dropdown-item" onclick='DeleteRow("/Expense/JsonDelete/${row.Id}")'>Delete </a>`;


                            return `<div class="dropdown data-table-dropdown">
                                    <button type="button" class="btn btn-sm btn-secondary btn-sm dropdown-toggle" data-toggle="dropdown"
                                            aria-haspopup="true" aria-expanded="false">
                                        Action
                                    </button>
                                    <div class="dropdown-menu dropdown-menu-right">
                                        ${actionbtns}
                                    </div>
                                </div>`;
                        } else return ``;

                    }
                },
                {
                    data: "Sales",
                    title: "Sales",
                    name: "co"
                },
                {
                    data: "Reason",
                    title: "Reason",
                    name: "co",
                }, {
                    data: "Amount",
                    title: "Amount",
                    name: "co",
                },


                {
                    data: "TransactionType",
                    title: "Treasury Transaction Type ",
                    name: "co",
                    render: function (data, type, row) {
                        let badgeColor = 'badge-dark';
                        if (data.Key == TreasuryTransactionTypeEnum.Credit) {
                            badgeColor = 'badge-success';
                        } else if (data.Key == TreasuryTransactionTypeEnum.Debit) {
                            badgeColor = 'badge-warning';

                        }
                        return `<span class="badge ${badgeColor} p-2 rounded">${data.Value}</span>`
                    },
                }, {
                    data: "Status",
                    title: "Status",
                    name: "co",
                    render: function (data, type, row) {
                        let badgeColor = 'badge-dark';
                        if (data.Key == requestStatusEnum.Pending) {
                            badgeColor = 'badge-secondary';
                        } else if (data.Key == requestStatusEnum.Approved) {
                            badgeColor = 'badge-info';

                        } else if (data.Key == requestStatusEnum.Canceled) {
                            badgeColor = 'badge-danger';
                        }
                        return ` <span class="badge ${badgeColor} p-2 rounded">${data.Value}</span>`
                    },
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
            $('#Expenses thead tr:last th:eq(' + index + ') input')
                .on('keyup',
                    function (e) {
                        if (e.keyCode === 13) {
                            table.column($(this).parent().index() + ':visible').search(this.value).draw();
                        }
                    });

            $('#Expenses thead tr:last th:eq(' + index + ') input')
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

function ApproveRow(id) {
    swal({
        title: "You will approve on this item!",
        text: "Are you sure to proceed?",
        type: "success",
        buttons: true,
        showCancelButton: true,
        cancelButtonColor: "#DD6B55",
        confirmButtonColor: "#DD6B55",
        confirmButtonText: "Approve My Item!",
        cancelButtonText: "I am not sure!",
        closeOnConfirm: false,
        closeOnCancel: false
    }).then((isConfirm) => {
        if (isConfirm) {
            $.ajax({
                type: "POST",
                url: `/Expense/Approved/${id}`,
                success: function (data) {
                    if (data.succeeded) {
                        swal("Sales Expense", "Sales Expense has been approved successfully", "success");

                        $('#expense_filter_btn').click();

                    } else if (data.error) {
                        swal("Error", data.error, "error");

                    }
                    else {
                        swal("Error", 'An error occurred', "error");

                    }

                }
            });

        }
    });

}

function reloadIsReady(formData) {
    $('#Expenses').DataTable().ajax.url(`${expensesTableUrl}${formData}`).load();
}

$('#exepense_filter_frm').click(function (e) {
    e.preventDefault();
})

$('#expense_filter_btn').click(function (e) {
    e.preventDefault();
    let form = $('#exepense_filter_frm').serialize();
    reloadIsReady(form);
})




// Set the selected option to null
$('#transactionTypeSelect option').removeAttr('selected');
$('input[name="Date"]').daterangepicker({
    locale: {
        format: "YYYY-MM-DD",
    },
    parentEl: '[class^="date__range--picker-"]',
});
$('input[name="Date"]').val('');
