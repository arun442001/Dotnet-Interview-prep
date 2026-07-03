// public class Bird{
//     public virtual void Fly()
//     {
//         // Default implementation for flying
//         Console.WriteLine("The bird is flying.");
//     }
// }

// public class Sparrow : Bird{
//     public override void Fly()
//     {
//         // Specific implementation for sparrow flying
//         Console.WriteLine("The sparrow is flying swiftly.");
//     }
// }

// public class Penguin : Bird{
//     public override void Fly()
//     {
//         // Penguins cannot fly, so we throw an exception
//         throw new NotSupportedException("Penguins cannot fly.");
//     }
// }

// To adhere to the Liskov Substitution Principle, we can create a separate interface IFlyable and implement it for birds that can fly, allowing us to use the Fly method only for those birds that support flying.
public interface IFlyable{
    void Fly();
}

public class Bird{

}

public class Sparrow : Bird, IFlyable{
    public void Fly()
    {
        // Specific implementation for sparrow flying
        Console.WriteLine("The sparrow is flying swiftly.");
    }
}

public class Penguin : Bird{
    // Penguins cannot fly, so we do not implement the IFlyable interface
    public void Swim()
    {
        // Specific implementation for penguin swimming
        Console.WriteLine("The penguin is swimming.");
    }
}
