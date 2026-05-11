using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WF_Do_An
{
    internal class Solve
    {

        public static List<string> History = new List<string>();
        public static int MaxHistory = 10;
        public static double Ans = 0;

        public static string Input(string input)
        {
            input = input.Replace(" ", "");
            input = input.Replace("Ans", "A");

            input = input.Replace("×", "*");
            input = input.Replace("÷", "/");

            input = NormalizeUnaryMinus(input);
            return input;
        }
        static string NormalizeUnaryMinus(string infix) //xử lí dâu âm
        {
            string result = "";

            for (int i = 0; i < infix.Length; i++)
            {
                if (infix[i] == '-' && (i == 0 || infix[i - 1] == '(' || IsOperator(infix[i - 1])))
                {
                    // case -(...)
                    if (i + 1 < infix.Length && infix[i + 1] == '(')
                    {
                        result += "(0-(";
                        i++; // skip '('
                        int count = 1;

                        while (i + 1 < infix.Length && count > 0)
                        {
                            i++;
                            if (infix[i] == '(') count++;
                            else if (infix[i] == ')') count--;

                            result += infix[i];
                        }

                        result += ")";
                    }
                    else
                    {
                        result += "(0-";
                        i++;

                        while (i < infix.Length && (char.IsDigit(infix[i]) || infix[i] == '.'))
                        {
                            result += infix[i];
                            i++;
                        }

                        result += ")";
                        i--;
                    }
                }
                else
                {
                    result += infix[i];
                }
            }

            return result;
        }

        static int Priority(char op)
        {
            if (op == '+' || op == '-') return 1;
            if (op == '*' || op == '/' || op == '÷') return 2;
            if (op == '^') return 3;
            if (op == '!' || op == '%' || op == '√') return 4;
            return 0;
        }

        static bool IsOperator(char c)
        {
            return (c == '+' || c == '-' || c == '*' || c == '×' || c == '/' || c == '÷' || c == '^' || c == '!' || c == '%' || c == '√');
        }

        public static string InfixToPostfix(string infix)
        {
            infix = Input(infix);
            MyStack stack = new MyStack();
            List<string> postfix = new List<string>();

            for (int i = 0; i < infix.Length; i++)
            {
                char c = infix[i];

                // nhân ngầm
                if (i > 0)
                {
                    char prev = infix[i - 1];

                    if ((char.IsDigit(prev) || prev == ')' || prev == '!' || prev == '%' || prev == 'A') &&
                        (c == '(' || char.IsDigit(c) || c == 'A'))
                    {
                        while (!stack.IsEmpty() && Priority((char)stack.Peek()) >= Priority('*'))
                        {
                            postfix.Add(stack.Pop().ToString());
                        }
                        stack.Push('*');
                    }
                }

                // số hoặc A
                if ((char.IsDigit(c) || c == '.' || c == 'A'))
                {
                    if (c == 'A')
                    {
                        postfix.Add("A");
                        continue;
                    }

                    string number = "";

                    if (c == '.' && i + 1 < infix.Length && char.IsDigit(infix[i + 1]))
                    {
                        number = "0.";
                        i++;
                    }

                    while (i < infix.Length && (char.IsDigit(infix[i]) || infix[i] == '.'))
                    {
                        number += infix[i];
                        i++;
                    }

                    i--;
                    postfix.Add(number);
                }
                else if (c == '(')
                {
                    stack.Push(c);
                }
                else if (c == ')')
                {
                    bool found = false;

                    while (!stack.IsEmpty())
                    {
                        char top = (char)stack.Pop();
                        if (top == '(')
                        {
                            found = true;
                            break;
                        }
                        postfix.Add(top.ToString());
                    }

                    if (!found)
                    {
                        return null;
                    }
                }
                else if (IsOperator(c))
                {
                    while (!stack.IsEmpty() && (char)stack.Peek() != '(' &&
                          (Priority((char)stack.Peek()) > Priority(c) ||
                          (Priority((char)stack.Peek()) == Priority(c) && c != '^')))
                    {
                        postfix.Add(stack.Pop().ToString());
                    }
                    stack.Push(c);
                }
            }

            while (!stack.IsEmpty())
            {
                char top = (char)stack.Pop();

                if (top == '(')
                {
                    return null;
                }

                postfix.Add(top.ToString());
            }

            string result = "";
            for (int i = 0; i < postfix.Count; i++)
            {
                result += postfix[i];
                if (i < postfix.Count - 1)
                    result += " ";
            }

            return result;
        }

        public static double TinhPostfix(string postfix)
        {
            MyStack stack = new MyStack();
            string[] tokens = postfix.Split(' ');

            foreach (string token in tokens)
            {
                if (token == "") continue;

                if (token == "A")
                {
                    stack.Push(Ans);
                }
                else if (double.TryParse(token, out double num))
                {
                    stack.Push(num);
                }
                else if (token.Length == 1 && IsOperator(token[0]))
                {
                    char c = token[0];

                    if (c == '!' || c == '%' || c == '√')
                    {
                        if (stack.Count() < 1)
                        {
                            return double.NaN;
                        }

                        double a = (double)stack.Pop();
                        double kq = 0;

                        if (c == '!')
                        {
                            if (a < 0 || a != Math.Floor(a))
                            {
                                return double.NaN; // hoặc throw
                            }
                            kq = Factorial((int)a);
                        }
                        if (c == '%') kq = a / 100.0;
                        if (c == '√')
                        {
                            if (a < 0)
                            {
                                return double.NaN;
                            }
                            kq = Math.Sqrt(a);
                        }

                        stack.Push(kq);
                    }
                    else
                    {
                        if (stack.Count() < 2)
                        {
                            return double.NaN;
                        }

                        double b = (double)stack.Pop();
                        double a = (double)stack.Pop();

                        double kq = 0;

                        if (c == '+') kq = a + b;
                        if (c == '-') kq = a - b;
                        if (c == '*' || c == '×') kq = a * b;
                        if (c == '/' || c == '÷')
                        {
                            if (b == 0)
                            {
                                return double.NaN;
                            }
                            kq = a / b;
                        }
                        if (c == '^') kq = Math.Pow(a, b);

                        stack.Push(kq);
                    }
                }
            }

            if (stack.Count() != 1)
            {
                return double.NaN;

            }

            double result = (double)stack.Pop();
            Ans = result;
            return result;
        }

        public static double Result(string infix)
        {
            string postfix = InfixToPostfix(infix);

            if (postfix == null)
            {
                return double.NaN;
            }

            return TinhPostfix(postfix);
        }

        public static string ResultString(string infix)
        {
            double result = Result(infix);

            if (double.IsNaN(result))
            {
                if (infix.Contains("/0") || infix.Contains("÷0"))
                    return "Không thể chia 0";

                if (infix.Contains("√-"))
                    return "Căn âm";

                return "Lỗi";
            }

            string resultStr = result.ToString("0.########");

            History.Add(infix + " = " + resultStr);

            if (History.Count > MaxHistory)
            {
                History.RemoveAt(0);
            }

            return resultStr;
        }

        static double Factorial(int n)
        {
            if (n < 0)
            {
                return double.NaN;
            }
            if (n > 20)
            {
                return double.NaN;
            }

            double result = 1;
            for (int i = 2; i <= n; i++)
                result *= i;

            return result;
        }
        public static class BackspaceHelper
        {
            // Xóa toàn bộ biểu thức
            public static string Clear()
            {
                return "";
            }

            // Xóa 1 ký tự cuối cùng
            public static string Backspace(string expr)
            {
                if (string.IsNullOrEmpty(expr))
                    return "";
                return expr.Substring(0, expr.Length - 1);
            }
        }
    }
}
