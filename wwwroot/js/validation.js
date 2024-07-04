//驗證數字
function setupNumbericInput(id, maxLength) {
    var input = document.getElementById(id);

    if (!input) return;

    input.addEventListener('keypress', function (e) {
        var charCode = (e.which) ? e.which : e.keyCode;

        if (charCode > 31 && (charCode < 48 || charCode > 57)) {
            e.preventDefault();
        }
    });

    input.addEventListener('input', function (e) {
        this.value = this.value.replace(/[^0-9]/g, '');

        if (maxLength && this.value.length > maxLength) {
            this.value = this.value.slice(0, maxLength);
        }
    });

    input.addEventListener('paste', function (e) {
        e.preventDefault();
        var pastedData = (e.clipboardData || window.clipboardData).getData('text');
        pastedData = pastedData.replace(/[^0-9]/g, '');
        if (maxLength) {
            pastedData = pastedData.slice(0, maxLength);
        }
        this.value = pastedData;
    })
}

//驗證電話
function setupPhoneInput(inputId) {
    const input = document.getElementById(inputId);
    if (!input) return;

    input.addEventListener('input', function () {
        // 只保留數字和連字符
        let phoneNumber = this.value.replace(/[^\d-]/g, '');

        // 限制長度在14位以內
        if (phoneNumber.length > 14) {
            phoneNumber = phoneNumber.slice(0, 14);
        }

        // 更新輸入框的值
        this.value = phoneNumber;
    });
}

//驗證傳真
function setupFaxInput(inputId) {
    var input = document.getElementById(inputId);
    if (!input) return;

    input.addEventListener('input', function (e) {
        var number = this.value.replace(/[^\d-]/g, '');
        number = number.replace(/--+/g, '-').replace(/^-/, '').replace(/-$/, '');

        if (/^0\d{1,3}-?\d{5,8}$/.test(number)) {
            if (number.indexOf('-') === -1) {
                var parts = number.match(/^(0\d{1,3})(\d{5,8})$/);
                if (parts) {
                    number = parts[1] + '-' + parts[2];
                }
            }
        }

        this.value = number.slice(0, 12);  // 限制最大長度為12
    });
}