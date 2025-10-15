let logHistoryDt;

$(document).ready(function () {
    var template = "<'d-flex justify-content-between align-items-center my-dt-header 'Bf<'btn-clean'>>" +
        "<'overflow-x slim-scroll-w'tr>" +
        "<'d-flex justify-content-between align-items-center my-dt-footer'lpi>";

    if ($('#logs_dt').length !== 0) {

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
        logHistoryDt = $('#logs_dt').DataTable({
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

                {
                    extend: 'excelHtml5', footer: true, filename: 'users', className: 'btn my_btn btn-sm', exportOptions: { columns: [$('thead th:not(.noexport):not(:empty)')] }, text: 'excel',
                    action: function (e, dt, node, config) {
                        window.location.href = `/Users/LogsHistoryExcel/${userId}`;
                    },
                    init: function (api, node, config) {
                        $(node).removeClass('dt-button');
                    }

                },
                {
                    extend: 'print', footer: true, className: 'btn my_btn btn-sm',
                    exportOptions: {
                        columns: [$('thead th:not(.noexport):not(:empty)')],
                        modifier: {
                            page: 'current'
                        },
                    },
                    text: 'print',
                    action: function (e, dt, node, config) {
                        $.ajax({
                            type: "POST",
                            url: `/Users/LogsHistoryPrintTable/${userId}`,

                            success: function (data) {
                                newPrintBody(data)
                            }
                        });
                    },
                    init: function (api, node, config) {
                        $(node).removeClass('dt-button');
                    }
                }

            ],
            ajax: {
                type: "POST",
                url: `/Users/LoadLogsHistory/${userId}`,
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
                    name: "eq",
                },
                {
                    data: "Table",
                    title: "Table",
                    name: "co"
                },
                {
                    data: "Details",
                    title: "Details",
                    name: "co"
                },
                {
                    data: "IpAddress",
                    title: "IpAddress",
                    name: "co"
                },
                {
                    data: "CreatedOnUtc",
                    title: "CreatedOnUtc",
                    render: function (data, type, row) {
                        if (data)
                            return window.moment(data).format("DD/MM/YYYY hh:mm a");
                        else
                            return null;
                    },
                    name: "gt",
                },
                {
                    data: "FullName",
                    title: "FullName",
                    name: "co"
                },
                {
                    data: "Email",
                    title: "Email",
                    name: "co"
                }
            ]
        });

        logHistoryDt.columns().every(function (index) {
            $('#logs_dt thead tr:last th:eq(' + index + ') input')
                .on('keyup',
                    function (e) {
                        if (e.keyCode === 13) {
                            table.column($(this).parent().index() + ':visible').search(this.value).draw();
                        }
                    });

            $('#logs_dt thead tr:last th:eq(' + index + ') input')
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
 