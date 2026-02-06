export function showPrompt() {
    return alert('Type anything here');
}

export function TestDataTablesAdd(table) {

    $(table).DataTable();

    //$(document).ready(function () {
    //    $(table).DataTable();
    //});
}

export function TestDataTablesRemove(table) {
    $(document).ready(function () {
        $(table).DataTable().destroy();
    });
}