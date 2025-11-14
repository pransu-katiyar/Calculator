using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CalculatorController : MonoBehaviour
{
    [Header("UI References")]
    public TMP_Text currentInput;
    public TMP_Text finalOutput;

    [Header("Buttons")]
    public Button[] digits;
    public Button pointBtn; 

    public Button addBtn;
    public Button subBtn;
    public Button mulBtn;
    public Button divBtn;

    public Button equalBtn;
    public Button clearAllBtn;

    string exp = "";
    bool resultVisible = false;

    void Start()
    {
        for (int i = 0; i < digits.Length; i++)
        {
            int d = i;
            digits[i].onClick.AddListener(() => InsertDigit(d));
        }

        addBtn.onClick.AddListener(() => InsertOp("+"));
        subBtn.onClick.AddListener(() => InsertOp("-"));
        mulBtn.onClick.AddListener(() => InsertOp("*"));
        divBtn.onClick.AddListener(() => InsertOp("/"));

        pointBtn.onClick.AddListener(InsertPoint);
        equalBtn.onClick.AddListener(EvaluateExpression);
        clearAllBtn.onClick.AddListener(ClearEverything);

        currentInput.text = "0";
        finalOutput.text = "";
    }

    void InsertDigit(int d)
    {
        if (resultVisible)
        {
            exp = "";
            resultVisible = false;
        }

        exp += d;
        currentInput.text = exp;
        finalOutput.text = "";
    }

    void InsertOp(string op)
    {
        if (exp.Length == 0) return;
        char last = exp[exp.Length - 1];
        if (IsOp(last)) return;

        if (resultVisible)
        {
            exp = finalOutput.text;
            resultVisible = false;
        }

        exp += op;
        currentInput.text = exp;
    }

    void InsertPoint()
    {
        if (resultVisible)
        {
            exp = "";
            finalOutput.text = "";
            resultVisible = false;
        }

        if (!LastNumberHasPoint())
        {
            exp += ".";
            currentInput.text = exp;
        }
    }

    bool LastNumberHasPoint()
    {
        string part = "";

        for (int i = exp.Length - 1; i >= 0; i--)
        {
            if (IsOp(exp[i])) break;
            part = exp[i] + part;
        }

        return part.Contains(".");
    }

    void ClearEverything()
    {
        exp = "";
        currentInput.text = "0";
        finalOutput.text = "";
        resultVisible = false;
    }

    bool IsOp(char c)
    {
        return c == '+' || c == '-' || c == '*' || c == '/';
    }

    void EvaluateExpression()
    {
        try
        {
            List<string> segments = BreakIntoPieces(exp);
            List<string> converted = OrderTokens(segments);
            double ans = Solve(converted);

            finalOutput.text = ans.ToString();
            currentInput.text = "";
            resultVisible = true;
        }
        catch
        {
            finalOutput.text = "Error";
        }
    }

    List<string> BreakIntoPieces(string s)
    {
        List<string> pieces = new List<string>();
        string buffer = "";

        for (int i = 0; i < s.Length; i++)
        {
            char ch = s[i];

            if (char.IsDigit(ch) || ch == '.')
            {
                buffer += ch;
            }
            else if (IsOp(ch))
            {
                if (buffer != "")
                {
                    pieces.Add(buffer);
                    buffer = "";
                }

                pieces.Add(ch.ToString());
            }
        }

        if (buffer != "")
            pieces.Add(buffer);

        return pieces;
    }

    List<string> OrderTokens(List<string> tokens)
    {
        List<string> arranged = new List<string>();
        Stack<string> operators = new Stack<string>();

        foreach (string t in tokens)
        {
            if (double.TryParse(t, out _))
            {
                arranged.Add(t);
            }
            else
            {
                while (operators.Count > 0 &&
                       GetPriority(operators.Peek()) >= GetPriority(t))
                {
                    arranged.Add(operators.Pop());
                }

                operators.Push(t);
            }
        }

        while (operators.Count > 0)
            arranged.Add(operators.Pop());

        return arranged;
    }

    int GetPriority(string op)
    {
        if (op == "+" || op == "-") return 1;
        return 2;
    }

    double Solve(List<string> post)
    {
        Stack<double> stk = new Stack<double>();

        foreach (string p in post)
        {
            if (double.TryParse(p, out double number))
            {
                stk.Push(number);
            }
            else
            {
                double second = stk.Pop();
                double first = stk.Pop();

                switch (p)
                {
                    case "+": stk.Push(first + second); break;
                    case "-": stk.Push(first - second); break;
                    case "*": stk.Push(first * second); break;
                    case "/": stk.Push(first / second); break;
                }
            }
        }

        return stk.Pop();
    }
}
