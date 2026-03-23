namespace exam_webs.Models.TokenAuth
{
   /// <summary>
   /// Kết quả trả về sau khi xác thực thành công
   /// </summary>
   public class AuthenticateResultModel
   {
      /// <summary>
      /// Mã token truy cập (JWT)
      /// </summary>
      public string AccessToken { get; set; }

      /// <summary>
      /// Mã token đã được mã hóa
      /// </summary>
      public string EncryptedAccessToken { get; set; }

      /// <summary>
      /// Thời gian hết hạn của token (s)
      /// </summary>
      public int ExpireInSeconds { get; set; }

      /// <summary>
      /// ID của người dùng đã đăng nhập
      /// </summary>
      public long UserId { get; set; }
   }
}
