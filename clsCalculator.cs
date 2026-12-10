using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyCalculator
{
    public class clsCalculator
    {
        float _Num1 = 0;
        float _Num2 = 0;
        char _Operator = 'n';

        public clsCalculator()
        {
            _Num1 = 0;
            _Num2 = 0;
            _Operator = 'n';
        }
        public float Num1
        {
            get { return _Num1; }
            set { _Num1 = value; }
        }
        public float Num2
        {
            get { return _Num2; }
            set { _Num2 = value; }
        }
        public char Operator
        {
            get { return _Operator; }
            set { _Operator = value; }
        }
        public float Result()
        {
            return SempleCalculator(_Num1, _Num2, _Operator);
        }

        public static float SempleCalculator(float num1, float num2, char op)
        {
            switch (op)
            {
                case '+': return num1 + num2;
                case '-': return num1 - num2;
                case '÷': return num1 / num2;
                case 'x': return num1 * num2;
            }
            return 0;
        }

        public void Clear()
        {
            _Num1 = 0;
            _Num2 = 0;
            _Operator = 'n';
        }
    }

}

