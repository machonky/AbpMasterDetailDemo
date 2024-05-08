$(function () {
    abp.log.debug('MasterEntities/Index.cshtml.js initialized!');

    var l = abp.localization.getResource('MasterDetailDemo');

    var createModal = new abp.ModalManager(abp.appPath + 'MasterEntities/CreateMasterEntityModal');

    var editModal = new abp.ModalManager(abp.appPath + 'MasterEntities/EditMasterEntityModal');

    var dataTable = $('#MasterEntitiesTable').DataTable(
        abp.libs.datatables.normalizeConfiguration({
            serverSide: true,
            paging: true,
            order: [[2, "asc"]],
            searching: false,
            scrollX: true,
            ajax: abp.libs.datatables.createAjax(
                masterDetailDemo.masterEntities.masterEntity.getList),
            columnDefs: [
                /* TODO: Column definitions */
                { // Row detail expander column
                    className: 'dt-control',
                    orderable: false,
                    data: null,
                    defaultContent: ''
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
                                    masterDetailDemo.masterEntities.masterEntity
                                        .delete(data.record.id)
                                        .then(function () {
                                            abp.notify.info(l('Msg:MasterEntitySuccessfullyDeleted'));
                                            dataTable.ajax.reload();
                                        });
                                }
                            }
                        ]
                    }
                },
                { // string
                    title: l('Label:Name'),
                    data: "name",
                    orderable: true
                },
                { // string?
                    title: l('Label:Description'),
                    data: "description",
                    orderable: true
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
                //abp.log.debug(JSON.stringify(row.data()));

                // Build the child datatable
                initializeDetailTable(row.data());
            })
            .catch(function (e) {
                alert(JSON.stringify(e));
            });
        }
    });

    function calcDetailsTableId(id) {
        return 'Details-' + id;
    }

    function initializeDetailTable(masterRowData) {

        //var createDetailModal = new abp.ModalManager(abp.appPath + 'MasterEntities/CreateDetailEntityModal');

        //var editDetailModal = new abp.ModalManager(abp.appPath + 'MasterEntities/EditDetailEntityModal');

        var detailTableId = calcDetailsTableId(masterRowData.id);
        abp.log.debug(`Creating detailTable Id: "${detailTableId}"`);

        var jsonData = JSON.stringify(masterRowData.details);
        abp.log.debug(`Detail Data ${jsonData}`);

        var detailsTable = $('#' + detailTableId).DataTable(
            abp.libs.datatables.normalizeConfiguration({
                //serverSide: false,
                paging: true,
                order: [[0, "asc"]],
                searching: false,
                scrollX: true,
                data: jsonData,
                columnDefs: [
                    //{
                    //    title: l('Actions'),
                    //    rowAction: {
                    //        items: [
                    //            {
                    //                text: l('Edit'),
                    //                visible: abp.auth.isGranted('MasterDetailDemo.MasterEntities.Edit'),
                    //                action: function (data) {
                    //                    editModal.open({ id: data.record.id });
                    //                }
                    //            },
                    //            {
                    //                text: l('Delete'),
                    //                visible: abp.auth.isGranted('MasterDetailDemo.MasterEntities.Delete'),
                    //                confirmMessage: function (data) {
                    //                    return l('Msg:DetailEntityDeletionConfirmation', data.record.name)
                    //                },
                    //                action: function (data) {
                    //                    masterDetailDemo.masterEntities.masterEntity
                    //                        .delete(data.record.id)
                    //                        .then(function () {
                    //                            abp.notify.info(l('Msg:DetailEntitySuccessfullyDeleted'));
                    //                            dataTable.ajax.reload();
                    //                        });
                    //                }
                    //            }
                    //        ]
                    //    }
                    //},
                    { // string
                        title: l('Label:Name'),
                        data: "name",
                        orderable: true
                    },
                    { // string?
                        title: l('Label:Description'),
                        data: "description",
                        orderable: true
                    }
                ]
            })
        );

        //editDetailModal.onResult(function () {
        //    detailsTable.ajax.reload();
        //});

        //createDetailModal.onResult(function () {
        //    detailsTable.ajax.reload();
        //});

    }

    editModal.onResult(function () {
        dataTable.ajax.reload();
    });

    createModal.onResult(function () {
        dataTable.ajax.reload();
    });

    $('#NewMasterEntityButton').click(function (e) {
        e.preventDefault();
        createModal.open();
    });
});