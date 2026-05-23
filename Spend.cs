using System;
namespace MyTracker
{
    public class Spend
    {
        public string Name { get; set; } //имя покупки
        public decimal Price { get; set; } //цена
        public string Type { get; set; } //тип
        public DateTime Day { get; set; } //день траты
        public bool MustPay { get; set; } // обязательная ли (true/false)
        //нужно для JSON
        public Spend() { }
        public Spend(string name, decimal price, string type, DateTime day, bool mustPay)
        {
            Name = name;
            Price = price;
            Type = type;
            Day = day;
            MustPay = mustPay;
        }
    }
}