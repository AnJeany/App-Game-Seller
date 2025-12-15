using AppGameSeller.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace AppGameSeller
{
    public static class Session
    {
        // Biến này sẽ lưu thông tin người đang đăng nhập
        public static User CurrentUser { get; set; }
    }
}
