$(function () {
    abp.log.debug('MasterEntities/Index.cshtml.js initialized!');

    var l = abp.localization.getResource('MasterDetailDemo');

    var createModal = new abp.ModalManager(abp.appPath + 'MasterEntities/CreateMasterEntityModal');

    var editModal = new abp.ModalManager(abp.appPath + 'MasterEntities/EditMasterEntityModal');

    var dataTable = $('#MasterEntitiesTable').DataTable(
        abp.libs.datatables.normalizeConfiguration({
            serverSide: true,
            paging: true,
            order: [[0, "asc"]],
            searching: false,
            scrollX: true,
            ajax: abp.libs.datatables.createAjax(
                masterDetailDemo.masterEntities.masterEntity.getList),
            columnDefs: [
                /* TODO: Column definitions */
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