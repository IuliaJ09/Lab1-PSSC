// See https://aka.ms/new-console-template for more information
public interface IQuantity
{
   public int Value { get; }
}

public record UnitQuantity(int Units) : IQuantity
{
   public int Value => Units;
}
public record KilogramQuantity(int Kilo) : IQuantity
{
   public int Value => Kilo;
}

public record Cart
{
   public int PricePerUnit { get; init; }
   
   public IQuantity Cantitate { get; init; }
   public int TotalPrice => Cantitate switch
   {
      UnitQuantity u => u.Value * PricePerUnit,
      KilogramQuantity k => k.Value * PricePerUnit,
      _ => 0
   };
}

class Program
{
   static void Main(string[] args)
   {
      Cart cart = new Cart{
         PricePerUnit = 5,
         Cantitate = new UnitQuantity(3)
         };
      
      Console.WriteLine($"Pret total: {cart.TotalPrice} lei");
   }
}
