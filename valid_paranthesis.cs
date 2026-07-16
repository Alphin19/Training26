using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter an expression:");
        string expression = Console.ReadLine();
        Stack<char> stack = new Stack<char>();

        foreach (char c in expression)
        {
            if (c == '(' || c == '{' || c == '[')
            {
                stack.Push(c);
            }
            else if (c == ')' || c == '}' || c == ']')
            {
                if (stack.Count == 0)
                {
                    Console.WriteLine("not balanced expression");
                    return;
                }
                char top = stack.Pop();
                if ((c == ')' && top != '(') ||
                    (c == '}' && top != '{') ||
                    (c == ']' && top != '['))
                {
                    Console.WriteLine("not balanced expression");
                    return;
                }
            }
        }

        if (stack.Count == 0)
            Console.WriteLine("Balanced expression");
        else
            Console.WriteLine("Unbalanced expression");
    }
}