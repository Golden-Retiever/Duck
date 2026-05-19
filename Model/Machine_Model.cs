using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.RightsManagement;
using System.Text;
using System.Threading.Tasks;

namespace 小作坊.Model
{
    public class Machine_Model
    {
        public string MachineName { get; set; }

        //状态
        public string Status { get; set; }
        
        //计划任务数量
        public int PlanCount { get; set; }
        
        //已完成任务数量
        public int FinishedCount { get; set; }
        
        //工单编号
        public string OrderNo {  get; set; }
        
        //完成比例（只读）
        public double Percent
        {
            get {  return FinishedCount*100.0/PlanCount; } //被除数不能为0,*100.0的位置很重要。为0会导致Percnt=NAN,double无法正常显示,影响绑定.
        }
    }
}
