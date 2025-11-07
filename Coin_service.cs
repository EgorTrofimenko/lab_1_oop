using System;

namespace work.Models

{
    public class Coin
    {
        public decimal Value { get; set; }
        public int Count { get; set; }

        public Coin(decimal value, int count)
        {
            Value = value;
            Count = count;
        }
    }
}