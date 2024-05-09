function calcDetailsTableId(id) {
    return 'Details-' + id;
}

function initializeDetailTable(masterRowData) {

    var l = abp.localization.getResource('MasterDetailDemo');

    //var createDetailModal = new abp.ModalManager(abp.appPath + 'MasterEntities/CreateDetailEntityModal');

    //var editDetailModal = new abp.ModalManager(abp.appPath + 'MasterEntities/EditDetailEntityModal');

    var detailTableId = calcDetailsTableId(masterRowData.id);
    abp.log.debug(`Creating detailTable Id: "${detailTableId}"`);

    //var jsonData = JSON.stringify(masterRowData.details);
    //abp.log.debug(`Detail Data ${jsonData}`);

    var detailsTable = $('#' + detailTableId).DataTable(
        abp.libs.datatables.normalizeConfiguration({
            //serverSide: false,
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
                                    //editModal.open({ id: data.record.id });
                                }
                            },
                            {
                                text: l('Delete'),
                                visible: abp.auth.isGranted('MasterDetailDemo.MasterEntities.Delete'),
                                confirmMessage: function (data) {
                                    return l('Msg:DetailEntityDeletionConfirmation', data.record.name)
                                },
                                action: function (data) {
                                    //masterDetailDemo.masterEntities.masterEntity
                                    //    .delete(data.record.id)
                                    //    .then(
                                    //function ()
                                    {
                                            abp.notify.info(l('Msg:DetailEntitySuccessfullyDeleted'));
                                            detailsTable.ajax.reload();
                                    }
                                    //);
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

    //editDetailModal.onResult(function () {
    //    detailsTable.ajax.reload();
    //});

    //createDetailModal.onResult(function () {
    //    detailsTable.ajax.reload();
    //});

}
