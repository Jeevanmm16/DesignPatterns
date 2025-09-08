using System;
using System.Collections.Generic;

namespace FlyweightDemo
{
    // Flyweight interface
    public interface ICharacter
    {
        void Display(int x, int y); // extrinsic state = position
    }

    // Concrete Flyweight
    public class CharacterA : ICharacter
    {
        // intrinsic state (shared)
        private readonly string _fontFamily;
        private readonly int _fontSize;

        public CharacterA(string fontFamily, int fontSize)
        {
            _fontFamily = fontFamily;
            _fontSize = fontSize;
        }

        public void Display(int x, int y)
        {
            Console.WriteLine($"Character A [{_fontFamily}, {_fontSize}px] at ({x},{y})");
        }
    }

    public class CharacterB : ICharacter
    {
        private readonly string _fontFamily;
        private readonly int _fontSize;

        public CharacterB(string fontFamily, int fontSize)
        {
            _fontFamily = fontFamily;
            _fontSize = fontSize;
        }

        public void Display(int x, int y)
        {
            Console.WriteLine($"Character B [{_fontFamily}, {_fontSize}px] at ({x},{y})");
        }
    }

    // Flyweight Factory
    public class CharacterFactory
    {
        private readonly Dictionary<char, ICharacter> _characters = new();

        public ICharacter GetCharacter(char key)
        {
            if (!_characters.ContainsKey(key))
            {
                switch (key)
                {
                    case 'A':
                        _characters[key] = new CharacterA("Arial", 12);
                        break;
                    case 'B':
                        _characters[key] = new CharacterB("Arial", 12);
                        break;
                }
            }
            return _characters[key];
        }
    }

    // Client
    class Program
    {
        static void Main()
        {
            CharacterFactory factory = new CharacterFactory();

            // Reuse same Character A object
            ICharacter c1 = factory.GetCharacter('A');
            c1.Display(1, 1);

            ICharacter c2 = factory.GetCharacter('A');
            c2.Display(2, 2);

            // Reuse same Character B object
            ICharacter c3 = factory.GetCharacter('B');
            c3.Display(3, 3);

            ICharacter c4 = factory.GetCharacter('B');
            c4.Display(4, 4);

            Console.WriteLine($"c1 and c2 are same instance? {ReferenceEquals(c1, c2)}");
            Console.WriteLine($"c3 and c4 are same instance? {ReferenceEquals(c3, c4)}");

            Console.ReadLine();
        }
    }
}
