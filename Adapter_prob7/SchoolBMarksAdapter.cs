using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Adapter_prob7
{
    public class SchoolBMarksAdapter : IMarksService
    {
        private readonly SchoolBData _schoolBData;

        public SchoolBMarksAdapter(SchoolBData schoolBData)
        {
            _schoolBData = schoolBData;
        }

        public void DisplayMarks()
        {
            Console.WriteLine($"Student scored {_schoolBData.Score}");
        }
    }
}
