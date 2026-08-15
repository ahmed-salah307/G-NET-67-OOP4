namespace G_NET_67_OOP4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            /*
             
             Static Binding (Early Binding):
            
             The method call is resolved at compile-time by the compiler based on the object's reference type
             It occurs with overloaded methods, static methods, private methods, and non-virtual methods



             Dynamic Binding (Late Binding):
            
             The method call is resolved at runtime by the CLR based on the actual runtime object
            type using the Virtual Method Table (VTable)
            It occurs when calling virtual or override methods through a base reference
             
             */
            #endregion
            #region Q2
            /*
             
             Method Overloading:

            Same method name, but different parameter list (number, types, or order) within the same class (or inherited scope)

            Represents Compile-time Polymorphism

           Return type can be different, but parameters must differ




          Method Overriding:

            Redefining a base class method in a child class with the exact same signature (same name, same parameters, and same return type)

            Runtime Polymorphism

            Requires virtual  keywords in the base class and override in the child class
             */
            #endregion
        }
    }
}
