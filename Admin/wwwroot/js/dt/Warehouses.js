let WareHousesDt;

$(document).ready(function () {
    generateDatatable();
})
function generateDatatable() {
    var template = "<'d-flex justify-content-between align-items-center my-dt-header 'Bf<'btn-clean'>>" +
        "<'overflow-x slim-scroll-w'tr>" +
        "<'d-flex justify-content-between align-items-center my-dt-footer'lpi>";

    if ($('#WareHouses').length !== 0) {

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
        CategoriesDt = $('#WareHouses').DataTable({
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
                url: '/WareHouses/LoadDatatable',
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
                  
                        actionbtns = ` <a class="dropdown-item" href="/WareHouses/Edit/${row.Id}"> Edit </a>`
                        
                        actionbtns += `<a class="dropdown-item"href="/WarehouseItems/Index/${row.Id}" > Manage Products </a>`
                        actionbtns += `<a class="dropdown-item"href="/WarehouseTransactions/Index/${row.Id}" > Warehouse Transactions </a>`
                        actionbtns += `<a class="dropdown-item" onclick='DeleteRow("/WareHouses/JsonDelete/${row.Id}")\'>Delete</a>`;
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
                    data: "AssignProduct",
                    title: "Assign Product",
                    name: "co",
                    render: function (data, type, row) {
                        return `<a class="badge badge-dark p-2 rounded" style="color: white; cursor: pointer;" href="/WarehouseItems/Create/${row.Id}">Assign Product</a>`;
                    }
                },
                {
                    data: "City",
                    title: "City",
                    name: "co",
                },
                {
                    data: "Name",
                    title: "Name",
                    name: "co",
                },
                {
                    data: "Address",
                    title: "Address",
                    name: "co",
                },
                {
                    data: "Location",
                    title: "Location",
                    name: "co",
                },
                {
                    data: "Quantity",
                    title: "Quantity",
                    name: "co",
                },
                {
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
                    data: "Orders",
                    title: "Orders",
                    name: "co",
                },
                {
                    data: "Requests",
                    title: " Requests",
                    name: "co",
                    render: function (data, type, row) {

                        return ` <span class="badge badge-info rounded p-2">${data}</span>`
                    },
                },
                {
                    data: "ApprovedRequests",
                    title: "Approved Requests",
                    name: "co",
                    render: function (data, type, row) {

                        return ` <span class="badge badge-success rounded p-2">${data}</span>`
                    },
                },
                {
                    data: "CanceledRequests",
                    title: " Canceled Requests",
                    name: "co",
                    render: function (data, type, row) {

                        return ` <span class="badge badge-danger p-2 rounded">${data}</span>`
                    },
                },
                {
                    data: "PendingRequests",
                    title: " Pending Requests",
                    name: "co",
                    render: function (data, type, row) {

                        return ` <span class="badge badge-warning p-2 rounded">${data}</span>`
                    },
                },
             
                {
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
            $('#WareHouses thead tr:last th:eq(' + index + ') input')
                .on('keyup',
                    function (e) {
                        if (e.keyCode === 13) {
                            table.column($(this).parent().index() + ':visible').search(this.value).draw();
                        }
                    });

            $('#WareHouses thead tr:last th:eq(' + index + ') input')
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
    $('#WareHouses').DataTable().ajax.url('/Warehouses/LoadDatatable?' + formData).load();
}

$('#WareHouses_frm_filter').click(function (e) {
    e.preventDefault();
})

$('#search_WareHouse_filter_btn').click(function (e) {
    e.preventDefault();
    let form = $('#WareHouses_frm_filter').serialize();
    reloadIsReady(form);
})


$('#countriesIds').change(function () {
    let countriesIds = $(this).val();
    $('#citiesIds').empty();
    if (countriesIds && countriesIds.length > 0) {
        $.ajax({
            url: '/Warehouses/GetCities',
            type: 'POST',
            data: { countriesIds: countriesIds },
            success: function (data) {
                
                $('#citiesIds').html(data); 
            },
            error: function (data) {

                $('#citiesIds').empty();
            },
        });
    }
})
