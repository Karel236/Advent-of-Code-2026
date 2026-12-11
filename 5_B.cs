using System;
using System.Collections.Generic;

string input ="""
[*9] [7] [0->2] [*6] [9] [oct] [bksp] [1->9] [/3]
""";



int value = 0;


void A (int currentValue, int input)
{
    if (currentValue == 0)
    {
        value = input;
    }
value = currentValue * 10 + input;
}

void A_nasobeni(int currentValue, int input)
{

        value = currentValue * input;

}

void A_deleni(int currentValue, int input)
{
    if (input == 0)
    {
        throw new DivideByZeroException("Input cannot be zero for division.");
    }
    value = currentValue / input;
}

void A_replace_B(int currentValue, int input1, int input2)
{
    string currentValueStr = currentValue.ToString();
    string input1Str = input1.ToString();
    string input2Str = input2.ToString();

    // Replace all occurrences of input1 with input2 in the current value
    string resultStr = currentValueStr.Replace(input1Str, input2Str);

    // If the result is empty, set value to 0; otherwise, parse it back to an integer
    value = string.IsNullOrEmpty(resultStr) ? 0 : int.Parse(resultStr);
}

void DecimalToOctal(int currentValue)
{
    if (currentValue == 0)
    {
        value = 0;
        return;
    }

    int octalNumber = 0;
    int placeValue = 1;

    while (currentValue > 0)
    {
        int remainder = currentValue % 8;
        octalNumber += remainder * placeValue;
        currentValue /= 8;
        placeValue *= 10;
    }

    value = octalNumber;
}

void Bksp(int currentValue)
{
    value = currentValue / 10;
}

string[] operace = input.Split(
    new[] { '[', ']', ' ', '\r', '\n' },
    StringSplitOptions.RemoveEmptyEntries
);

List<int> vsechnyVysledky = new() { 0 };
List<int> aktualniVysledky = new() { 0 };

for (int pocetOperaci = 0; pocetOperaci < 1000000; pocetOperaci++)
{
    List<int> noveVysledky = new();

    foreach (int aktualni in aktualniVysledky)
    {
        foreach (string operaceInputu in operace)
        {
            ProvedOperaci(aktualni, operaceInputu);
            if (!noveVysledky.Contains(value))
            {
                noveVysledky.Add(value);
            }
        }
    }

    foreach (int vysledek in noveVysledky)
    {
        if (!vsechnyVysledky.Contains(vysledek))
        {
            vsechnyVysledky.Add(vysledek);
        }
    }

    aktualniVysledky = noveVysledky;
}

int soucet = 0;
foreach (int vysledek in vsechnyVysledky)
{
    soucet += vysledek;
}

Console.WriteLine($"Odpověď: {soucet}");

void ProvedOperaci(int aktualni, string operaceInputu)
{
    if (int.TryParse(operaceInputu, out int cislo))
    {
        A(aktualni, cislo);
    }
    else if (operaceInputu.StartsWith("*", StringComparison.Ordinal))
    {
        A_nasobeni(aktualni, int.Parse(operaceInputu.Substring(1)));
    }
    else if (operaceInputu.StartsWith("/", StringComparison.Ordinal))
    {
        A_deleni(aktualni, int.Parse(operaceInputu.Substring(1)));
    }
    else if (operaceInputu.Contains("->"))
    {
        string[] cisla = operaceInputu.Split(new[] { "->" }, StringSplitOptions.None);
        A_replace_B(aktualni, int.Parse(cisla[0]), int.Parse(cisla[1]));
    }
    else if (operaceInputu == "oct")
    {
        DecimalToOctal(aktualni);
    }
    else if (operaceInputu == "bksp")
    {
        Bksp(aktualni);
    }
}