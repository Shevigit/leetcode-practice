using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace leetCode
{
    internal class Program
    {
        public ListNode AddTwoNumbers(ListNode l1, ListNode l2)
        {
            ListNode l3 = new ListNode(0);
            ListNode l4 = l3; // שומר את הראש כדי להחזיר בסוף
            int carry = 0;

            while (l1 != null || l2 != null || carry != 0)
            {
                int val1 = (l1 != null) ? l1.val : 0;
                int val2 = (l2 != null) ? l2.val : 0;
                int sum = val1 + val2 + carry;

                l3.val = sum % 10;
                carry = sum / 10;

                // אם יש עוד משהו לעיבוד, יוצרים node חדש
                if (l1?.next != null || l2?.next != null || carry != 0)
                {
                    l3.next = new ListNode(0);
                    l3 = l3.next;
                }

                if (l1 != null) l1 = l1.next;
                if (l2 != null) l2 = l2.next;
            }

            return l4;
        }
        static void Main(string[] args)
        {


        }
    }
}
