// aside
$(function () {
    $(".aside-title").on("click", function (e) {
        if ($(this).parent().has(".aside-link")) {
            e.preventDefault();
        }
        if (!$(this).hasClass("is-active")) {
            $(".aside-link").slideUp();
            $(".aside-title").removeClass("is-active");
            $(this).next(".aside-link").slideDown();
            $(this).addClass("is-active");
        }
        else if ($(this).hasClass("is-active")) {
            $(this).removeClass("is-active");
            $(this).next(".aside-link").slideUp();
        }
    });
});

// popup
$(function () {
    $(".popup-close").on("click", function (e) {
        $(".popup-wrap").removeClass("is-active");
        $(".popup-overlay").removeClass("is-active");
    });

    $(".btn-cancel").on("click", function (e) {
        $(".popup-wrap").removeClass("is-active");
        $(".popup-overlay").removeClass("is-active");
    });
});

//�}�Ұ�Ū
function OpenReadonly() {
    $('#Form input').attr('readonly', true);
    $('#Form select').attr('disabled', true);
    ToolsControl(true);
}

//�Ѱ���Ū
function CloseReadonly() {
    $('#Form input').attr('readonly', false);
    $('#Form select').attr('disabled', false);
    ToolsControl(false);
}

function SetReadonly(fieldIds, isReadonly) {
    fieldIds.forEach(x => {
        var $field = $(`#${x}`);

        if ($field.length === 0) return;

        if ($field.hasClass('easyui-combobox')) {
            isReadonly ? $field.combobox('disable') : $field.combobox('enable');
        } else if ($field.is('select')) {
            $field.prop('disabled', isReadonly)
        } else {
            $field.prop('readonly', isReadonly);
        }
    });
}

function CloseRequired() {
    $('#Form input, #Form select').prop('required', false);
}

//����Tools
function ToolsControl(isAll) {
    if (isAll) {
        $('.top-toollist ul li').show();
        $('.tool-btn-confirm').parent('li').hide();
        $('.tool-btn-cancel').parent('li').hide();
    }
    else {
        $('.top-toollist ul li').hide();
        $('.tool-btn-confirm').parent('li').show();
        $('.tool-btn-cancel').parent('li').show();
    }
}

//�j�M
function Search() {
    CloseReadonly();
    ClearInputs();
}

//�M�ŵe��
function ClearInputs(form) {
    if (form) {
        $(form + ' input').val('');
        $(form + ' select').prop('selectedIndex', 0);
    } else {
        $('#Form input').val('');
        $('#Form select').prop('selectedIndex', 0);
    }
}

// tabs
$(function () {
    $(".tabs-item:first").addClass("is-active");
    $(".tabs-content:first").addClass("is-active");
    $(".tabs-item").click(function () {
        $(this).addClass("is-active");
        $(this).siblings().removeClass("is-active");
        $(".tabs-content").siblings().removeClass("is-active");
        $(".tabs-content").eq($(this).index()).addClass("is-active");
    });
});