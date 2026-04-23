using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WF_Do_An
{
   
        public class Node
        {
            public Node next;
            public object data;
        }
        public class MyStack
        {
            Node top; //con trỏ luôn chỉ vào 
            public bool IsEmpty()
            {
                return top == null;
            }
            public void Push(object ele)
            {
                Node newnode = new Node();
                newnode.data = ele;
                newnode.next = top;
                top = newnode; //trả top lại vị trí mới
            }
            public object Pop() //trả về kiểu dữ liệu mình lấy ra
            {
                if (IsEmpty()) //TH không có gì, return luôn
                    return null;
                Node d = top;
                top = top.next;
                return d.data;
            }
            public object Peek() //giống Pop nhưng kh xóa số vừa lấy ra khỏi stack
            {
                if (IsEmpty()) //TH không có gì, return luôn
                    return null;

                return top.data;
            }
            public bool Contains(object x) //chỉ dùng push,pop,top
                                           //không được thay đổi stack ban đầu
            {
                //Tạo stack phụ để lưu giá trị khi bốc ptu
                //Lặp lại quá trình bốc đến khi stack rỗng
                // - so sánh ptu bốc ra với x
                //      + nếu bằng: bốc trả từ stack phụ sang stack chính, return true
                //      + nếu không tìm thấy, hoàn trả stack phụ sang stack chính, return false
                MyStack b = new MyStack();
                while (!this.IsEmpty())//this là stack chính
                {
                    object temp = this.Peek();
                    if (temp.Equals(x))
                    {
                        while (!b.IsEmpty())
                            this.Push(b.Pop());
                        return true;
                    }
                    else
                    {
                        b.Push(this.Pop());
                    }

                }
                while (!b.IsEmpty())
                {
                    this.Push(b.Pop());
                }
                return false;

            }
            public int Count()
            {
                int count = 0;
                MyStack c = new MyStack();
                while (!this.IsEmpty())
                {
                    c.Push(this.Pop());
                    count++;

                }
                while (!c.IsEmpty())
                {
                    this.Push(c.Pop());
                }
                return count;
            }
            public void Clear()
            {
                while (!this.IsEmpty())
                {
                    this.Pop();
                }
            }
            public void Sort()
            {
                List<object> temp = new List<object>(); // Tạo danh sách tạm để lưu các phần tử trong Stack
                while (!IsEmpty()) // Lặp cho đến khi Stack rỗng
                    temp.Add(Pop()); // Lấy từng phần tử khỏi Stack và lưu vào danh sách

                temp.Sort(); // Sắp xếp danh sách

                for (int i = 0; i < temp.Count; i++) // Duyệt lại danh sách đã lưu
                    Push(temp[i]); // Đưa các phần tử trở lại Stack
            }
        }
    }

