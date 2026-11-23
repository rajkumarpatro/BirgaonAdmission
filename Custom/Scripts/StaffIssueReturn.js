$(document).ready(function () {
    debugger;
    
    var late_days_div = $('#Late_Days');
    var late_fees_div = $('#Late_Fees');
    var btn_return = $('#btn_return');
    var div_return_back = $('#dv_return_in_back');
    var txt_return_in_back_date = $('#txt_returndate');
    var reason = $('#txt_reason');
   // debugger;
    

    function dv_hide() {
        late_days_div.hide();
        late_fees_div.hide();
        btn_return.hide();
        div_return_back.hide();

    }

    dv_hide();

    $(document).on('change', '#ddl_staff', function () {
        dv_hide();
    });

    $(document).on('change', '#ddl_staff', function () {
        dv_hide();
    });

    $(document).on('click', '.clsreturninback', function () {
        //debugger;
        //alert('hi');
        $("#txt_reason").removeAttr('disabled');
        $("#txt_returndate").removeAttr('disabled');
    });

    $(document).on('change', '#txt_returndate', function () {

        var returndate = moment($('#txt_returndate').val(), "DD-MM-YYYY");
        var duedate = moment($('#txt_dueedate').val(), "DD-MM-YYYY");
        
        var result = returndate.diff(duedate, 'days');
        if (result <= 0) {
            $('#txt_latedays').val('0');
            $('#txt_latefees').val('0');
        }
        else {
            var fineperday = $('#txt_fineperday').val();
            var fine = result * fineperday;

            $('#txt_latedays').val(result);
            $('#txt_latefees').val(fine);
        }
    });

    $(document).on('click', '.clsedit', function () {
        debugger;
        var id = $(this).attr("data-id");
        $('#lbl_issueid').val(id);
        $('#txt_accession').val($('#lbl_ASSCODE' + id).text());
        $('#txt_title').val($('#lbl_TITLE' + id).text());
        $('#txt_subject').val($('#lbl_SUBJECT_NAME' + id).text());
        $('#txt_Author').val($('#lbl_AUTHOR' + id).text());
        $('#txt_publisher').val($('#lbl_PUBLISHER' + id).text());
        $('#txt_rack').val($('#lbl_RACK_NUMBER' + id).text());
        $('#txt_issuedate').val($('#lbl_ISSUE_DATE' + id).text());
        $('#txt_dueedate').val($('#lbl_DUE_DATE' + id).text());

        var latedays = $('#lbl_LateDays' + id).text();
        var fine = $('#lbl_FINE' + id).text();

        $('#txt_latedays').val(latedays);
        $('#txt_latefees').val(fine);

        var late_days_divs = $('#Late_Days');
        var late_fees_divs = $('#Late_Fees');

        if (latedays > 0) {
            late_days_divs.show();
            late_fees_divs.show();
        }
        else {
            late_days_divs.hide();
            late_fees_divs.hide();
        }

        var btn_return = $('#btn_return');
        var div_return_back = $('#dv_return_in_back');
        var btn_issue = $('#btn_issue');

        btn_return.show();
        div_return_back.show();
        btn_issue.hide();

    });

    var parameter = Sys.WebForms.PageRequestManager.getInstance();

    parameter.add_endRequest(function () {
        //jquery code again for working after postback

        $("#txt_reason").attr('disabled', 'disabled');
        $("#txt_returndate").attr('disabled', 'disabled');

        var late_days_div = $('#Late_Days');
        var late_fees_div = $('#Late_Fees');
        var btn_return = $('#btn_return');
        var div_return_back = $('#dv_return_in_back');

        function dv_hide() {
            late_days_div.hide();
            late_fees_div.hide();
            btn_return.hide();
            div_return_back.hide();
        }

        dv_hide();
        //alert('hi');
        
    });

});