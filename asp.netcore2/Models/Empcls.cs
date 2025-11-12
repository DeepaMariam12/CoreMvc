using System.ComponentModel.DataAnnotations;

namespace asp.netcore2.Models
{
    public class Empcls
    {
        public int empid { set; get; }
        
        public string? empname { set; get; } 
        public string? empaddr { set; get; }
        public string? salary { set; get; }
    }
}
