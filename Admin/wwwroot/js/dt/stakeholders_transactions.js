

let stakeholdersTransactionsDt;

$(document).ready(function () {

    var template = "<'d-flex justify-content-between align-items-center my-dt-header 'Bf<'btn-clean'>>" +
        "<'overflow-x slim-scroll-w'tr>" +
        "<'d-flex justify-content-between align-items-center my-dt-footer'lpi>";

    if ($('#stakeholders_transactions_dt').length !== 0) {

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
        stakeholdersTransactionsDt = $('#stakeholders_transactions_dt').DataTable({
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
                url: `/ManageStakeholders/LoadStakeholderTransactions/${userId}`,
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
                            actionbtns += `<a class="dropdown-item" href="/ManageStakeholders/Edit/${userId}/${data}"> Edit </a>`;

                            if (isAdmin) {
                                actionbtns += `<a class="dropdown-item" onclick='ApproveRow("/ManageStakeholders/Approved?id=${data}")'>Approve </a>`;
                                actionbtns += `<a class="dropdown-item" onclick='CancelRow("/ManageStakeholders/Canceled?id=${data}")'>Cancel </a>`;
                            }
                            actionbtns += `<a class="dropdown-item" onclick='DeleteRow("/ManageStakeholders/JsonDelete?id=${data}")'>Delete </a>`;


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
                    },
                },
                {
                    data: "Amount",
                    title: "Amount",
                    name: "co",
                },
                {
                    data: "Reason",
                    title: "Reason",
                    name: "co",
                },

                {
                    data: "UpdatedBy",
                    title: "Updated By",
                    name: "co",
                },

                {
                    data: "Transactiontype",
                    title: "Transaction type",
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
                },
                {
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
                    name: "gt",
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
                    name: "gt",
                },

            ]
        });

        stakeholdersTransactionsDt.columns().every(function (index) {
            $('#stakeholders_transactions_dt thead tr:last th:eq(' + index + ') input')
                .on('keyup',
                    function (e) {
                        if (e.keyCode === 13) {
                            table.column($(this).parent().index() + ':visible').search(this.value).draw();
                        }
                    });

            $('#stakeholders_transactions_dt thead tr:last th:eq(' + index + ') input')
                .on('blur',
                    function () {
                        table.column($(this).parent().index() + ':visible').search(this.value).draw();
                    });
            if ($(".btn.my_btn.btn-clean").length > 0) {
                $("div.btn-clean").html($(".btn.my_btn.btn-clean"));
            }
        });
    }
})



function reloadIsReady(formData) {
    $('#stakeholders_transactions_dt').DataTable().ajax.url(`/ManageStakeholders/LoadStakeholderTransactions/${userId}?${formData}`).load();
}

$('#stake_filter_frm').click(function (e) {
    e.preventDefault();
})

$('#stake_filter_btn').click(function (e) {
    e.preventDefault();
    let form = $('#stake_filter_frm').serialize();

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
