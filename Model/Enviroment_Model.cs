using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 小作坊.Model
{
    //环境信息
    class Enviroment_Model : INotifyPropertyChanged
    {
        //环境项名称
        private string _EnItemName;
        public string EnItemName 
        {
            get { return _EnItemName; }
            set
            {
                _EnItemName = value;
                if (PropertyChanged != null)
                {
                    PropertyChanged(this, new PropertyChangedEventArgs("EnItemName"));
                }
            }
        }

        //环境项值
        private int _EnItemValue;
        public int EnItemValue 
        {
            get { return _EnItemValue; }
            set
            {
                _EnItemValue = value;
                if (PropertyChanged != null)
                {
                    PropertyChanged(this, new PropertyChangedEventArgs("EnItemValue"));
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
    }
}
