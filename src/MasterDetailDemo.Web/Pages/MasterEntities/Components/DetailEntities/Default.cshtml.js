function calcDetailsTableId(id) {
    return 'Details-' + id;
}

function initializeDetailTable(mainTable, masterRowData) {

    var l = abp.localization.getResource('MasterDetailDemo');

    var createDetailModal = new abp.ModalManager(abp.appPath + 'MasterEntities/Components/DetailEntities/CreateDetailEntityModal');

    var editDetailModal = new abp.ModalManager(abp.appPath + 'MasterEntities/Components/DetailEntities/EditDetailEntityModal');

    var detailTableId = calcDetailsTableId(masterRowData.id);
    abp.log.debug(`Creating detailTable Id: "${detailTableId}"`);

    var masterEntityService = masterDetailDemo.masterEntities.masterEntity;

    function getMasterIdFilter(requestData, dataTableSettings) {
        return {
            "masterId" : masterRowData.id
        };
    };

    var detailsTable = $('#' + detailTableId).DataTable(
        abp.libs.datatables.normalizeConfiguration({
            serverSide: true,
            saveState: true,
            paging: true,
            order: [[0, "asc"]],
            searching: false,
            scrollX: true,
            ajax: abp.libs.datatables.createAjax(masterEntityService.getDetailEntityList, getMasterIdFilter),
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
                                            detailsTable.ajax.reloadEx();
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
        detailsTable.ajax.reloadEx();
    });

    createDetailModal.onResult(function () {
        detailsTable.ajax.reloadEx();
    });

    $(`#NewDetail-${masterRowData.id}`).click(function (e) {
        e.preventDefault();
        createDetailModal.open({ masterId: masterRowData.id });
    });
}
