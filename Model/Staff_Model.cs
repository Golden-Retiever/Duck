using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.RightsManagement;
using System.Text;
using System.Threading.Tasks;

namespace 小作坊.Model
{
    internal class Staff_Model
    {
        //缺岗员工模型
        //姓名
        public string StaffName {  get; set; }
        //职位
        public string Position {  get; set; }
        //缺岗次数
        public int AbsentWork {  get; set; }
        //条显示宽度
        public double ShowWidth 
        {
            get { return AbsentWork * 0.7; }
        }
    }
}
