$(function () {
  $('.custom-file-input').on('change', function () {
    let fileName = $(this).val().split('\\').pop();
    $(this).next('.custom-file-label').addClass('selected').html(fileName);
  });

  // Xử lý Upload qua AJAX
  $('#uploadExamForm').on('submit', function (e) {
    e.preventDefault();

    let formElement = $(this)[0];
    let formData = new FormData(document.getElementById('uploadExamForm'));
    let btn = $('#btnUpload');
    let progress = $('#uploadProgress');
    let progressBar = progress.find('.progress-bar');

    // Vô hiệu hóa nút và hiện progress
    btn.prop('disabled', true).html('<i class="fas fa-spinner fa-spin"></i> Đang xử lý...');
    progress.removeClass('d-none');
    progressBar.css('width', '50%'); // Giả lập tiến trình ban đầu

    $.ajax({
      url: '/api/ExamAPI/upload',
      type: 'POST',
      data: formData,
      processData: false,
      contentType: false,
      success: function (response) {
        progressBar.css('width', '100%');
        alert('Thành công: ' + (response.message || 'Đã tạo đề thi'));
        window.location.href = '/Exam';
      },
      error: function (xhr) {
        btn.prop('disabled', false).html('<i class="fas fa-upload mr-1"></i> Thử lại');
        progress.addClass('d-none');
        progressBar.css('width', '0%');
        alert('Lỗi: ' + (xhr.responseText || 'Có lỗi xảy ra'));
      },
    });
  });
});
