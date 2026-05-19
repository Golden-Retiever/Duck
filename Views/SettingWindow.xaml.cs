using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace 小作坊.Views
{
    /// <summary>
    /// SettingWindow.xaml 的交互逻辑
    /// </summary>
    public partial class SettingWindow : Window
    {
        public SettingWindow()
        {
            InitializeComponent();
        }

        //定位到配置页面相应位置
        private void RadioButton_Click(object sender, RoutedEventArgs e)
        {
            string tag = "";
            var btn=sender as RadioButton;
            if(btn != null )
            {
                tag = btn.Tag.ToString();
            }
            frame.Navigate(new Uri("pack://application:,,,/小作坊;component/Views/SettingPage.xaml#"+(sender as RadioButton)?.Tag.ToString(),UriKind.Absolute));
        }
    }
}
