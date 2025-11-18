//var sale = new salewithtax(15,1.16m);
//var message =sale.getinfo();
//console.writeline(message);
//class salewithtax :sale
//{   
//    public decimal tax { get; set; }
//    public salewithtax(decimal total ,decimal tax) : base(total)
//    {
//        tax = tax;
//    }

//    public override string getinfo()
//    {
//        return "el total es " + total + " impuesto es: " + tax;
//    }
//}
//class sale
//{
//    public decimal total { get; set; }
//    public sale(decimal total)
//    {
//        total = total;
//    }
//    public virtual string getinfo()
//    {
//        return "el total es "+ total;
//    }
//}
//-----------------------------------------------------------------------------------------------------------------------------
//var sale = new Sale();
//var beer = new Beer();
//Some(sale);
//Some(beer);
//void Some(ISave save)
//{
//    save.Save();
//}

//interface ISale
//{
//    decimal Total { get; set; }
//}
//interface ISave
//{
//    public void Save();
//}
//public class Sale: ISale, ISave
//{
//    public decimal Total { get; set; }
//    public void Save()
//    {
//        Console.WriteLine("Se guardo en la base de datos");
//    }
//}
//public class Beer : ISave
//{
//    public void Save()
//    {
//        Console.WriteLine("Se guardo en Servicio");
//    }
//}
//---------------------------------------------------------------------------------------------------------------------------
//var numbers = new MyList<int>(5);
//var names=new MyList<string>(5);
//var beers=new MyList<Beer>(3);
//numbers.Add(1);
//numbers.Add(2);
//numbers.Add(3);
//numbers.Add(4);
//numbers.Add(5);
//numbers.Add(6);

//beers.Add(new Beer()
//{
//    Name = "Corona",
//    Price = 1,
//});

//beers.Add(new Beer()
//{
//    Name="Aguila",
//    Price = 1.4m,
//});
//beers.Add(new Beer()
//{
//    Name = "Paulaner",
//    Price = 1.4m,
//});
//Console.WriteLine(numbers.GetContent());
//Console.WriteLine(beers.GetContent());
//public class MyList<T>
//{
//    private List<T> _list;
//    private int _limit;
//    public MyList(int limit)
//    {
//        _limit = limit;
//        _list = new List<T>();
//    }
//    public void Add(T element)
//    {
//        _list.Add(element);
//    }
//    public string GetContent()
//    {
//        string content = "";
//        foreach (var element in _list)
//        {
//            content += element + ", ";
//        }
//        return content;
//    }
//}
//public class Beer 
//{
//    public string Name { get; set; }
//    public decimal Price { get; set; }
//    public override string ToString()
//    {
//        return(Name).ToString();
//    }
//}
//-----------------------------------------------------------------------------------------------------------------------------------
//using System.Text.Json;
//var hector = new People()
//{
//    Name = "HECTOR",
//    Age = 1
//};
//string json=JsonSerializer.Serialize(hector);
//Console.WriteLine(json);
//string myJson= @"
//{""Name"":""HECTOR"",
//""Age"":1
//}
//";
//People juan = JsonSerializer.Deserialize<People>(myJson);
//Console.WriteLine(juan.Name);
//Console.WriteLine(juan.Age);
//public class People
//{
//    public string Name { get; set; }
//    public int Age { get; set; }
//}
//--------------------------------------------------------------------------------------------------------------------------------------
//Some((a, b) => a + b, 5);
//void Some(Func<int,int,int>fn, int number)
//{
//    var resultado =fn(number,number);
//}
//--------------------------------------------------------------------------------------------------------------------------------------

var names = new List<string>()
{
    "Hector","Francisco","Ana","Hugo", "Pedro"
};
var namesResult = from n in names
                  orderby n 
                  select n;
foreach (var name in namesResult)
{
    Console.WriteLine(name);
}

