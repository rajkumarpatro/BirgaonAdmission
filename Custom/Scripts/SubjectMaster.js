


$(document).ready(function () {
    //debugger
    //alert('hi');

    $(document).on('click', '.clsedit', function () {

        var id = $(this).attr("data-id");
        //alert(id);
        $('#lbl_id').val(id);
        
        $('#txt_name').val($('#lbl_SUBJECT_NAME' + id).text());

        $('#btn_submit').val('Update');
    });

});