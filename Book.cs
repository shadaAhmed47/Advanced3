using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Advanced3
{
    public delegate void WelcomeMessage(string name);
    public class Book
    {
        public  string ISBN { get; set; }
        public  string Title { get; set; }
        public  string[] Authors { get; set; }
        public  decimal Price { get; set; }
        public  Book(string _ISBN, string _Title, string[] _Authors, decimal _Price)
        {
           
            ISBN= _ISBN;
            Title= _Title;
            Authors= _Authors;
            Price= _Price;
        }
        public override string ToString()
        {
            return $"{ISBN} {Title} {Authors} {Price}";
        }
    }
}
