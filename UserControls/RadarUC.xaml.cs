using Microsoft.Windows.Themes;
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
using System.Windows.Navigation;
using System.Windows.Shapes;
using 小作坊.Model;

namespace 小作坊.UserControls
{
    /// <summary>
    /// RadarUC.xaml 的交互逻辑
    /// </summary>
    public partial class RadarUC : UserControl
    {
        public RadarUC()
        {
            InitializeComponent();
            //拉伸窗体大小
            SizeChanged += OnSizeChanged;
        }

        private void OnSizeChanged(object sender, SizeChangedEventArgs e)
        {
            Drag();
        }

        //支持数据绑定-数据源
        public List<Radar_Model> ItemSource
        {
            get { return (List<Radar_Model>)GetValue(MyPropertyProperty); }
            set { SetValue(MyPropertyProperty, value); }
        }

        // Using a DependencyProperty as the backing store for MyProperty.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty MyPropertyProperty =
            DependencyProperty.Register("ItemSource", typeof(List<Radar_Model>), typeof(RadarUC));

        //画图方法
        public void Drag()
        {
            if(ItemSource == null||ItemSource.Count==0)
            {
                return;
            }
            //清楚之前画的
            mainCanvas.Children.Clear();
            P1.Points.Clear(); 
            P2.Points.Clear(); 
            P3.Points.Clear();
            P4.Points.Clear();
            P5.Points.Clear();
            //调整大小（正方形）
            double size=Math.Min(RenderSize.Width,RenderSize.Height);
            LayoutRoot.Height= size;
            LayoutRoot.Width= size;
            //半径
            double raduis = size / 2;
            //跨度
            double step = 360.0/ItemSource.Count;
            List<int> width = new List<int>(){ -30, 0, 0, -60,-60 };
            List<int> high = new List<int>() { 0, -10, 0, 0, -10 };
            for(int i = 0; i < ItemSource.Count; i++)
            {
                double x = (raduis - 25) * Math.Cos((step * i - 90) * Math.PI / 180);
                double y = (raduis - 25) * Math.Sin((step * i - 90) * Math.PI / 180);
                //x,y坐标
                //使用的极坐标系-x=圆心+(【极径*第n个点所在角度的余弦值】即x的值),Math.PI/180将度数转为弧度获取三角函数的double类型值
                P1.Points.Add(new Point(raduis+x,raduis+10+y));//y轴增加，圆心降低
                P2.Points.Add(new Point(raduis + 0.75*x, raduis+10 + 0.75*y));
                P3.Points.Add(new Point(raduis + 0.5*x, raduis+10 + 0.5*y));
                P4.Points.Add(new Point(raduis + 0.25*x, raduis+10 + 0.25*y));
                //数据多边形
                P5.Points.Add(new Point(raduis + x * ItemSource[i].Value*0.01, raduis + 10 + y * ItemSource[i].Value*0.01));
                //文字处理
                TextBlock txt= new TextBlock();
                txt.Width = 60;
                txt.FontSize = 10;
                txt.TextAlignment = TextAlignment.Center;
                txt.Text = ItemSource[i].ItemName;
                txt.Foreground = new SolidColorBrush(Color.FromArgb(100,255,255,255));
                txt.SetValue(Canvas.LeftProperty, raduis + (raduis - 10) * Math.Cos((step * i - 90) * Math.PI / 180) + width[i]);//设置左边距
                txt.SetValue(Canvas.TopProperty, raduis + (raduis - 10) * Math.Sin((step * i - 90) * Math.PI / 180) + high[i]);//设置上边距
                mainCanvas.Children.Add(txt);
            }
        }
    } 
}
