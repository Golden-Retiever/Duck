using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace 小作坊.OpCommand
{
    public class Command : ICommand
    {
        //定义委托
        private Action _action;
        //构造函数 接受方法
        public Command(Action action)
        {
            this._action = action;
        }
        public event EventHandler? CanExecuteChanged;

        //是否可以执行
        public bool CanExecute(object? parameter)
        {
            return true;
        }

        //执行方法
        public void Execute(object? parameter)
        {
            if (_action != null)
            {
                _action();
            }
        }
    }
}
