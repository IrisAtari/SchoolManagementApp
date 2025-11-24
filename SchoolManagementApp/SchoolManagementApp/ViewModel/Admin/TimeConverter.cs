using System;
using System.Globalization;
using System.Windows.Data;

namespace SchoolManagementApp
{
    // Chuyển đổi giữa TimeSpan (Model) <-> DateTime (View)
    public class TimeConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // Từ Model (TimeSpan) -> Hiển thị lên View (DateTime)
            if (value is TimeSpan time)
            {
                return DateTime.Today.Add(time); // Gán giờ vào ngày hôm nay để TimePicker hiểu
            }
            return null;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // Từ View (DateTime) -> Lưu vào Model (TimeSpan)
            if (value is DateTime date)
            {
                return date.TimeOfDay; // Chỉ lấy phần giờ
            }
            return TimeSpan.Zero;
        }
    }
}