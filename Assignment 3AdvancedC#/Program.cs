namespace Assignment_3AdvancedC_
{
    internal class Program
    {
        #region Q.1) Func
        //public static void ReverseQueue<T>(Queue<T>queue)
        //     { 
        //       if (queue==null || queue.Count==0)
        //        return;

        //       Stack<T> stack = new Stack<T>();

        //    while(queue.Count>0)
        //    {
        //        stack.Push(queue.Dequeue());

        //    }

        //while (stack.Count > 0)
        //{
        //    queue.Enqueue(stack.Pop());
        //}


        // }
        #endregion

        #region Q.2) Func
        //public static bool  IsBalanced(string input)
        //    {
        //      Stack<char> stack = new Stack<char>();

        //       foreach (char c in input)
        //       {
        //           if (c == '(' || c == '{' || c == '[')
        //           {
        //              stack.Push(c);
        //           }
        //           else if ( c==')' || c=='}' || c==']')
        //           { 
        //              if(stack.Count==0)
        //                 return false;

                     //char top = stack.Pop();

           //           if ((c==')' && top!='(') || (c=='}' && top!='{') || (c==']' && top!='['))
           //           {
           //             return false;
           //           }
           //        }
           //    }
           //    return stack.Count==0;
            
           //}
        #endregion
        static void Main(string[] args)
        {
            #region Q.1)
            //Queue<int> queue = new Queue<int>();
            //queue.Enqueue(1);
            //queue.Enqueue(2);
            //queue.Enqueue(3);
            //queue.Enqueue(4);

            //Console.WriteLine("The original Queue :  " + string.Join (" ,",queue));

            //Console.WriteLine("==========================================================");

            //ReverseQueue(queue);
            //Console.WriteLine("The Reverse Queue : " + string.Join(" ,",queue));


            #endregion

            #region Q.2) 
            //string input = "[()] { }".Replace("  ", "  ");

            //if (IsBalanced(input))
            //    Console.WriteLine("Balanced");
            //else
            //    Console.WriteLine("Not Balanced");
            #endregion
        }

    }
}
