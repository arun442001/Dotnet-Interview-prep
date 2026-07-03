Console.WriteLine("Hello, World!");
//Object of the derived class is assigned to the base class Bird which follows the liskov substitution principle
// Bird myBird = new Penguin();
// myBird.Fly();// This will throw a NotSupportedException because the Penguin class does not support flying, which violates the Liskov Substitution Principle. To adhere to the principle, we should create a separate interface IFlyable and implement it for birds that can fly, allowing us to use the Fly method only for those birds that support flying.
Bird myBird = new Sparrow();
myBird.Fly();

Bird myPenguin = new Penguin();
myPenguin.Swim();// This will work correctly because the Penguin class does not implement the IFlyable interface, and we are calling the Swim method instead of the Fly method.