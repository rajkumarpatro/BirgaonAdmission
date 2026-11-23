


$(document).ready(function () {
    //debugger
    //alert('hi');

    $(document).on('click', '.clsedit', function () {

        var id = $(this).attr("data-id");
        //alert($('#lbl_STAFF_STATUS' + id).text());
        $('#lbl_id').val(id);
        
        $('#txt_staffno').val($('#lbl_STAFF_NO' + id).text());
        $('#txt_name').val($('#lbl_STAFF_NAME' + id).text());
        $('#txt_fathername').val($('#lbl_STAFF_FATHER' + id).text());
        $('#txt_address').val($('#lbl_STAFF_ADDRESS' + id).text());
        $('#txt_contact1').val($('#lbl_STAFF_CONTACT1' + id).text());
        $('#txt_contact2').val($('#lbl_STAFF_CONTACT2' + id).text());
        $('#ddl_status').val($('#lbl_STAFF_STATUS' + id).text());

        $('#btn_save').val('Update');
    });

});