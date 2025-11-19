using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



    public class ParameterDemo
    {
        public void Increase(ref int number)
        {
            number += 10;
        }

        public void GetFullName(out string fullname)
        {
            fullname = "Himal Raskoti";
        }

        public int SumAll(params int[] numbers)
        {
            return numbers.Sum();
        }
    }


