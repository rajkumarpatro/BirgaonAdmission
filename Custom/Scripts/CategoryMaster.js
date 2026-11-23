


$(document).ready(function () {
    //debugger
    //alert('hi');

    $(document).on('click', '.clsedit', function () {

        var id = $(this).attr("data-id");
        
        //alert(id);
        $('#lbl_id').val(id);
        
        $('#txt_category').val($('#lbl_CATEGORY' + id).text());
        $('#txt_categorycode').val($('#lbl_CATEGORY_CODE' + id).text());
        

        $('#btn_save').val("Update");

       
    });

});