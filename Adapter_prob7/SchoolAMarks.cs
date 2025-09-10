using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Adapter_prob7
{
    public class SchoolAMarks : IMarksService
    {
        private int marks;

        public SchoolAMarks(int marks)
        {
            this.marks = marks;
        }

        public void DisplayMarks()
        {
            Console.WriteLine($"Student scored {marks}");
        }
    }
}
