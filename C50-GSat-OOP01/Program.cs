using System.Data;
using System.Threading.Channels;
using System.Timers;
using static System.Runtime.InteropServices.JavaScript.JSType;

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

            #region Question 2
            // a) Identify at least three problems with this design from an encapsulation perspective. 

            //1. No validation: anyone can enter invalid data like negative weight or empty description.
            //2. No control: external code can change the fields directly at any time.
            //3. Hard to update later: if we add rules later, we might break the existing code.

            // b) How can private fields and public properties improve this design?

            //Private fields hide the data, and public properties work as a gate to validate the input
            //before saving it(e.g., making sure weight > 0) or make some fields read-only.
            #endregion
        }
    }
}
