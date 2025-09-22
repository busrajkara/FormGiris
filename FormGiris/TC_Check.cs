using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace KutuphaneProje
{
    internal class TC_Check
    {
        private int[] numbers;
        private int[] tc;

        public void setTC(char[] _tc)
        {
            tc = new int[_tc.Length];

            for (int i = 0; i < _tc.Length; i++)
            {
                tc[i] = Convert.ToInt32(Char.GetNumericValue(_tc[i]));
            }
        }

        public bool getCheck()
        {
            if (checkMethod_0() && checkMethod_1() && checkMethod_2() && checkMethod_3() && checkMethod_4())
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        private void convertToArrays(int calculus)
        {
            string number = "" + calculus;
            char[] numbers = number.ToCharArray();

            this.numbers = new int[numbers.Length];

            for (int i = 0; i < numbers.Length; i++)
            {
                this.numbers[i] = Convert.ToInt32(Char.GetNumericValue(numbers[i]));
            }
        }

        private bool checkMethod_0()
        {
            if (tc.Length == 11)
            {
                return true;
            }

            return false;
        }

        private bool checkMethod_1()
        {
            int num1 = 0, num2 = 0;

            for (int i = 0; i < 9; i++)
            {
                if (i == 0)
                {
                    num1 += tc[i];
                }
                else if (i % 2 == 0)
                {
                    num1 += tc[i];
                }
                else
                {
                    num2 += tc[i];
                }
            }

            int calculus = (num1 * 7) + (num2 * 9);
            convertToArrays(calculus);

            if (tc[9] == numbers[numbers.Length - 1])
            {
                return true;
            }

            return false;
        }

        private bool checkMethod_2()
        {
            int num1 = 0, num2 = 0;

            for (int i = 0; i < 9; i++)
            {
                if (i == 0)
                {
                    num1 += tc[i];
                }
                else if (i % 2 == 0)
                {
                    num1 += tc[i];
                }
                else
                {
                    num2 += tc[i];
                }
            }

            int calculus = (num1 * 7) - num2;
            convertToArrays(calculus);

            if (tc[9] == numbers[numbers.Length - 1])
            {
                return true;
            }

            return false;
        }

        private bool checkMethod_3()
        {
            int num1 = 0;

            for (int i = 0; i < 9; i++)
            {
                if (i == 0)
                {
                    num1 += tc[i];
                }
                else if (i % 2 == 0)
                {
                    num1 += tc[i];
                }
            }

            int calculus = num1 * 8;
            convertToArrays(calculus);

            if (tc[10] == numbers[numbers.Length - 1])
            {
                return true;
            }

            return false;
        }

        private bool checkMethod_4()
        {
            int num1 = 0;

            for (int i = 0; i < 10; i++)
            {
                num1 += tc[i];
            }

            convertToArrays(num1);

            if (tc[10] == numbers[numbers.Length - 1])
            {
                return true;
            }

            return false;
        }
    }
}
