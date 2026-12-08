
using System;
using System.Collections.Generic;

class WordBank
{
    private List<string> words = new List<string>()
    {
        "komputer",
        "programowanie",
        "klawiatura",
        "monitor",
        "internet",
        "samochod",
        "biblioteka",
        "telefon"
    };

    public string GetRandomWord()
    {
        Random random = new Random();
        int index = random.Next(words.Count);
        return words[index];
    }
}

class Player
{
    public string Name { get; set; }
    public int Score { get; private set; }

    public Player(string name)
    {
        Name = name;
        Score = 0;
    }

    public void AddPoint()
    {
        Score++;
    }

    public void DisplayInfo()
    {
        Console.WriteLine("Gracz: " + Name);
        Console.WriteLine("Punkty: " + Score);
    }
}

class Game
{
    private Player player;
    private WordBank wordBank;
    private string secretWord;
    private HashSet<char> guessedLetters;
    private int attemptsLeft;

    public Game(Player player, WordBank wordBank)
    {
        this.player = player;
        this.wordBank = wordBank;
        secretWord = wordBank.GetRandomWord();
        guessedLetters = new HashSet<char>();
        attemptsLeft = 6;
    }

    private void DisplayWord()
    {
        Console.Write("Slowo: ");

        foreach (char letter in secretWord)
        {
            if (guessedLetters.Contains(letter))
                Console.Write(letter + " ");
            else
                Console.Write("_ ");
        }

        Console.WriteLine();
    }

    private bool IsWon()
    {
        foreach (char letter in secretWord)
        {
            if (!guessedLetters.Contains(letter))
                return false;
        }

        return true;
    }

    private void GuessLetter(char letter)
    {
        if (guessedLetters.Contains(letter))
        {
            Console.WriteLine("Ta litera byla juz podana!");
            return;
        }

        guessedLetters.Add(letter);

        if (secretWord.Contains(letter))
        {
            Console.WriteLine("Dobrze! Ta litera znajduje sie w slowie.");
        }
        else
        {
            attemptsLeft--;
            Console.WriteLine("Nie ma takiej litery!");
        }
    }

    public void Play()
    {
        Console.WriteLine();
        Console.WriteLine("Witaj w grze Wisielec, " + player.Name + "!");
        Console.WriteLine("Odgadnij ukryte slowo.");

        while (attemptsLeft > 0 && !IsWon())
        {
            DisplayWord();
            Console.WriteLine("Pozostale proby: " + attemptsLeft);

            Console.Write("Podaj litere: ");
            string input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input) ||
                input.Length != 1 ||
                !char.IsLetter(input[0]))
            {
                Console.WriteLine("Podaj tylko jedna litere!");
                continue;
            }

            char letter = char.ToLower(input[0]);
            GuessLetter(letter);
        }

        if (IsWon())
        {
            Console.WriteLine();
            Console.WriteLine("Gratulacje! Odgadles slowo: " + secretWord);
            player.AddPoint();
        }
        else
        {
            Console.WriteLine();
            Console.WriteLine("Koniec gry! Nie udalo sie odgadnac slowa.");
            Console.WriteLine("Szukane slowo: " + secretWord);
        }

        player.DisplayInfo();
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("===== GRA WISIELEC =====");

        Console.Write("Podaj imie gracza: ");
        string playerName = Console.ReadLine();

        Player player = new Player(playerName);
        WordBank wordBank = new WordBank();

        Game game = new Game(player, wordBank);
        game.Play();

        Console.WriteLine();
        Console.WriteLine("Nacisnij dowolny klawisz, aby zakonczyc.");
        Console.ReadKey();
    }
}
