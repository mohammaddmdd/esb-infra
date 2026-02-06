
export function TestDataTablesAdd(table) {

    //$(table).DataTable();

    $(document).ready(function () {
        $(table).DataTable().destroy();
        $(table).DataTable({
            "ordering": false,
            //'paging': false,
            //"bProcessing": true,
            //"sAutoWidth": false,
            //"bDestroy": true,
            //"sPaginationType": "bootstrap", // full_numbers
            //"iDisplayStart ": 10,
            //"iDisplayLength": 10,
            //"bPaginate": false, //hide pagination
            //"bFilter": false, //hide Search bar
            //"bInfo": false, // hide showing entries
        });
    });
}