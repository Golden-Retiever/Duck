using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using 小作坊.UserControls;
using System.Windows.Threading;
using 小作坊.Model;
using System.IO.Ports;

namespace 小作坊.ViewModel
{
    class MainWindow_VM : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        public MainWindow_VM()
        {
            #region 初始化时间字符串
            TimeStr = DateTime.Now.ToString("HH:mm");

            // 启动计时器，每秒更新
            var timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += (s, e) => TimeStr = DateTime.Now.ToString("HH:mm");
            timer.Start();
            #endregion
            #region 初始化环境监控数据
            EnviromentList = new List<Enviroment_Model>();

            EnviromentList.Add(new Enviroment_Model { EnItemName = "养生按摩仪", EnItemValue = 0 });
            EnviromentList.Add(new Enviroment_Model { EnItemName = "养生按摩仪", EnItemValue = 0 });
            EnviromentList.Add(new Enviroment_Model { EnItemName = "养生按摩仪", EnItemValue = 0 });
            EnviromentList.Add(new Enviroment_Model { EnItemName = "养生按摩仪", EnItemValue = 0 });
            EnviromentList.Add(new Enviroment_Model { EnItemName = "养生按摩仪", EnItemValue = 0 });
            EnviromentList.Add(new Enviroment_Model { EnItemName = "养生按摩仪", EnItemValue = 0 });
            EnviromentList.Add(new Enviroment_Model { EnItemName = "养生按摩仪", EnItemValue = 0 });
            EnviromentList.Add(new Enviroment_Model { EnItemName = "养生按摩仪", EnItemValue = 0 });
            EnviromentList.Add(new Enviroment_Model { EnItemName = "养生按摩仪", EnItemValue = 0 });
            EnviromentList.Add(new Enviroment_Model { EnItemName = "养生按摩仪", EnItemValue = 0 });

            #region 从设备读取环境数据
            Task.Run(() =>
            {
                while (true)
                {
                    using (SerialPort serialPort = new SerialPort("COM1", 9600, Parity.None, 8, StopBits.One))
                    {
                        serialPort.Open();
                        Modbus.Device.IModbusSerialMaster master = Modbus.Device.ModbusSerialMaster.CreateRtu(serialPort);

                        //功能码03
                        ushort[] value = master.ReadHoldingRegisters(1, 0, 7);//从设备地址，寄存器起始地址，寄存器个数

                        for (int i = 0; i < 7; i++)
                        {
                            EnviromentList[i].EnItemValue = value[i];
                        }
                    }
                }
            });
            #endregion
            #endregion
            #region 初始化报警列表
            AlarmList = new List<Alarm_Model>();
            AlarmList.Add(new Alarm_Model { ID="01",Msg="温度过高",Time="2309",Duration=3});
            AlarmList.Add(new Alarm_Model { ID = "02", Msg = "温度过高", Time = "2309", Duration = 3 });
            AlarmList.Add(new Alarm_Model { ID = "03", Msg = "温度过高", Time = "2309", Duration = 3 });
            AlarmList.Add(new Alarm_Model { ID = "04", Msg = "温度过高", Time = "2309", Duration = 3 });
            #endregion
            #region 初始化设备模型
            DeviceList= new List<Device_Model>();
            DeviceList.Add(new Device_Model { DeviceItem="琼浆液",Value=1.22});
            DeviceList.Add(new Device_Model { DeviceItem = "01", Value = 1.22 });
            DeviceList.Add(new Device_Model { DeviceItem = "01", Value = 1.22 }); 
            DeviceList.Add(new Device_Model { DeviceItem = "01", Value = 1.22 });
            DeviceList.Add(new Device_Model { DeviceItem = "01", Value = 1.22 });
            DeviceList.Add(new Device_Model { DeviceItem = "01", Value = 1.22 });
            DeviceList.Add(new Device_Model { DeviceItem = "01", Value = 1.22 });
            DeviceList.Add(new Device_Model { DeviceItem = "01", Value = 1.22 });
            #endregion
            #region 初始化雷达模型
            RadarList = new List<Radar_Model>();
            RadarList.Add(new Radar_Model { ItemName="排烟风机",Value=89});
            RadarList.Add(new Radar_Model { ItemName = "排烟风机1", Value = 9 });
            RadarList.Add(new Radar_Model { ItemName = "排烟风机2", Value = 34 });
            RadarList.Add(new Radar_Model { ItemName = "排烟风机3", Value = 76 });
            RadarList.Add(new Radar_Model { ItemName = "排烟风机4", Value = 400 });
            #endregion
            #region 初始化人员缺岗信息
            StaffList = new List<Staff_Model>();
            StaffList.Add(new Staff_Model { StaffName="三儿",Position="技术员",AbsentWork=365});
            StaffList.Add(new Staff_Model { StaffName = "三儿", Position = "技术员", AbsentWork = 36 });
            StaffList.Add(new Staff_Model { StaffName = "三儿", Position = "技术员", AbsentWork = 35 });
            StaffList.Add(new Staff_Model { StaffName = "三儿", Position = "技术员", AbsentWork = 95 });
            StaffList.Add(new Staff_Model { StaffName = "三儿", Position = "技术员", AbsentWork = 165 });
            #endregion
            #region 初始化车间数据模型
            WorkShopList= new List<WorkShop_Model>();
            WorkShopList.Add(new WorkShop_Model { name="贴片车间",WorkingCount=32,WaitCount=21,WrongCount=5,StopCount=20});
            WorkShopList.Add(new WorkShop_Model { name = "贴片车间", WorkingCount = 32, WaitCount = 21, WrongCount = 5, StopCount = 20 });
            WorkShopList.Add(new WorkShop_Model { name = "贴片车间", WorkingCount = 32, WaitCount = 21, WrongCount = 5, StopCount = 20 });
            WorkShopList.Add(new WorkShop_Model { name = "贴片车间", WorkingCount = 32, WaitCount = 21, WrongCount = 5, StopCount = 20 });
            #endregion
            #region 初始化机台集合属性
            MachineList= new List<Machine_Model>();
            Random random = new Random();//随机数对象
            for(int i = 0; i < 20; i++)
            {
                int plan=random.Next(100,1000);//计划量：100~1000随机选
                int finished=random.Next(0,plan);//完成量
                MachineList.Add(new Machine_Model
                {
                    MachineName = "焊接机-" + (i + 1),
                    FinishedCount = finished,
                    PlanCount = plan,
                    Status = "作业中",
                    OrderNo = "H2026-" + (i + 1)
                });
            }
            #endregion
        }

        #region 监控用户控件
        private UserControl _MonitorUC;
        public UserControl MonitorUC
        {
            get 
            {
                if (_MonitorUC == null) _MonitorUC = new MonitorUC();
                return _MonitorUC; 
            }
            set 
            { 
                _MonitorUC = value; 
                if(PropertyChanged != null)
                {
                    PropertyChanged(this, new PropertyChangedEventArgs("MonitorUC"));
                }
            }
        }
        #endregion
        #region 时间
        //时间
        private string _TimeStr;
        public string TimeStr 
        {
            get 
            {
                return DateTime.Now.ToString("HH:mm");
            }
            set
            {
                _TimeStr = value;
                if (PropertyChanged != null)
                {
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(TimeStr)));
                }
            }
        }
        //日期
        public string DateStr
        {
            get
            {
                return DateTime.Now.ToString("yyyy-MM-dd");
            }
        }
        //星期
        public string WeekStr
        {
            get
            {
                int index=(int) DateTime.Now.DayOfWeek;
                string[] week = new string[7] { "星期日", "星期一", "星期二", "星期三", "星期四", "星期五", "星期六" };
                return week[index];
            }
        }
        #endregion
        #region 机器计数
        //机器总数
        private string _MachineCount="0298";
        public string MachineCount
        {
            get { return _MachineCount; }
            set 
            { 
                _MachineCount = value;
                if (PropertyChanged != null)
                {
                    PropertyChanged(this, new PropertyChangedEventArgs("MachineCount"));
                }
            }
        }
        //生产计数
        private string _ProductCount="1643";
        public string ProductCount
        {
            get { return _ProductCount; }
            set
            {
                _ProductCount = value;
                if (PropertyChanged != null)
                {
                    PropertyChanged(this, new PropertyChangedEventArgs("ProductCount"));
                }
            }
        }
        //不良计数
        private string _BadCount = "12";
        public string BadCount
        {
            get { return _BadCount; }
            set
            {
                _BadCount = value;
                if(PropertyChanged != null)
                {
                    PropertyChanged(this, new PropertyChangedEventArgs("BadCount"));
                }
            }
        }
        #endregion
        #region 环境监控数据
        private List<Enviroment_Model> _EnviromentList;
        public List<Enviroment_Model> EnviromentList
        {
            get { return _EnviromentList; }
            set
            {
                _EnviromentList = value;
                if (PropertyChanged != null)
                {
                    PropertyChanged(this, new PropertyChangedEventArgs("EnviromentList"));
                }
            }
        }
        #endregion
        #region 报警信息
        private List<Alarm_Model> _AlarmList;
        public List<Alarm_Model> AlarmList
        {
            get { return _AlarmList; }
            set
            {
                _AlarmList = value;
                if (PropertyChanged != null)
                {
                    PropertyChanged(this, new PropertyChangedEventArgs("AlarmList"));
                }
            }
        }
        #endregion
        #region 设备模型
        private List<Device_Model> _DeviceList;
        public List<Device_Model> DeviceList
        {
            get { return _DeviceList; }
            set
            {
                _DeviceList = value;
                if (PropertyChanged != null)
                {
                    PropertyChanged(this, new PropertyChangedEventArgs("DeviceList"));
                }
            }
        }
        #endregion
        #region 雷达模型
        private List<Radar_Model> _RadarList;
        public List<Radar_Model> RadarList
        {
            get { return _RadarList; }
            set
            {
                _RadarList = value;
                if(PropertyChanged != null)
                {
                    PropertyChanged(this, new PropertyChangedEventArgs("RadarList"));
                }
            }
        }
        #endregion
        #region 员工缺岗
        private List<Staff_Model> _StaffList;
        public List<Staff_Model> StaffList
        {
            get { return _StaffList; }
            set
            {
                _StaffList = value;
                if (PropertyChanged != null)
                {
                    PropertyChanged(this, new PropertyChangedEventArgs("StaffList"));
                }
            }
        }
        #endregion
        #region 车间数据模型
        private List<WorkShop_Model> _WorkShopList;
        public List<WorkShop_Model> WorkShopList
        {
            get { return  _WorkShopList; }
            set
            {
                _WorkShopList = value;
                if(PropertyChanged!= null)
                {
                    PropertyChanged(this, new PropertyChangedEventArgs("WorkShopList"));
                }
            }
        }
        #endregion
        #region 机台集合属性
        private List<Machine_Model> _MachineList;
        public List<Machine_Model> MachineList
        {
            get { return _MachineList; }
            set
            {
                _MachineList = value;
                if(PropertyChanged!=null)
                {
                    PropertyChanged(this, new PropertyChangedEventArgs("MachineList"));
                }
            }
        }
        #endregion
    }
}
