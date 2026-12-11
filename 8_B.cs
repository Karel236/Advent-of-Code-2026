string input = """
Seed: krdhjtcf
Password start: 1589
Password length: 16
""";

long additionalStart = 100000000000000;

var lines = input.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
string seed = lines[0].Split(": ")[1];
long passwordStart = long.Parse(lines[1].Split(": ")[1]) + additionalStart;
int passwordLength = int.Parse(lines[2].Split(": ")[1]);

List<char> seedAnswer = new List<char>();



for (int i = 0; i < passwordLength; i++)
{
    long pozice = passwordStart + i;

    while (pozice > seed.Length)
    {
        long krok = 0;
        long delka = seed.Length;

        while (delka < pozice)
        {
            krok++;
            delka += krok;
        }

        long poradi = pozice - (delka - krok);
        pozice = 2 * krok - poradi;
    }

    seedAnswer.Add(seed[(int)pozice - 1]);


    Console.WriteLine(string.Concat(seedAnswer));
}