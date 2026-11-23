


$(document).ready(function () {
    //debugger
    //alert('hi');

    $(document).on('click', '.clsedit', function () {

        var id = $(this).attr("data-id");
        var course = $(this).attr("data-courseid");
        var part = $(this).attr("data-partid");
        var gender = $(this).attr("data-genderid");
        var session = $(this).attr("data-sessionid");
        var group = $(this).attr("data-groupid");

        $('#lbl_id').val(id);
        $('#ddl_admissionclass').val(course);
        $('#ddl_part').val(part);
        $('#ddl_gender').val(gender);
        $('#ddl_year').val(session);
        $('#ddl_group').val(group);
        
        $('#txt_libno').val($('#lbl_LIBRARY_NO' + id).text());
        $('#txt_name').val($('#lbl_NAME' + id).text());
        $('#txt_fathername').val($('#lbl_FATHER' + id).text());
        $('#txt_address').val($('#lbl_ADDRESS' + id).text());
        $('#txt_contact1').val($('#lbl_CONTACT1' + id).text());        
        $('#ddl_category').val($('#lbl_CATEGORY' + id).text());
        $('#ddl_category').val($('#lbl_CATEGORY' + id).text());
        $('#btn_save').val('Update');
    });

});