$(function () {
    abp.log.debug('MasterEntities/Index.cshtml.js initialized!');
    abp.log.debug(`Current Culture: ${abp.localization.currentCulture.name}`);

    var l = abp.localization.getResource('MasterDetailDemo');

    var createModal = new abp.ModalManager(abp.appPath + 'MasterEntities/CreateMasterEntityModal');

    var editModal = new abp.ModalManager(abp.appPath + 'MasterEntities/EditMasterEntityModal');

    var masterEntityService = masterDetailDemo.masterEntities.masterEntity;

    var dataTable = $('#MasterEntitiesTable').DataTable(
        abp.libs.datatables.normalizeConfiguration({
            saveState: true,
            serverSide: true,
            paging: true,
            order: [[2, "asc"]],
            searching: false,
            scrollX: true,
            createdRow: function (row, data, dataIndex) {
                $(row).attr('id', data.id);
            },
            ajax: abp.libs.datatables.createAjax(masterEntityService.getList),
            columnDefs: [
                /* TODO: Column definitions */
                { // Row detail expander column
                    className: 'dt-control',
                    orderable: false,
                    data: null,
                    defaultContent: '<i class="fa fa-chevron-right" aria-hidden="true"></i>'
                },
                {
                    title: l('Actions'),
                    rowAction: {
                        items: [
                            {
                                text: l('Edit'),
                                visible: abp.auth.isGranted('MasterDetailDemo.MasterEntities.Edit'),
                                action: function (data) {
                                    editModal.open({ id: data.record.id });
                                }
                            },
                            {
                                text: l('Delete'),
                                visible: abp.auth.isGranted('MasterDetailDemo.MasterEntities.Delete'),
                                confirmMessage: function (data) {
                                    return l('Msg:MasterEntityDeletionConfirmation', data.record.name)
                                },
                                action: function (data) {
                                    masterEntityService
                                        .delete(data.record.id)
                                        .then(function () {
                                            abp.notify.info(l('Msg:MasterEntitySuccessfullyDeleted'));
                                            dataTable.ajax.reloadEx();
                                        });
                                }
                            }
                        ]
                    }
                },
                { // string
                    "title": l('Label:Name'),
                    "data": "name",
                    "orderable": true
                },
                { // string?
                    "title": l('Label:Description'),
                    "data": "description",
                    "orderable": true
                },
                {
                    "title": l('Label:CreationTime'),
                    "data": "creationTime",
                    render: function (data) {
                        return luxon.DateTime.fromISO(data, {
                                locale: abp.localization.currentCulture.name
                        }).toLocaleString(luxon.DateTime.DATETIME_FULL);
                    }                    
                }
            ]
        })
    );

    function formatDetail(d) {
        // `d` is the original data object for the row
        return ('<p>Loading...</p><div id="DetailTable-' + d.id + '">' + d.id + '</div>' + `<div>${JSON.stringify(d)}</div>`);
    }

    dataTable.on('click', 'td.dt-control', function (e) {
        var tr = e.target.closest('tr');
        var row = dataTable.row(tr);

        if (row.child.isShown()) {
            // This row is already open - close it
            row.child.hide();
            $(tr).find('td.dt-control i')
                .removeClass('fa-chevron-down')
                .addClass('fa-chevron-right');
        }
        else {
            // Open this row
            abp.ajax({
                type: 'POST',
                url: abp.appPath + 'MasterEntities/Index?handler=Details',
                dataType: 'text', // We're responding with a HTML Partial
                data: JSON.stringify(row.data())
            })
            .then(result => {
                row.child(result).show(); // Render the child data container
                $(tr).find('td.dt-control i')
                    .removeClass('fa-chevron-right')
                    .addClass('fa-chevron-down');

                // Build the child datatable
                initializeDetailTable(dataTable, row.data());
            })
            .catch(function (e) {
                alert(JSON.stringify(e));
            });
        }

    });

    editModal.onResult(function () {
        dataTable.ajax.reloadEx();
    });

    createModal.onResult(function () {
        dataTable.ajax.reloadEx();
    });

    $('#NewMasterEntityButton').click(function (e) {
        e.preventDefault();
        createModal.open();
    });
});