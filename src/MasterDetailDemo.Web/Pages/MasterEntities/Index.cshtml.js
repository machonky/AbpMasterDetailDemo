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
        return ('<div id="DetailTable-'+d.id+'">'+d.id+'</div>'+`<div>${JSON.stringify(d)}</div>`);
    }

    dataTable.on('click', 'td.dt-control', function (e) {
        let tr = e.target.closest('tr');
        //var tdi = tr.find("i.fa");
        let row = dataTable.row(tr);

        if (row.child.isShown()) {
            // This row is already open - close it
            row.child.hide();
        }
        else {
            // Open this row
            //row.child(formatDetail(row.data())).show();
            abp.ajax({
                type: 'GET',
                url: abp.appPath + 'MasterEntities/Index?handler=Details',
                data: row.data(),
                dataType: 'text'
            }).then(function (result) {
                //console.log(result);
                row.child(result).show();
            }).catch(function (e) {
                alert(JSON.stringify(e));
            });
        }
    });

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