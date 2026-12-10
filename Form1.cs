using System;
using System.CodeDom;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Math;

namespace MyCalculator
{

    public partial class MySimpleCalculator : Form
    {
        public MySimpleCalculator()
        {
            InitializeComponent();
            Calculator = new clsCalculator();
        }

        public clsCalculator Calculator;
        public string ScreenDefulteValue = "0";
<<<<<<< HEAD

        private void Result_Click(object sender, EventArgs e)
        { 
            string ScreenTextAfterIgnorMinusToggle = Screen.Text;

            //Remove Minus in the First Text 
            if (Screen.Text[0] == '-')
                 ScreenTextAfterIgnorMinusToggle = Screen.Text.Substring(1);

            short index =(short)ScreenTextAfterIgnorMinusToggle.IndexOf(Calculator.Operator);
            if (index == -1||index==Screen.Text.Length-1) // if Operator is set not found set
=======
        

        private void Result_Click(object sender, EventArgs e)
        { 
            short index =(short) Screen.Text.IndexOf(Calculator.Operator);
            if (index == -1||index==Screen.Text.Length-1) // if Operator is set not found 
>>>>>>> 53d59d5acc589a46f051089f8ceb90914f458ecd
                return;

            Calculator.Num2 = Convert.ToSingle(ScreenTextAfterIgnorMinusToggle.Substring(index+1));
            Screen.Text = "";
            Screen.Text += Calculator.Result();
            Calculator.Operator = 'n'; // reset operator

        }
<<<<<<< HEAD

=======
     
>>>>>>> 53d59d5acc589a46f051089f8ceb90914f458ecd
        void ChangeOperator(object sender, EventArgs e)
        {
            char newOperator = Convert.ToChar((sender as Button).Tag); //Get Operator char From Tag In Button
            if (Screen.Text != "")
            {
                if (Calculator.Operator == 'n')
                {
                    Calculator.Num1 = Convert.ToSingle(Screen.Text);
                    Calculator.Operator = newOperator;
                    Screen.Text += Calculator.Operator;
                }
                else if (Calculator.Operator != newOperator)
                {
                    Screen.Text = Screen.Text.Replace(Calculator.Operator, newOperator);
                    Calculator.Operator = newOperator;
                }
            }
        }

        private void Clear_Click(object sender, EventArgs e)
        {
            Calculator.Clear();
            Screen.Text = "";
        }

        private void button_Click(object sender, EventArgs e)
        {
            Screen.Text += (sender as Button).Text;
        }
        private void Dote_Click(object sender, EventArgs e)
        {
            Screen.Text += '.';
        }


        private void Back_Click_1(object sender, EventArgs e)
        {
            int ScreenTextLength = Screen.Text.Length;
            if (ScreenTextLength == 0)
                return;
            else
            {
                switch(Screen.Text[ScreenTextLength-1])
                {
                    case '-':
                    case '+':
                    case 'x':
                    case '÷':
                        Calculator.Operator = 'n';
                        break;
                    default:
                        break;
                }
                Screen.Text = Screen.Text.Remove(ScreenTextLength-1);
            }

        }

        private void plusOrMinusToggle_Click(object sender, EventArgs e)
        {
            if (Screen.Text == "")
                return;
            if (Screen.Text[0] != '-')
                Screen.Text=Screen.Text.Insert(0, "-");
            else
                Screen.Text =Screen.Text.Substring(1);
        }
    }
   

}

    
