using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SampleProgramDelegate.Class
{
    public delegate int GetAnswer(int Num1, int Num2);
    class Formula
    {
        public static int getSum(int Num1, int Num2) => Num1 + Num2;
    }
}
