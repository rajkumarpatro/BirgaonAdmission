var BookTables = function () {
    //TODO:: table-datatables-scroller.js use to fix scroller issue
    
    var table;
    var Books = function (condition) {
        table = $('#tbl_bookmaster');

        debugger;
        // begin first table
        table.dataTable({
            //"autowidth": "true",
            //"scrollX": true,
            retrieve: true,
            "ajax": {
                "url": "BookService.asmx/GetBooks",
                "type": "POST",
                "datatype": "json",
                "data": { str_condition: condition}
            },//
            "columns": [

                
                {
                    "title": "ACC", "data": "ACCESSION_NUMBER",
                    fnCreatedCell: function (nTd, sData, oData, iRow, iCol) {
                        var icon = "<label  class='text-capitalize' id='lbl_ACCESSION_NUMBER" + oData.BOOKID + "'>" + oData.ACCESSION_NUMBER + "</label>";
                        $(nTd).html(icon);
                    }
                },
                {
                    "title": "ASSCODE", "data": "ASSCODE",
                    fnCreatedCell: function (nTd, sData, oData, iRow, iCol) {
                        var icon = "<label  class='text-capitalize LableText clsedit' id='lbl_ASSCODE" + oData.BOOKID + "' data-id='" + oData.BOOKID + "' data-catid='" + oData.CATEGORY_ID + "' data-subjectid='" + oData.SUBJECT_ID + "'>" + oData.ASSCODE + "</label>";
                        $(nTd).html(icon);
                    }
                },
                {
                    "title": "COPY", "data": "BOOKID",
                    fnCreatedCell: function (nTd, sData, oData, iRow, iCol) {
                        var icon = "<i class='fa fa-copy LableText bookcopy' data-id='" + oData.BOOKID + "' data-catid='" + oData.CATEGORY_ID + "' data-subjectid='" + oData.SUBJECT_ID + "'></i>";
                        $(nTd).html(icon);
                    }
                },
                {
                    "title": "TITLE", "data": "TITLE",
                    fnCreatedCell: function (nTd, sData, oData, iRow, iCol) {
                        var icon = "<label  class='text-capitalize' id='lbl_TITLE" + oData.BOOKID + "'>" + oData.TITLE + "</label>";
                        $(nTd).html(icon);
                    }
                },
                {
                    "title": "SUBJECT", "data": "SUBJECT_NAME",
                    fnCreatedCell: function (nTd, sData, oData, iRow, iCol) {
                        var icon = "<label  class='text-capitalize' id='lbl_SUBJECT_NAME" + oData.BOOKID + "'>" + oData.SUBJECT_NAME + "</label>";
                        $(nTd).html(icon);
                    }
                },
                {
                    "title": "LANGUAGE", "data": "LANGUAGE",
                    fnCreatedCell: function (nTd, sData, oData, iRow, iCol) {
                        var icon = "<label  class='text-capitalize' id='lbl_LANGUAGE" + oData.BOOKID + "'>" + oData.LANGUAGE + "</label>";
                        $(nTd).html(icon);
                    }
                },
                {
                    "title": "AUTHOR", "data": "AUTHOR",
                    fnCreatedCell: function (nTd, sData, oData, iRow, iCol) {
                        var icon = "<label  class='text-capitalize' id='lbl_AUTHOR" + oData.BOOKID + "'>" + oData.AUTHOR + "</label>";
                        $(nTd).html(icon);
                    }
                },
                {
                    "title": "PUBLISHER", "data": "PUBLISHER",
                    fnCreatedCell: function (nTd, sData, oData, iRow, iCol) {
                        var icon = "<label  class='text-capitalize' id='lbl_PUBLISHER" + oData.BOOKID + "'>" + oData.PUBLISHER + "</label>";
                        $(nTd).html(icon);
                    }
                },
                {
                    "title": "EDITION", "data": "EDITION",
                    fnCreatedCell: function (nTd, sData, oData, iRow, iCol) {
                        var icon = "<label  class='text-capitalize' id='lbl_EDITION" + oData.BOOKID + "'>" + oData.EDITION + "</label>";
                        $(nTd).html(icon);
                    }
                },
                {
                    "title": "YEAR", "data": "YEAR",
                    fnCreatedCell: function (nTd, sData, oData, iRow, iCol) {
                        var icon = "<label  class='text-capitalize' id='lbl_YEAR" + oData.BOOKID + "'>" + oData.YEAR + "</label>";
                        $(nTd).html(icon);
                    }
                },
                {
                    "title": "PAGES", "data": "PAGES",
                    fnCreatedCell: function (nTd, sData, oData, iRow, iCol) {
                        var icon = "<label  class='text-capitalize' id='lbl_PAGES" + oData.BOOKID + "'>" + oData.PAGES + "</label>";
                        $(nTd).html(icon);
                    }
                },
                {
                    "title": "PRIZE", "data": "PRIZE",
                    fnCreatedCell: function (nTd, sData, oData, iRow, iCol) {
                        var icon = "<label  class='text-capitalize' id='lbl_PRIZE" + oData.BOOKID + "'>" + oData.PRIZE + "</label>";
                        $(nTd).html(icon);
                    }
                },
                {
                    "title": "CD", "data": "CD",
                    fnCreatedCell: function (nTd, sData, oData, iRow, iCol) {
                        var icon = "<label  class='text-capitalize' id='lbl_CD" + oData.BOOKID + "'>" + oData.CD + "</label>";
                        $(nTd).html(icon);
                    }
                },
                {
                    "title": "ISBN", "data": "ISBN",
                    fnCreatedCell: function (nTd, sData, oData, iRow, iCol) {
                        var icon = "<label  class='text-capitalize' id='lbl_ISBN" + oData.BOOKID + "'>" + oData.ISBN + "</label>";
                        $(nTd).html(icon);
                    }
                },
                {
                    "title": "RACK", "data": "RACK_NUMBER",
                    fnCreatedCell: function (nTd, sData, oData, iRow, iCol) {
                        var icon = "<label  class='text-capitalize' id='lbl_RACK_NUMBER" + oData.BOOKID + "'>" + oData.RACK_NUMBER + "</label>";
                        $(nTd).html(icon);
                    }
                },
                {
                    "title": "LOST", "data": "IS_LOST",
                    fnCreatedCell: function (nTd, sData, oData, iRow, iCol) {
                        var icon = "<label  class='text-capitalize' id='lbl_IS_LOST" + oData.BOOKID + "'>" + oData.IS_LOST + "</label>";
                        $(nTd).html(icon);
                    }
                },
                {
                    "title": "WRITEUP", "data": "WRITE_UP",
                    fnCreatedCell: function (nTd, sData, oData, iRow, iCol) {
                        var icon = "<label  class='text-capitalize' id='lbl_WRITE_UP" + oData.BOOKID + "'>" + oData.WRITE_UP + "</label>";
                        $(nTd).html(icon);
                    }
                },
                {
                    "title": "PG", "data": "PG",
                    fnCreatedCell: function (nTd, sData, oData, iRow, iCol) {
                        var icon = "<label  class='text-capitalize' id='lbl_PG" + oData.BOOKID + "'>" + oData.PG + "</label>";
                        $(nTd).html(icon);
                    }
                },
                {
                    "title": "REMARKS", "data": "REMARKS",
                    fnCreatedCell: function (nTd, sData, oData, iRow, iCol) {
                        var icon = "<label  class='text-capitalize' id='lbl_REMARKS" + oData.BOOKID + "'>" + oData.REMARKS + "</label>";
                        $(nTd).html(icon);
                    }
                },
            ],
            "sAjaxDataProp": "",
            iDisplayLength: 100,
            responsive: true
            
        });
    }

    return {
        //main function to initiate the module
        init: function (condition) {
            if (!jQuery().dataTable) {
                return;
            }

            Books(condition);
        },
        reloadTable: function () {
            table.DataTable().ajax.reload(null, false); // user paging is not reset on reload
        },
        destroy: function () {
            if (table != null)
                table.DataTable().destroy();
        },
    };
}();