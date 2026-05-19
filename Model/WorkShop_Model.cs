using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 小作坊.Model
{
    //车间数据模型
    class WorkShop_Model
    {
        //车间名称
        public string name {  get; set; }

        //工作个数
        public int WorkingCount {  get; set; }

        //等待数量
        public int WaitCount {  get; set; }

        //故障数量
        public int WrongCount {  get; set; }

        //停机数量
        public int StopCount {  get; set; }

        //车间总数量(只读)
        public int TotalCount 
        { 
            get 
            { 
                return WorkingCount + WaitCount + WrongCount + StopCount; 
            } 
        }
    }
}
