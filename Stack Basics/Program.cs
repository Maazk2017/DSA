namespace Stack_Basics
{

    internal class Program
    {
        public static void DisplayStack(Stack<string> st)
        {
            foreach (var item in st)
            {
                Console.Write(item + " ");
            }
        }

        public static void DisplayStack(Stack<int> st)
        {
            foreach (var item in st)
            {
                Console.Write(item + " ");
            }
        }

        public static void TraverseStack(Stack<int> st)
        {
            Stack<int> newSt = new Stack<int>();
            while(st.Count > 0)
            {
                int elem = st.Pop();
                newSt.Push(elem);
                Console.Write(elem + " ");
            }

            while (newSt.Count > 0)
            {
                st.Push(newSt.Pop());
            }
        }

        public static void Get(Stack<int> st, int idx)
        {
            Stack<int> st2 = new Stack<int>();
            while(st.Count > idx+1)
            {
                st2.Push(st.Pop());
            }

            Console.WriteLine(st.Peek());

            while (st2.Count > 0)
            {
                st.Push(st2.Pop());
            }

        }

        public static void InsertBottom(Stack<int> st, int ele)
        {
            if (st.Count == 0)
            {
                st.Push(ele);
                return;
            }

            int top = st.Pop();
            InsertBottom(st, ele);
            st.Push(top);
        }
        static void Main(string[] args)
        {
            //Stack<string> st = new Stack<string>();

            //st.Pop(); // underflow

            //st.Push("Laura");
            //st.Push("Cobin");
            //st.Push("Warren");
            //st.Push("Jacob");
            //st.Push("Alexandar");
            //DisplayStack(st);
            //Console.WriteLine(" ");

            //st.Pop();
            //DisplayStack(st);
            //Console.WriteLine(" ");

            //Console.WriteLine(st.Peek());

            // 
            Stack<int> intSt = new Stack<int>();
            intSt.Push(10);
            intSt.Push(40);
            intSt.Push(-2);
            intSt.Push(30);
            intSt.Push(80);
            //TraverseStack(intSt);

            //
            //Get(intSt, 2);

            // InsertAtBotton
            Stack<int> st1 = new Stack<int>();
            st1.Push(10);
            st1.Push(20);
            st1.Push(30);
            st1.Push(40);
            //InsertBottom(st1, 50);
            //DisplayStack(st1);


            //
            MyStack mst = new MyStack();
            mst.Push(10);
            mst.Push(20);
            mst.Push(30);
            mst.Push(40);

            mst.Display();
            Console.WriteLine(mst.Peek());
            Console.WriteLine(mst.Size());
            mst.Pop();
            mst.Display();
        }


        
    }
}
