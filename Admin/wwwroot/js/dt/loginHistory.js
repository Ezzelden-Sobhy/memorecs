let loginHistoryDt;

$(document).ready(function () {
    var template = "<'d-flex justify-content-between align-items-center my-dt-header 'Bf<'btn-clean'>>" +
        "<'overflow-x slim-scroll-w'tr>" +
        "<'d-flex justify-content-between align-items-center my-dt-footer'lpi>";

    if ($('#login_hitory_dt').length !== 0) {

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
        loginHistoryDt = $('#login_hitory_dt').DataTable({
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
                url: `/Users/LoadLoginsHistory/${userId}`,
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
                    data: "Status",
                    title: "Status",
                    name: "co",
                    render: function (data, type, row) {
                        if (data == 'Succeeded')
                            return ` <span class="badge badge-success p-2 rounded">${data}</span>`
                        else
                            return ` <span class="badge badge-danger p-2 rounded">${data}</span>`
                    },
                },
                {
                    data: "Message",
                    title: "Message",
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

        loginHistoryDt.columns().every(function (index) {
            $('#login_hitory_dt thead tr:last th:eq(' + index + ') input')
                .on('keyup',
                    function (e) {
                        if (e.keyCode === 13) {
                            table.column($(this).parent().index() + ':visible').search(this.value).draw();
                        }
                    });

            $('#login_hitory_dt thead tr:last th:eq(' + index + ') input')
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
 
