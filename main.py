
import random


class WordBank:
    def __init__(self):
        self.words = [
            "komputer",
            "programowanie",
            "klawiatura",
            "monitor",
            "internet",
            "samochod",
            "biblioteka",
            "telefon"
        ]

    def get_random_word(self):
        return random.choice(self.words)



class Player:
    def __init__(self, name):
        self.name = name
        self.score = 0

    def add_point(self):
        self.score += 1

    def display_info(self):
        print("Gracz:", self.name)
        print("Punkty:", self.score)

class Game:
    def __init__(self, player, word_bank):
        self.player = player
        self.secret_word = word_bank.get_random_word()
        self.guessed_letters = []
        self.attempts_left = 6

    def display_word(self):
        displayed = ""

        for letter in self.secret_word:
            if letter in self.guessed_letters:
                displayed += letter + " "
            else:
                displayed += "_ "

        print("Slowo:", displayed)

    def guess_letter(self, letter):
        if letter in self.guessed_letters:
            print("Ta litera byla juz podana!")
            return

        self.guessed_letters.append(letter)

        if letter in self.secret_word:
            print("Dobrze! Ta litera znajduje sie w slowie.")
        else:
            print("Nie ma takiej litery!")
            self.attempts_left -= 1

    def is_won(self):
        for letter in self.secret_word:
            if letter not in self.guessed_letters:
                return False

        return True

    def play(self):
        print("\nWitaj w grze Wisielec,", self.player.name, "!")
        print("Odgadnij ukryte slowo.")

        while self.attempts_left > 0 and not self.is_won():
            self.display_word()
            print("Pozostale proby:", self.attempts_left)

            letter = input("Podaj litere: ").lower()

            if len(letter) != 1 or not letter.isalpha():
                print("Podaj tylko jedna litere!")
                continue

            self.guess_letter(letter)

        if self.is_won():
            print("\nGratulacje! Odgadles slowo:", self.secret_word)
            self.player.add_point()
        else:
            print("\nKoniec gry! Nie udalo sie odgadnac slowa.")
            print("Szukane slowo:", self.secret_word)

        self.player.display_info()

# Glowny program

print("===== GRA WISIELEC =====")

player_name = input("Podaj imie gracza: ")

player = Player(player_name)
word_bank = WordBank()

game = Game(player, word_bank)
game.play()
