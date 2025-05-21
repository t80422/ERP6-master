// 點擊單筆資料
$('.data-item').on('click', function () {
    OpenReadonly();
    getDetail($(this).find('.f-1').text());
    $('.data-item').removeClass('active');
    $(this).addClass('active');
})

// 首筆
$('.tool-btn-first').on('click', function () {
    OpenReadonly();
    getDetail($('.data-item').first().find('.f-1').text());
    $('.data-item').removeClass('active');
    $('.data-item').first().addClass('active');
})

// 末筆
$('.tool-btn-last').on('click', function () {
    OpenReadonly();
    getDetail($('.data-item').last().find('.f-1').text());
    $('.data-item').removeClass('active');
    $('.data-item').last().addClass('active');
})

// 下一筆
$('.tool-btn-next').on('click', function () {
    OpenReadonly();
    var item = $('.data-item.active').length > 0 ? $('.data-item.active').next() : $('.data-item').first();

    if (item.length <= 0) {
        alert("已沒有下一筆資料");
        return;
    }

    getDetail(item.find('.f-1').text());
    $('.data-item').removeClass('active');
    item.addClass('active');
})

// 上一筆
$('.tool-btn-prev').on('click', function () {
    OpenReadonly();
    var item = $('.data-item.active').length > 0 ? $('.data-item.active').prev() : $('.data-item').first();

    if (item.length <= 0) {
        alert("已沒有上一筆資料");
        return;
    }

    getDetail(item.find('.f-1').text());
    $('.data-item').removeClass('active');
    item.addClass('active');
})