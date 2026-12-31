// delegate is a type-safe function pointer to hold reference of a function
// one-way pipeline.
// used to dump the data into eventHandler method
// <Access Modifier> delegate <Return Type> <Delegate Name> (Parameter List)

using Delegates;

// delegate
//public delegate void WorkPerformedHandler(int hours, WorkType workType);

// handler method who gets the data from the delegates
// both have the same number, type and order of paramenters
// both have the same access modifier
// both have the same return type
// identifer can be different

//public void Manager_WorkPerformed(int workHours, WorkType workType)
//{
//    //Processing the data
//}

// 1. declare an delegate
public delegate void WorkPerformedHandler(int hours, WorkType workType);

class Program
{
    static void Main(string[] args)
    {
        // 3. assign the handler to an delegate
        WorkPerformedHandler dele1 = new WorkPerformedHandler(Manager_WorkPerformed);
        // 4. invoke the handler using delegate
        dele1.Invoke(10, WorkType.Golf);
    }

    // 2. create an handler method
    public static void Manager_WorkPerformed(int hours, WorkType workType)
    {
        Console.WriteLine("Work Performed by Event Handler");
        Console.WriteLine($"Work Hours: {hours}, Work Type: {workType}");
    }
}

