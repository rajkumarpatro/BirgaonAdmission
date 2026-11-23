
$(document).ready(function () {
    //debugger
    //alert('hi');

    document.getElementById("purchasedetails").style.display = "none";
    document.getElementById("donardetails").style.display = "none";
    $('#btn_delete').hide();

    

    function CheckAccCode() {
        var cat = $('#ddl_category option:selected').text();
        var txt_acc = $('#txt_accession').val();
        if (txt_acc != "" && cat != "Select") {
            var txt_acc_code = cat + txt_acc;
            $('#txt_acccode').val(txt_acc_code);
        }

        if (cat == "Select") {
            $('#txt_acccode').val('');
        }
        //alert(txt_acc_code);
    }

    

    $(document).on('change', '#ddl_bookintype', function () {

        var bookintype = $('#ddl_bookintype').val();
        if (bookintype == 'None') {
            document.getElementById("purchasedetails").style.display = "none";
            document.getElementById("donardetails").style.display = "none";
        }
        else if (bookintype == 'Purchase') {
            document.getElementById("purchasedetails").style.display = "block";
            document.getElementById("donardetails").style.display = "none";
        }
        else if (bookintype == 'Donated') {
            document.getElementById("purchasedetails").style.display = "none";
            document.getElementById("donardetails").style.display = "block";
        }
        //alert(bookintype);
    });

    $(document).on('change', '#ddl_category', function () {
        //alert('hi');
        CheckAccCode();

    });

    $(document).on('focusout', '#txt_returndate', function () {
        
        //alert('hi');
    });


    $(document).on('click', '.clsedit', function () {
        debugger;
        var id = $(this).attr("data-id");
        var catid = $(this).attr("data-catid");
        var subjectid = $(this).attr("data-subjectid");
        var lost = $('#lbl_IS_LOST' + id).text();
        var writeup = $('#lbl_WRITE_UP' + id).text();
        //alert(id);
        $('#lbl_id').val(id);

        
        
        $('#txt_accession').val($('#lbl_ACCESSION_NUMBER' + id).text());
        $('#ddl_category').val(catid).text();
        $('#txt_acccode').val($('#lbl_ASSCODE' + id).text());
        $('#txt_title').val($('#lbl_TITLE' + id).text());
        $('#ddl_subject').val(subjectid);
        $('#ddl_language').val($('#lbl_LANGUAGE' + id).text());
        $('#txt_Author').val($('#lbl_AUTHOR' + id).text());
        $('#txt_publisher').val($('#lbl_PUBLISHER' + id).text());
        $('#txt_editon').val($('#lbl_EDITION' + id).text());
        $('#txt_year').val($('#lbl_YEAR' + id).text());
        $('#txt_pages').val($('#lbl_PAGES' + id).text());
        $('#txt_price').val($('#lbl_PRIZE' + id).text());
        $('#ddl_cd').val($('#lbl_CD' + id).text());
        $('#txt_isbn').val($('#lbl_ISBN' + id).text());
        $('#txt_rack').val($('#lbl_RACK_NUMBER' + id).text());

        $('#btn_save').val("Update");
        $('#btn_delete').show();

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

        $('#txt_remarks').val($('#lbl_REMARKS' + id).text());
    });


    $(document).on('click', '.bookcopy', function () {
        debugger;
        var id = $(this).attr("data-id");
        var catid = $(this).attr("data-catid");
        var subjectid = $(this).attr("data-subjectid");
        var lost = $('#lbl_IS_LOST' + id).text();
        var writeup = $('#lbl_WRITE_UP' + id).text();
        //alert(id);

        //$('#txt_accession').val($('#lbl_ACCESSION_NUMBER' + id).text());
        //$('#ddl_category').val(catid).text();
        //$('#txt_acccode').val($('#lbl_ASSCODE' + id).text());
        $('#txt_title').val($('#lbl_TITLE' + id).text());
        $('#ddl_subject').val(subjectid);
        $('#ddl_language').val($('#lbl_LANGUAGE' + id).text());
        $('#txt_Author').val($('#lbl_AUTHOR' + id).text());
        $('#txt_publisher').val($('#lbl_PUBLISHER' + id).text());
        $('#txt_editon').val($('#lbl_EDITION' + id).text());
        $('#txt_year').val($('#lbl_YEAR' + id).text());
        $('#txt_pages').val($('#lbl_PAGES' + id).text());
        $('#txt_price').val($('#lbl_PRIZE' + id).text());
        $('#ddl_cd').val($('#lbl_CD' + id).text());
        $('#txt_isbn').val($('#lbl_ISBN' + id).text());
        $('#txt_rack').val($('#lbl_RACK_NUMBER' + id).text());

        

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

        //$('#txt_remarks').val($('#lbl_REMARKS' + id).text());
    });

    

});