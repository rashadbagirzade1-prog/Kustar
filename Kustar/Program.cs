using System;

namespace KustarHashMap
{
    public class HashMap<TKey, TValue>
    {
        public TKey key;
        public TValue value;

        public HashMap(TKey key, TValue value)
        {
            this.key = key;
            this.value = value;
        }

        public void Show()
        {
            Console.WriteLine($"Key: {key}, Value: {value}");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            HashMap<bool, string> map1 = new HashMap<bool, string>(true, "Aktivdir");
            map1.Show();

            HashMap<string, int> map2 = new HashMap<string, int>("Bal", 95);
            map2.Show();
        }
    }
}