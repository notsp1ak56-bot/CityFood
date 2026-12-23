using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Globalization;

namespace CityFood {
 public class Rider {
    public string Name;
    public decimal Rating;
    public override string ToString() { return Name+"    ★ "+Rating.ToString("0.0"); }
 }
 public class Catalog {
    public List<Rider> Riders = new List<Rider>();
    public List<Item> Meals = new List<Item>();
    readonly string file;
    public Catalog(string path) {
        file=path;
        AddRider("Анна К.",4.9m);
        AddRider("Илья М.",4.8m);
        AddRider("Роман С.",5m);
        // Saved prices override the starter menu, including on upgrade.
        AddMeal("Хлеб",40);
        AddMeal("Молоко 1 л",99);
        AddMeal("Яйца 10 шт.",119);
        AddMeal("Сыр 200 г",189);
        AddMeal("Йогурт 150 г",59);
        AddMeal("Вода 0,5 л",49);
        AddMeal("Яблочный сок 1 л",139);
        AddMeal("Сэндвич с курицей",179);
        AddMeal("Салат оливье 200 г",159);
        AddMeal("Блины с творогом",169);
        AddMeal("Котлета с пюре",229);
        AddMeal("Сырники",149);
        if(File.Exists(path)) foreach(var line in File.ReadAllLines(path)) {
            var a=line.Split('|');
            if(a.Length!=3) continue;
            try {
                decimal n;
                if(!decimal.TryParse(a[2],NumberStyles.Number,CultureInfo.InvariantCulture,out n)) continue;
                if(a[0]=="R") AddRider(a[1],n);
                if(a[0]=="M" && n>=1 && n<=100000 && n==decimal.Truncate(n)) AddMeal(a[1],(int)n);
            } catch(InvalidOperationException) { }
        }
    }
    static string Clean(string name) {
        name=(name??"").Trim();
        if(name.Length<1 || name.Length>42 || name.Contains("|") || name.Any(char.IsControl))
            throw new InvalidOperationException("Введите от 1 до 42 символов без знака |.");
        return name;
    }
    public Rider AddRider(string name,decimal rating) {
        name=Clean(name);
        if(rating<1 || rating>5 || decimal.Round(rating,1)!=rating)
            throw new InvalidOperationException("Оценка от 1 до 5 с шагом 0,1.");
        if(Riders.Any(r=>String.Equals(r.Name,name,StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException("Такой курьер уже есть. Уточните фамилию.");
        var rider=new Rider{Name=name,Rating=rating};
        Riders.Add(rider);
        return rider;
    }
    public Item AddMeal(string name,int price) {
        name=Clean(name);
        if(price<1 || price>100000) throw new InvalidOperationException("Цена от 1 до 100 000 ₽.");
        var match=Meals.Find(m=>String.Equals(m.Title,name,StringComparison.OrdinalIgnoreCase));
        if(match!=null) { match.Price=price; return match; }
        var meal=new Item{Title=name,Price=price,Qty=1};
        Meals.Add(meal);
        return meal;
    }
    public void Save() {
        Directory.CreateDirectory(Path.GetDirectoryName(file));
        var lines=Riders.Skip(3).Select(r=>"R|"+r.Name+"|"+r.Rating.ToString(CultureInfo.InvariantCulture))
            .Concat(Meals.Select(m=>"M|"+m.Title+"|"+m.Price));
        File.WriteAllLines(file+".tmp",lines);
        if(File.Exists(file)) File.Replace(file+".tmp",file,null);
        else File.Move(file+".tmp",file);
    }
 }
}
