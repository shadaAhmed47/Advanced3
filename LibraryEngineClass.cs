using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Advanced3
{
    internal class LibraryEngineClass
    {
        public delegate string ProcessTupeDelegate(Book B);
        public static void ProcessBook(List<Book> Books, ProcessTupeDelegate processtype)
        {
            foreach(var ele in Books)
            {
                Console.WriteLine(processtype(ele));
            }
        }
    }
}
