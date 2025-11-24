using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media; // Để dùng Brushes

namespace SchoolManagementApp.Converters // Nhớ check namespace này cho đúng với project của bạn
{
    public class StatusColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string status = value as string;

            if (string.IsNullOrEmpty(status)) return Brushes.Gray;

            switch (status)
            {
                case "Chưa diễn ra":
                case "Đã lên lịch":
                    return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFA726")); // Cam

                case "Đang diễn ra":
                case "Đang sử dụng":
                case "Hoạt động":
                    return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#66BB6A")); // Xanh lá

                case "Đã kết thúc":
                case "Trống":
                    return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#BDBDBD")); // Xám

                case "Hoãn thi":
                case "Hỏng":
                case "Bảo trì":
                    return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#EF5350")); // Đỏ

                default:
                    return Brushes.Transparent; // Mặc định
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}