


$(document).ready(function () {
    //debugger
    //alert('hi');

    $(document).on('click', '.clsedit', function () {

        var id = $(this).attr("data-id");
        
        //alert(id);
        $('#lbl_id').val(id);
        
        $('#txt_magazinename').val($('#lbl_MAGAZINE_NAME' + id).text());
        $('#ddl_language').val($('#lbl_LANGUAGE' + id).text());
        $('#txt_cost').val($('#lbl_COST' + id).text());
        $('#txt_supply').val($('#lbl_SUPPLY' + id).text());
        $('#txt_month').val($('#lbl_M_MONTH' + id).text());
        $('#txt_volume').val($('#lbl_VOLUME' + id).text());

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