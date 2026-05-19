using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 小作坊.Model
{
    //报警数据模型
    internal class Alarm_Model
    {
        public string ID { get; set; }
        public string Msg { get; set; }
        public string Time { get; set; }
        public int Duration {  get; set; }
        
    }
}
