Console.Write("Введіть текст: ");
string text = Console.ReadLine();

text = text.ToLower();

char[] separations = { ' ', ',', '.', '!', '?' };
string[] words = text.Split(separations, StringSplitOptions.RemoveEmptyEntries);

Dictionary<string, int> freq = new Dictionary<string, int>();

foreach (string word in words)
{
    if (freq.ContainsKey(word))
    {
        freq[word]++;
    }
    else
    {
        freq.Add(word, 1);
    }
}

foreach (var pair in freq)
{
    Console.WriteLine($"{pair.Key}: {pair.Value}");
    
}




    

