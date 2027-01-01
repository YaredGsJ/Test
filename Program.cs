using System;
/*
 * Lab Exam 2: Smart Access & Device Hierarchy (Multilevel/Hybrid Inheritance, Bitwise Flags & new vs override)
Coverage: Chapter 3 (Multilevel & Hybrid Inheritance via Interfaces, Bitwise Operators, Method Hiding new vs virtual/override, unsafe Pointers)
Application Type: C# Console Application
Total Marks: 20
Scenario
Design a Smart Building Device & Permission Controller that models device hierarchies and low-level permission flags.
Tasks
	Implement Multilevel Inheritance: Device 
→
 NetworkDevice 
→
 SmartLock, and Hybrid Inheritance by having SmartLock also implement two interfaces (IConnectable and ILoggable).
	Demonstrate the difference between Method Hiding (new) and Method Overriding (virtual / override):
	Create a base reference Device d = new SmartLock(); and call both a new method (ShowStatus()) and an override method (Operate()) to show how C# resolves each.
	Implement a Bitwise Permission Checker using &, |, ^, ~, <<, and >> on integer permission flags (e.g., Read = 1, Write = 2, Unlock = 4) to grant, toggle, and verify user access.
	(Bonus/Core Low-Level Check) Write an unsafe static method using integer pointers (int*, &, *) to swap two device IDs directly in memory.
Marking Scheme (20 Marks)
	Multilevel and Hybrid inheritance using classes and multiple interfaces: 4 Marks
	Clear demonstration of new (hiding) vs virtual/override (runtime polymorphism): 5 Marks
	Accurate Bitwise operators (&, |, ^, <<, >>) for permission checking: 4 Marks
	unsafe pointer swap implementation (& and * operators): 4 Marks
	Working output and group walkthrough: 3 Marks
*/




namespace test
{
    
    interface IConnectable
    {
        void Connect();
    }

    
    interface ILoggable
    {
        void LogActivity(string activity);
    }

    
    class Device
    {
        public int DeviceID;

        public Device(int id)
        {
            DeviceID = id;
        }

        public void ShowStatus()
        {
            Console.WriteLine("Device Status: General Device");
        }

        public virtual void Operate()
        {
            Console.WriteLine("Device is operating.");
        }
    }

    
    class NetworkDevice : Device
    {
        public NetworkDevice(int id) : base(id)
        {
        }

        public void ConnectToNetwork()
        {
            Console.WriteLine("Network device connected.");
        }
    }

   
    class SmartLock : NetworkDevice, IConnectable, ILoggable
    {
        public SmartLock(int id) : base(id)
        {
        }

        
        public new void ShowStatus()
        {
            Console.WriteLine("SmartLock Status: Locked.");
        }

        
        public override void Operate()
        {
            Console.WriteLine("SmartLock is operating.");
        }

        public void Connect()
        {
            Console.WriteLine("SmartLock connected to network.");
        }

       
        public void LogActivity(string activity)
        {
            Console.WriteLine("Activity Log: " + activity);
        }
    }

   
    class PermissionChecker
    {
        const int Read = 1;
        const int Write = 2;
        const int Unlock = 4;

        public static void CheckPermissions()
        {
            int permission = 0;

            Console.WriteLine("\n BITWISE PERMISSIONS ");

           
            permission = permission | Read | Write;

            Console.WriteLine("Granted permissions: " + permission);

            Console.WriteLine("Can Read: " +
                ((permission & Read) != 0));

            
            permission = permission | Unlock;

            Console.WriteLine("After granting Unlock: " + permission);

            
            permission = permission ^ Write;

            Console.WriteLine("After toggling Write: " + permission);

            Console.WriteLine("Can Write: " +
                ((permission & Write) != 0));

           
            Console.WriteLine("NOT permission: " + (~permission));

            
            Console.WriteLine("Read shifted left: " + (Read << 1));

           
            Console.WriteLine("Unlock shifted right: " + (Unlock >> 1));
        }
    }

    
    class PointerOperations
    {
        public static unsafe void SwapDeviceIDs(int* a, int* b)
        {
            int temp = *a;
            *a = *b;
            *b = temp;
        }
    }

    
    class Program
    {
        static unsafe void Main(string[] args)
        {
            Console.WriteLine("SMART BUILDING DEVICE CONTROLLER");

            SmartLock lock1 = new SmartLock(101);

            Console.WriteLine("\n INHERITANCE AND POLYMORPHISM ");

            Device d = new SmartLock(101);

           
            d.ShowStatus();

           
            d.Operate();

            
            lock1.ShowStatus();

            Console.WriteLine("\nINTERFACE IMPLEMENTATION");

            lock1.Connect();
            lock1.LogActivity("Smart lock accessed.");

            Console.WriteLine("\n NETWORK CONNECTION ");

            lock1.ConnectToNetwork();

           
            PermissionChecker.CheckPermissions();

           
            Console.WriteLine("\nPOINTER SWAP");

            int id1 = 101;
            int id2 = 202;

            Console.WriteLine("Before swapping:");
            Console.WriteLine("ID 1: " + id1);
            Console.WriteLine("ID 2: " + id2);

            PointerOperations.SwapDeviceIDs(&id1, &id2);

            Console.WriteLine("After swapping:");
            Console.WriteLine("ID 1: " + id1);
            Console.WriteLine("ID 2: " + id2);

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}















