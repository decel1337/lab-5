using System;
using System.Linq;

namespace StringLibrary
{
    public abstract class StringBase
    {
        protected string value;
        // Конструктор
        public StringBase(string str)
        {
            value = str;
        }
        // Віртуальний метод
        public virtual int GetLength()
        {
            return value.Length;
        }
        // Віртуальний метод сортування
        public virtual string Sort()
        {
            char[] chars = value.ToCharArray();
            Array.Sort(chars);
            return new string(chars);
        }

        // Публічний метод для читання даних 
        public string GetValue() => value;
    }

    // Похідний клас великі літери
    public class UpperCaseString : StringBase
    {
        public UpperCaseString(string str) : base(str) { }

        // Перевизначення методу GetLength
        public override int GetLength()
        {
            return value.Length;
        }

        // Перевизначення сортування - за зростанням
        public override string Sort()
        {
            char[] chars = value.ToCharArray();
            Array.Sort(chars);
            return new string(chars);
        }
    }

    // Похідний клас малі літери
    public class LowerCaseString : StringBase
    {
        public LowerCaseString(string str) : base(str) { }

        public override int GetLength()
        {
            return value.Length;
        }

        // певизначення сортування - за спаданням
        public override string Sort()
        {
            char[] chars = value.ToCharArray();
            Array.Sort(chars);
            Array.Reverse(chars);
            return new string(chars);
        }
    }
}