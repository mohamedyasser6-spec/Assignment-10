using System;

namespace Assignment_OOP_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 01 Theoretical Questions

            /*
            Q1 Object Copying:

            a) What happens when you assign one object variable to another object variable?
            - When you assign one object variable to another (e.g., Shipment shipment2 = shipment1;), only the reference (memory address stored on the Stack) is copied, not the actual object on the Heap. Both variables point to the exact same object in memory, so modifying the object through one variable affects the other.

            b) Does assigning one object to another create a new object? Explain.
            - No, it does not create a new object. No new memory is allocated on the Heap and no constructor is executed; both reference variables simply refer to the single existing object on the Heap.

            c) What is the difference between copying an object and copying its reference?
            - Copying a reference duplicates only the pointer/reference on the Stack so both variables point to the same single object on the Heap.
            - Copying an object allocates a brand-new object on the Heap and copies the field data from the original object into the new independent object.


            Q2 Shallow Copy vs Deep Copy:

            a) What is a Shallow Copy?
            - A Shallow Copy creates a new top-level object and copies all value-type fields by value, while for reference-type fields it copies only the references (memory addresses), meaning the original and copied objects still share the same nested objects.

            b) What is a Deep Copy?
            - A Deep Copy creates a new top-level object and recursively creates new copies of all nested reference-type objects as well, making the original and copied objects completely independent.

            c) What happens to reference-type members when a Shallow Copy is created?
            - Only their references are copied, so both the original object and the shallow copy point to the exact same nested reference-type objects in memory. Modifying a nested object through one affects the other.

            d) What happens to reference-type members when a Deep Copy is created?
            - Brand-new instances of all nested reference-type objects are created and their values are copied separately, so changing a nested object in the copy does not affect the original.

            e) Give one situation where Deep Copy would be safer than Shallow Copy.
            - When cloning an existing shipment or order as a template for a new delivery (or creating a backup snapshot before modification) where updating the copied shipment's DeliveryAddress must not accidentally overwrite the original shipment's destination address.


            Q3 Static Members:

            a) What is a static field, and how is it different from an instance field?
            - A static field belongs to the class itself rather than to any specific object instance; only one copy exists in memory for the lifetime of the application and is shared by all instances (accessed via ClassName.FieldName).
            - An instance field belongs to an individual object; each created object gets its own separate copy in memory (accessed via objectReference.FieldName).

            b) What is a static method? Can a static method directly access instance members?
            - A static method belongs to the class itself and can be called using the class name without creating an object instance.
            - No, a static method cannot directly access instance members (fields, properties, or instance methods) or use 'this'/'base' because it is not tied to any specific object instance.

            c) What is a static constructor, and when is it executed?
            - A static constructor (static ClassName()) is a parameterless constructor with no access modifiers used to initialize static members or perform one-time class setup.
            - It is executed automatically by the CLR once per application domain, right before the first instance of the class is created or before any static member of the class is accessed (it cannot be called manually).

            d) What is a static class? Can you create an object from a static class?
            - A static class (static class ClassName) is a class that can only contain static members, cannot be inherited, and is typically used to group utility/helper methods (e.g., Math, Console, DeliveryUtilities).
            - No, you cannot instantiate (create an object from) a static class.


            Q4 Extension Methods:

            a) What is an Extension Method?
            - An Extension Method is a static method that allows you to add new methods to existing types (classes, structs, or interfaces) without modifying the original type or creating a derived class, while calling them using instance method syntax.

            b) What keyword must be used in the first parameter of an extension method?
            - The 'this' keyword must be used before the first parameter (e.g., public static string GetSummary(this Shipment shipment)).

            c) Where must an extension method be declared?
            - An extension method must be declared as a static method inside a top-level (non-nested), non-generic static class.

            d) Can an extension method access private members of the class it extends?
            - No, because an extension method is external syntactic sugar for a static method call and is not truly part of the class itself; it can only access public (or internal within the same assembly) members.


            Q5 Partial Classes and Partial Methods:

            a) What is a Partial Class?
            - A Partial Class (partial class ClassName) is a class whose definition is split across two or more source files (.cs) that the compiler merges into a single unified class at compile time.

            b) Why would a developer split one class into multiple files?
            - To organize large classes by separating distinct responsibilities into clean, manageable files (such as core members in Shipment.cs and tracking logic in Shipment.Tracking.cs), enable multiple developers to work on the same class concurrently without merge conflicts, and separate auto-generated code from custom developer code.

            c) What is a Partial Method?
            - A Partial Method (partial void MethodName(...)) is a method whose signature is declared in one part of a partial class/struct and optionally implemented in another part of the same partial class/struct.

            d) What happens if a declared partial method has no implementation?
            - If no implementation is provided, the C# compiler completely removes both the partial method declaration and all calls to it at compile time, causing no compilation error and zero runtime overhead.
            */

            #endregion

            #region Part 02 Practical

            DeliveryUtilities.PrintSystemTitle();

            Console.WriteLine("Creating Shipments..");
            DeliveryAddress address1 = new DeliveryAddress("Cairo", "Tahrir Street", 15);
            StandardShipment s1 = new StandardShipment("SH001", "Laptop", 3, 80, address1);
            Console.WriteLine("Standard Shipment Created");

            DeliveryAddress address2 = new DeliveryAddress("Giza", "Dokki Street", 22);
            ExpressShipment s2 = new ExpressShipment("SH002", "Mobile Phone", 2, 60, address2, 30);
            Console.WriteLine("Express Shipment Created");

            DeliveryAddress address3 = new DeliveryAddress("Alexandria", "Corniche Road", 10);
            InternationalShipment s3 = new InternationalShipment("SH003", "Television", 8, 120, address3, "Germany", 100);
            Console.WriteLine("International Shipment Created");

            Console.WriteLine($"Total Shipments Created: {Shipment.GetTotalShipmentsCreated()}");
            DeliveryUtilities.PrintSeparator();

            Console.WriteLine("Object Copying");
            Shipment shipment2 = s1;
            Shipment copiedShipment = s1.CopyShipment();
            Console.WriteLine($"Original Shipment : {s1.TrackingCode}");
            Console.WriteLine($"Assigned Shipment : {shipment2.TrackingCode}");
            Console.WriteLine($"Same Object (Reference Assignment): {ReferenceEquals(s1, shipment2)}");
            Console.WriteLine($"Copied Shipment   : {copiedShipment.TrackingCode}");
            Console.WriteLine($"Same Object (CopyShipment)        : {ReferenceEquals(s1, copiedShipment)}");
            DeliveryUtilities.PrintSeparator();

            Console.WriteLine("Shallow Copy");
            Shipment shallowCopy = s1.ShallowCopy();
            Console.WriteLine($"Original Shipment Address: {s1.Destination.City}");
            Console.WriteLine($"Copied Shipment Address  : {shallowCopy.Destination.City}");
            Console.WriteLine("Changing copied shipment address...");
            shallowCopy.Destination.City = "Giza";
            Console.WriteLine($"Original Shipment Address: {s1.Destination.City}");
            Console.WriteLine($"Copied Shipment Address  : {shallowCopy.Destination.City}");
            Console.WriteLine($"Same DeliveryAddress Object: {ReferenceEquals(s1.Destination, shallowCopy.Destination)}");
            s1.Destination.City = "Cairo";
            DeliveryUtilities.PrintSeparator();

            Console.WriteLine("Deep Copy");
            Shipment deepCopy = s1.DeepCopy();
            Console.WriteLine($"Original Shipment Address: {s1.Destination.City}");
            Console.WriteLine($"Copied Shipment Address  : {deepCopy.Destination.City}");
            Console.WriteLine("Changing copied shipment address...");
            deepCopy.Destination.City = "Giza";
            Console.WriteLine($"Original Shipment Address: {s1.Destination.City}");
            Console.WriteLine($"Copied Shipment Address  : {deepCopy.Destination.City}");
            Console.WriteLine($"Same DeliveryAddress Object: {ReferenceEquals(s1.Destination, deepCopy.Destination)}");
            DeliveryUtilities.PrintSeparator();

            Console.WriteLine("Tracking Status & Partial Method");
            s1.UpdateTrackingStatus("In Transit");
            s2.UpdateTrackingStatus("Out For Delivery");
            s3.UpdateTrackingStatus("Delivered");
            DeliveryUtilities.PrintSeparator();

            Console.WriteLine("Extension Methods");
            Console.WriteLine(s1.GetSummary());
            Console.WriteLine(s2.GetSummary());
            Console.WriteLine(s3.GetSummary());
            Console.WriteLine($"SH001 Is Delivered: {s1.IsDelivered()}");
            Console.WriteLine($"SH003 Is Delivered: {s3.IsDelivered()}");
            DeliveryUtilities.PrintSeparator();

            Console.WriteLine("Static Utilities");
            Driver driver = new Driver(1, "Ahmed Mohamed", "01012345678");
            DeliveryCenter center = new DeliveryCenter("Cairo Center");
            center.Driver = driver;
            center.AddShipment(s1);
            center.AddShipment(s2);
            center.AddShipment(s3);

            center.PrintAllShipments();
            center.PrintTrackingStatuses();
            Console.WriteLine();

            Console.WriteLine("Insurance");
            DeliveryReport.PrintInsurance(s1);
            DeliveryReport.PrintInsurance(s2);
            DeliveryReport.PrintInsurance(s3);
            Console.WriteLine();

            Console.WriteLine($"Total Shipments Created: {Shipment.GetTotalShipmentsCreated()}");
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Assignment Completed");

            #endregion
        }
    }
}
