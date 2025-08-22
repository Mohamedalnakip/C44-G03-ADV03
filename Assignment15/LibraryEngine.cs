namespace Assignment15;

public class LibraryEngine
{

    #region Case1

    // public static void ProcessBooks(List<Book> bList, BookFunctionPointer fPtr)
    // {
    //     foreach (Book B in bList)
    //     {
    //         Console.WriteLine(fPtr(B));
    //     }
    // }
    
    #endregion


    #region Case2

    public static void ProcessBooks(List<Book> bList, Func<Book, string> fPtr)
    {
        foreach (Book B in bList)
        {
            Console.WriteLine(fPtr(B));
        }
    }

    #endregion
   
}