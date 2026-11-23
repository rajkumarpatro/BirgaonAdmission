


$(document).ready(function () {
    //debugger
    //alert('hi');

    $(document).on('click', '.clsedit', function () {

        var id = $(this).attr("data-id");
        
        //alert(id);
        $('#lbl_id').val(id);
        
        $('#txt_journalname').val($('#lbl_JOURNAL_NAME' + id).text());
        $('#ddl_language').val($('#lbl_LANGUAGE' + id).text());
        $('#ddl_generaltype').val($('#lbl_GENERAL_TYPE' + id).text());
        $('#txt_Jcost').val($('#lbl_COST' + id).text());
        $('#txt_jsupply').val($('#lbl_SUPPLY' + id).text());
        $('#txt_jmonth').val($('#lbl_M_MONTH' + id).text());
        $('#txt_jvolume').val($('#lbl_VOLUME' + id).text());

        var lost = $('#lbl_IS_LOST' + id).text();
        var writeup = $('#lbl_WRITE_UP' + id).text();

        $('#btn_save').val("Update");

        if (lost == 1) {
            $("#chk_lost").prop("checked", true);
        }
        else {
            $("#chk_lost").prop("checked", false);
        }

        if (writeup == 1) {
            $("#chkwriteup").prop("checked", true);
        }
        else {
            $("#chkwriteup").prop("checked", false);
        }
    });

});