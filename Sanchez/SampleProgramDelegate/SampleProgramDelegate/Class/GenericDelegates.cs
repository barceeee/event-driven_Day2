using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SampleProgramDelegate.Class
{
    public delegate x DisplayOutput<x>(x arg);
    class GenericDelegates
    {
        public static string getMessage(string msg) => msg;
    }
}
