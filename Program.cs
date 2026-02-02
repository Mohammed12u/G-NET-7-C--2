using System;

namespace CSharpAssignment
{
    class Program
    {
        // Class-level field
        static int classField = 100;

        static void Main(string[] args)
        {
            Console.WriteLine("C# FUNDAMENTALS - ASSIGNMENT WITH ANSWERS\n");

            #region Question 1: Regions
            /*
             * #region و #endregion بيستخدموا لتنظيم الكود
             * وطيّ (collapse) أجزاء كبيرة منه داخل الـ IDE
             * ملهمش أي تأثير على أداء البرنامج
             */
            #endregion

            #region Question 2: Explicit vs Implicit Variables
            // Explicit declaration: النوع مكتوب بوضوح
            int number = 10;

            // Implicit declaration: النوع بيتحدد وقت الـ compile
            var name = "Ahmed";

            // var لازم يتعمل له initialization
            #endregion

            #region Question 3: Constants
            /*
             * const: قيمة ثابتة لا يمكن تغييرها
             * بتستخدم لما القيمة مفيش سبب يتغير
             */
            const double PI = 3.14;
            const int MaxUsers = 100;
            #endregion

            #region Question 4: Class-level vs Method-level Scope
            /*
             * class-level: متاح لكل الميثودز داخل الكلاس
             * method-level: متاح داخل الميثود فقط
             */
            int localVariable = 50;
            Console.WriteLine(classField);     // ✔
            Console.WriteLine(localVariable);  // ✔
            #endregion

            #region Question 5: Block-level Scope
            if (true)
            {
                int blockVar = 20;
                Console.WriteLine(blockVar); // ✔
            }
            // Console.WriteLine(blockVar); ❌ خارج الـ block
            #endregion

            #region Question 6: Variable Lifetime
            /*
             * Local variable: بيتخلق وقت تنفيذ الميثود وبيموت بعدها
             * Static variable: بيعيش طول عمر البرنامج
             */
            #endregion

            #region Question 7: Garbage Collector
            /*
             * Garbage Collector مسؤول عن حذف الـ objects
             * اللي مبقاش ليها reference في الذاكرة
             */
            #endregion

            #region Question 8: Variable Shadowing
            int x = 5;
            {
                int y = 10; // ينفع
                // int x = 20; ❌ C# لا يسمح بالـ shadowing داخل نفس الميثود
            }
            #endregion

            #region Question 9: Naming Rules
            /*
             * 1. لا يبدأ برقم
             * 2. لا يحتوي على مسافات
             * 3. لا يستخدم كلمات محجوزة
             * 4. Case-sensitive
             * 5. يبدأ بحرف أو _
             */
            #endregion

            #region Question 10: Naming Conventions
            /*
             * Local variables: camelCase
             * Class names: PascalCase
             * Constants: PascalCase أو ALL_CAPS
             */
            #endregion

            #region Question 11: Error Types
            /*
             * Syntax error: int x = ; 
             * Runtime error: division by zero
             * Logical error: جمع بدل ضرب
             */
            #endregion

            #region Question 12: Exception Handling Importance
            /*
             * يمنع البرنامج من الانهيار
             * يسمح بالتعامل مع الأخطاء بشكل آمن
             */
            #endregion

            #region Question 13: try-catch-finally
            try
            {
                int a = 10 / 1;
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine("Cannot divide by zero");
            }
            finally
            {
                Console.WriteLine("Finally always executes");
            }
            #endregion

            #region Question 14: Common Exceptions
            /*
             * DivideByZeroException
             * NullReferenceException
             * IndexOutOfRangeException
             * FormatException
             * InvalidCastException
             */
            #endregion

            #region Question 15: Multiple Catch Blocks
            try
            {
                int[] arr = new int[2];
                Console.WriteLine(arr[5]);
            }
            catch (IndexOutOfRangeException)
            {
                Console.WriteLine("Index error");
            }
            catch (Exception)
            {
                Console.WriteLine("General error");
            }
            #endregion

            #region Question 16: throw vs throw ex
            /*
             * throw;      -> يحافظ على Stack Trace
             * throw ex;   -> يفقد Stack Trace
             */
            #endregion

            #region Question 17: Stack vs Heap
            /*
             * Stack: value types, local variables
             * Heap: reference types, objects
             */
            #endregion

            #region Question 18: Value vs Reference Types
            int a1 = 10;
            int a2 = a1;
            a2 = 20; // a1 = 10

            int[] arr1 = { 1, 2, 3 };
            int[] arr2 = arr1;
            arr2[0] = 99; // arr1[0] = 99
            #endregion

            #region Question 19: Object in C#
            /*
             * كل الأنواع في C# بترث من System.Object
             * methods:
             * - ToString()
             * - Equals()
             * - GetHashCode()
             * - GetType()
             */
            #endregion
        }
    }
}
