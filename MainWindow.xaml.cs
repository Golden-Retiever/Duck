using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using 小作坊.OpCommand;
using 小作坊.UserControls;
using 小作坊.ViewModel;
using 小作坊.Views;

namespace 小作坊
{
    /// <summary>
    /// 视图模型
    /// </summary>
    public partial class MainWindow : Window
    {
        private bool b_s = false;
        MainWindow_VM mainWindow_VM = new MainWindow_VM();

        public MainWindow()
        {
            InitializeComponent();

            this.DataContext = mainWindow_VM;//实例VM模型中的类作为数据源
        }
        #region 车间详情页
        //显示
        private void ShowDetailUC()
        {
            DetailUC detailUC=new DetailUC();
            mainWindow_VM.MonitorUC=detailUC;
            //动画效果(由上而下) 位移 移动时间
            ThicknessAnimation thicknessAnimation = new ThicknessAnimation(new Thickness(0,50,0,-50),new Thickness(0,0,0,0),new TimeSpan(0,0,0,0,4000));
            //透明度
            DoubleAnimation doubleAnimation=new DoubleAnimation(0,1,new TimeSpan(0,0,0,0,4000));
            
            Storyboard.SetTarget(thicknessAnimation,detailUC);
            Storyboard.SetTarget(doubleAnimation,detailUC);
            
            Storyboard.SetTargetProperty(thicknessAnimation, new PropertyPath("Margin"));
            Storyboard.SetTargetProperty(doubleAnimation, new PropertyPath("Opacity"));

            Storyboard storyboard = new Storyboard();
            storyboard.Children.Add(thicknessAnimation);
            storyboard.Children.Add(doubleAnimation);
            storyboard.Begin();
        }
        //进入命令
        public Command ShowDetailCmd 
        {
            get { return new Command(ShowDetailUC); }  
        }
        #endregion
        #region 监控页
        //返回
        private void GoBack()
        {
            MonitorUC monitorUC = new MonitorUC();
            mainWindow_VM.MonitorUC = monitorUC;

            ThicknessAnimation thicknessAnimation = new ThicknessAnimation(new Thickness(0, -50, 0, 50), new Thickness(0, 0, 0, 0), new TimeSpan(0, 0, 0, 0, 4000));
            //透明度
            DoubleAnimation doubleAnimation = new DoubleAnimation(0, 1, new TimeSpan(0, 0, 0, 0, 4000));

            Storyboard.SetTarget(thicknessAnimation, monitorUC);
            Storyboard.SetTarget(doubleAnimation, monitorUC);

            Storyboard.SetTargetProperty(thicknessAnimation, new PropertyPath("Margin"));
            Storyboard.SetTargetProperty(doubleAnimation, new PropertyPath("Opacity"));

            Storyboard storyboard = new Storyboard();
            storyboard.Children.Add(thicknessAnimation);
            storyboard.Children.Add(doubleAnimation);
            storyboard.Begin();
        }
        //返回命令
        public Command GoBackCmd
        {
            get { return new Command(GoBack); }
        }
        #endregion
        #region 页面按钮
        //最小化
        private void MIN_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }
        //最大化
        private void MAX_Click(object sender, RoutedEventArgs e)
        {
            if (b_s) this.WindowState = WindowState.Normal;
            else this.WindowState = WindowState.Maximized;
            b_s = !b_s;
        }
        //关闭应用
        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
        #endregion
        #region 配置页面
        private void ShowSettingWindow()
        {
            SettingWindow sw = new SettingWindow() { Owner = this };
            sw.ShowDialog();
        }
        public Command ShowSettingCmd
        {
            get { return new Command(ShowSettingWindow); }
        }
        #endregion
    }
}