    string input ="""
    Seed: krdhjtcf
    Password start: 1589
    Password length: 16
    """;

    var lines = input.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
    string seed = lines[0].Split(": ")[1];
    int passwordStart = int.Parse(lines[1].Split(": ")[1]);
    int passwordLength = int.Parse(lines[2].Split(": ")[1]);

    List<char> seedChars = seed.ToCharArray().ToList();

    for(int i=0; seedChars.Count < passwordStart + passwordLength; i++)
    {
    List<char> newChars = new List<char>();
    for (int j=i; j<=2*i; j++)
    {
    newChars.Add(seedChars[j]);
    }
    for (int j = newChars.Count - 1; j >= 0; j--)
    {
    seedChars.Add(newChars[j]);
    }
    }
    for (int i = passwordStart-1; i < passwordStart + passwordLength-1; i++)
    {
        Console.Write(seedChars[i]);
    }