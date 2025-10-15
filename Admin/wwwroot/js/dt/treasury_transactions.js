let treasuryTransactionsDt;

$(document).ready(function () {



    var template = "<'d-flex justify-content-between align-items-center my-dt-header 'Bf<'btn-clean'>>" +
        "<'overflow-x slim-scroll-w'tr>" +
        "<'d-flex justify-content-between align-items-center my-dt-footer'lpi>";

    if ($('#treasury_transactions_dt').length !== 0) {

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
        treasuryTransactionsDt = $('#treasury_transactions_dt').DataTable({
            language: {
                processing: "Loading Data...",
                zeroRecords: "No matching records found"
            },
            processing: true,
            serverSide: true,
            orderCellsTop: true,
            autoWidth: true,
            deferRender: true,
            lengthMenu: [25, 50, 100, 1000],
            order: [[0, "desc"]],
            dom: template,
            buttons: [
                { extend: 'reload', className: 'btn my_btn btn-sm reload_table mx-2', exportOptions: { columns: [$('thead th:not(.noexport):not(:empty)')] }, text: '<i class="fa fa-refresh"></i>' },

            ],
            ajax: {
                type: "POST",
                url: '/ManageTreasury/LoadTransactionsDatatable',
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
                    data: "CreatedBy",
                    title: "Created By",
                    name: "co",
                },
                {
                    data: "UpdatedBy",
                    title: "Updated By",
                    name: "co",
                },
                {
                    data: "Amount",
                    title: "Amount",
                    name: "co",
                },
                {
                    data: "LastBalance",
                    title: "Last Balance",
                    name: "co",
                },
               
                {
                    data: "TreasuryTransactionType",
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
                },  {
                    data: "TreasuryTransactionFrom",
                    title: "Treasury Transaction From ",
                    name: "co",
                    render: function (data, type, row) {
                        let badgeColor = 'badge-danger';
                        if (data.Key == TreasuryTransactionFromEnum.Others) {
                            badgeColor = 'badge-success';
                        } else if (data.Key == TreasuryTransactionFromEnum.Invoice) {
                            badgeColor = 'badge-warning';

                        } else if (data.Key == TreasuryTransactionFromEnum.SalesExpenses) {
                            badgeColor = 'badge-info';

                        } else if (data.Key == TreasuryTransactionFromEnum.Stakeholders) {
                            badgeColor = 'badge-dark';

                        }
                        return `<span class="badge ${badgeColor} p-2 rounded">${data.Value}</span>`
                    },
                },
              
                {
                    data: "Note",
                    title: "Note",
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

        treasuryTransactionsDt.columns().every(function (index) {
            $('#treasury_transactions_dt thead tr:last th:eq(' + index + ') input')
                .on('keyup',
                    function (e) {
                        if (e.keyCode === 13) {
                            table.column($(this).parent().index() + ':visible').search(this.value).draw();
                        }
                    });

            $('#treasury_transactions_dt thead tr:last th:eq(' + index + ') input')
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
    $('#treasury_transactions_dt').DataTable().ajax.url('/ManageTreasury/LoadTransactionsDatatable?' + formData).load();
}

$('#treasury_filter_frm').click(function (e) {
    e.preventDefault();
})

$('#treasury_filter_btn').click(function (e) {
    e.preventDefault();
    let form = $('#treasury_filter_frm').serialize();

    reloadIsReady(form);
})
    // Set the selected option to null
    $('#transactionTypeSelect option').removeAttr('selected');
    console.log("tets");
$('input[name="Date"]').daterangepicker({
    locale: {
        format: "YYYY-MM-DD",
    },
    parentEl: '[class^="date__range--picker-"]',
});
$('input[name="Date"]').val('');
