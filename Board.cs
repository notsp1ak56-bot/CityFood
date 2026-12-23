using System;
using System.Collections.Generic;
using System.Linq;

namespace CityFood {
    public class Item {
        public string Title;
        public int Price, Qty;
        public override string ToString() {
            return String.Format("{0}    •    {1} × {2} ₽     =   {3} ₽", Title, Qty, Price, Price*Qty);
        }
    }

    public class Order {
        public int Id, Stage;
        public string Courier, Note;
        public List<Item> Items = new List<Item>();
        public int Total { get { return Items.Sum(i => i.Price*i.Qty); } }
        public void Change(Item item, int delta) {
            if (Stage >= 2 || !Items.Contains(item)) throw new InvalidOperationException("Выберите позицию незавершённого заказа.");
            int qty = item.Qty + delta;
            if (qty > 99 || qty < 0) throw new InvalidOperationException("Допустимо до 99 порций.");
            if (qty == 0) {
                if (Items.Count == 1) throw new InvalidOperationException("Нельзя удалить последнюю позицию.");
                Items.Remove(item);
            } else item.Qty = qty;
        }
        public override string ToString() {
            return " № " + Id + "    " + new[]{"Новый","В сборке","Готов","Передан"}[Stage];
        }
    }

    public class Board {
        private int serial = 100;
        public List<Order> Orders = new List<Order>();
        public Order Add() {
            int variant = serial % 3;
            var order = new Order {Id = serial+1, Note = Documents.Read("note"+variant)};
            foreach (string line in Documents.Read("menu"+variant).Split(new[]{'\r','\n'},StringSplitOptions.RemoveEmptyEntries)) {
                string[] cells = line.Split('|');
                int price, qty;
                if (cells.Length != 3 || cells[0].Trim()=="" || !int.TryParse(cells[1],out price) ||
                    !int.TryParse(cells[2],out qty) || price<1 || price>100000 || qty<1 || qty>99 || order.Items.Count>=100)
                    throw new FormatException("Проверьте состав заказа в help.");
                order.Items.Add(new Item {Title=cells[0], Price=price, Qty=qty});
            }
            if (order.Items.Count==0) throw new FormatException("Состав пуст.");
            serial++;
            Orders.Add(order);
            return order;
        }
        public void Cancel(Order o) {
            if (o.Stage!=0) throw new InvalidOperationException("Отменить можно только новый заказ.");
            Orders.Remove(o);
        }
        public void Advance(Order o, string courier) {
            if (o.Stage>=3) throw new InvalidOperationException("Заказ уже передан.");
            if (o.Stage==2) {
                if (String.IsNullOrWhiteSpace(courier)) throw new InvalidOperationException("Сначала выберите курьера.");
                o.Courier=courier;
            }
            o.Stage++;
        }
    }
}
