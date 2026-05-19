using System;
using System.Collections.Generic;
using System.ComponentModel;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace 小作坊.UserControls
{
    /// <summary>
    /// RingUC.xaml 的交互逻辑
    /// </summary>
    public partial class RingUC : UserControl
    {
        public RingUC()
        {
            InitializeComponent();
            grid.SizeChanged += RingUC_SizeChanged;
        }
        #region 依赖-数据百分比
        public double PercentValue
        {
            get { return (double)GetValue(PercentValueProperty); }
            set { SetValue(PercentValueProperty, value); }
        }
        // Using a DependencyProperty as the backing store for PercentValue.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty PercentValueProperty =
            DependencyProperty.Register("PercentValue", typeof(double), typeof(RingUC));
        #endregion

        private void RingUC_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            Drug();
        }
        //画圆环
        private void Drug()
        {
            grid.Width=Math.Min(RenderSize.Width, RenderSize.Height);
            grid.Height = Math.Max(RenderSize.Width, RenderSize.Height);
            double raduis = grid.Width / 2;

            double x=raduis+(raduis-3)*Math.Cos((PercentValue%100*3.6-90)*Math.PI/180);
            double y= raduis + (raduis - 3) * Math.Sin((PercentValue % 100 * 3.6 - 90) * Math.PI / 180);

            int Is50 = PercentValue < 50 ? 0 : 1;
            //移动路径 M-移动 A-画弧
            string pathStr = $"M{raduis + 0.01} 3A{raduis - 3} {raduis-3} 0 {Is50} 1 {x} {y}";//Path中A命令：弧线画法-起点，半径，...，顺逆时针 终点
            var converter=TypeDescriptor.GetConverter(typeof(Geometry));
            path.Data = (Geometry)converter.ConvertFrom(pathStr);
        }
    }
}
