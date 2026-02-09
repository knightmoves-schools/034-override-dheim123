namespace knightmoves;

public abstract class Animal {
   public abstract string Speak();
}

class Cat : Animal {
   public override string Speak()
   {
      return "Meow!";
   }
}
