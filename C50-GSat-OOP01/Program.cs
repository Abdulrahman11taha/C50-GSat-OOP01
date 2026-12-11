using System.Threading.Channels;

namespace C50_GSat_OOP01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 1
            //Question 1:
            //a)  What happens when a DeliveryAddress variable is copied into another variable and the copy is modified?
            // DeliveryAddress is a struct (Value Type), so copying it makes a separate copy in memory.
            //   If we change the copy, the original one stays the same.
            // b) What happens when a Customer variable is copied into another variable and one variable modifies the object
            //  Customer is a class (Reference Type), so copying it just copies the reference to the same object. 
            //   If we change one, the other changes too.
            #endregion
        }
    }
}
