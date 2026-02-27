using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GoRegister.ApplicationCore.Domain.Approval
{
    public class FilterModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    public class filter
    {
        public string id { get; set; }
        public string label { get; set; }
        public string type { get; set; }
        public string input { get; set; }
        public string description { get; set; }
        public string[] operators { get; set; }
        public Dictionary<string,string> values { get; set; }
        public validations validation { get; set; }
        public string plugin { get; set; }
        public pluginconfig plugin_config { get; set; }
    }    
    public class validations
    {
        public int? min { get; set; }
        public float? step { set; get; }
        public string format { get; set; }
    }
    public class pluginconfig
    {
        public string format { get; set; }
        public string todayBtn { get; set; }
        public bool? todayHighlight { get; set; }
        public bool? autoclose { get; set; }
    }



}
