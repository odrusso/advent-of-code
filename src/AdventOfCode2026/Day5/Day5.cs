using System.Text.RegularExpressions;
using AdventUtils;

namespace AdventOfCode2026.Day5;

public class Day5 : AbstractDay
{
    public override object ProcessPartOne(string[] input)
    {
        List<Func<int, int>> operators = ParseOperators(input[0]);

        // Slightly less gross than 3 foreach loops, just.
        IEnumerable<int> results =
            from op1 in operators
            from op2 in operators
            from op3 in operators
            select op3(op2(op1(0)));

        return results.Distinct().Sum();
    }

    public override object ProcessPartTwo(string[] input)
    {
        HashSet<int> results = [];

        List<Func<int, int>> operators = ParseOperators(input[0]);

        // Start our traversal at 0 and work up!
        Traverse(0, operators, results);

        return results.Sum();
    }

    private static void Traverse(int x, List<Func<int, int>> operators, HashSet<int> results)
    {
        // Our base cases.
        if (results.Contains(x)) return;
        if (x > 9999) return;
        if (x < 0) return;

        // We've found something new and valid.
        results.Add(x);

        // Now... where else can we take this guy?
        foreach (var op in operators)
        {
            Traverse(op(x), operators, results);
        }
    }

    private static List<Func<int, int>> ParseOperators(string operatorsString)
    {
        // We need to parse the operations out of the input first into something useful. 
        // Maybe turn them into some kind of generic lambda that takes in an input and spits out an output

        List<Func<int, int>> operatorLambdas = [];

        foreach (string opStringRaw in operatorsString.Split(" "))
        {
            string opString = opStringRaw.Replace("[", "").Replace("]", "");

            // [A] - append A
            if (Regex.IsMatch(opString, @"^[0-9]$"))
            {
                int a = int.Parse(opString);
                operatorLambdas.Add(x => x * 10 + a);
            }
            // [*A] - mul by A
            else if (Regex.IsMatch(opString, @"^\*[0-9]$"))
            {
                int a = int.Parse(opString.Replace("*", ""));
                operatorLambdas.Add(x => x * a);
            }
            // [/A] - div by A
            else if (Regex.IsMatch(opString, @"^/[0-9]$"))
            {
                int a = int.Parse(opString.Replace("/", ""));
                operatorLambdas.Add(x => x / a);
            }
            // [A->B] - sub A for B
            else if (Regex.IsMatch(opString, @"^[0-9]->[0-9]$"))
            {
                string a = opString.Split("->")[0];
                string b = opString.Split("->")[1];
                operatorLambdas.Add(x => int.Parse(x.ToString().Replace(a, b)));
            }
            // [oct] - make octal
            else if (opString == "oct")
            {
                operatorLambdas.Add(x => int.Parse(Convert.ToString(x, 8)));
            }
            // [bksp] - remove from end
            else if (opString == "bksp")
            {
                operatorLambdas.Add(x => x / 10);
            }
            else
            {
                throw new NotImplementedException("Fucked up parsing somehow");
            }
        }

        return operatorLambdas;
    }
}