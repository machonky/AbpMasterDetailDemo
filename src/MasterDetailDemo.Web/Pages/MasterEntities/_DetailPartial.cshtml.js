function calcDetailsTableId(id) {
    return 'Details-' + id;
}

function initializeDetailTable(mainTable, masterRowData) {

    var l = abp.localization.getResource('MasterDetailDemo');

    var createDetailModal = new abp.ModalManager(abp.appPath + 'MasterEntities/CreateDetailEntityModal');

    var editDetailModal = new abp.ModalManager(abp.appPath + 'MasterEntities/EditDetailEntityModal');

    var detailTableId = calcDetailsTableId(masterRowData.id);
    abp.log.debug(`Creating detailTable Id: "${detailTableId}"`);

    var detailsTable = $('#' + detailTableId).DataTable(
        abp.libs.datatables.normalizeConfiguration({
            //serverSide: false,
            saveState: true,
            paging: true,
            order: [[0, "asc"]],
            searching: false,
            scrollX: true,
            data: masterRowData.details,
            columnDefs: [
                {
                    title: l('Actions'),
                    rowAction: {
                        items: [
                            {
                                text: l('Edit'),
                                visible: abp.auth.isGranted('MasterDetailDemo.MasterEntities.Edit'),
                                action: function (data) {
                                    editDetailModal.open({ id: data.record.id });
                                }
                            },
                            {
                                text: l('Delete'),
                                visible: abp.auth.isGranted('MasterDetailDemo.MasterEntities.Delete'),
                                confirmMessage: function (data) {
                                    return l('Msg:DetailEntityDeletionConfirmation', data.record.name)
                                },
                                action: function (data) {
                                    masterDetailDemo.masterEntities.masterEntity
                                        .deleteDetailEntity(data.record.id)
                                        .then(function () {
                                            abp.notify.info(l('Msg:DetailEntitySuccessfullyDeleted'));
                                            mainTable.ajax.reloadEx();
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

    editDetailModal.onResult(function () {
        mainTable.ajax.reloadEx();
    });

    createDetailModal.onResult(function () {
        mainTable.ajax.reloadEx();
    });

    $('#NewDetailEntityButton').click(function (e) {
        e.preventDefault();
        createDetailModal.open({ masterId: masterRowData.id });
    });

}
