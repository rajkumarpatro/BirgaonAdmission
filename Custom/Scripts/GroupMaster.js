


$(document).ready(function () {
    //debugger
    //alert('hi');

    $(document).on('click', '.clsedit', function () {

        var id = $(this).attr("data-id");
        
        //alert(id);
        $('#lbl_id').val(id);
        
        $('#txt_group').val($('#lbl_GROUP_NAME' + id).text());
        $('#txt_fine').val($('#lbl_FINE_PER_DAY' + id).text());
        $('#txt_maxbooks').val($('#lbl_MAX_BOOKS' + id).text());
        $('#txt_maxmagazine').val($('#lbl_MAX_MAGAZINE' + id).text());
        $('#txt_maxdays').val($('#lbl_MAX_DAYS' + id).text());
       
        $('#btn_save').val("Update");

       
    });

});