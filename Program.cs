using System.Transactions;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Assignment_11._2
{
    //Two assignments in 11.2.
    //Status: 11.2.1 Complete
    //Status: 11.2.2 Complete tested on LeetCode
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] prices = [7, 1, 5, 3, 6, 4];
            PrintArray(prices);
            Console.WriteLine("Max profit is: " + MaximizeProfit(prices));
            prices = [7, 6, 4, 3, 1];
            PrintArray(prices);
            Console.WriteLine("Max profit is: " + MaximizeProfit(prices));
            prices = [7, 2, 12, 1, 5];
            PrintArray(prices);
            Console.WriteLine("Max profit is: " + MaximizeProfit(prices));
            Console.WriteLine();
            Console.WriteLine("ReverseLinkedList was tested on LeetCode and works.");
            Console.ReadKey();
            
        }

        //Given an array prices where prices[i] is the price of a given stock on the ith day.
        //Maximize profit by choosing a single day to buy one stock and choosing a future day
        //to sell that stock.
        //Return the maximum profit you can achieve from this transaction.
        //Return 0 if unable to make profit.
        //Time complexity is O(n).
        static int MaximizeProfit(int[] prices)
        {
            int profit = 0;
            int startIndex = 0;
            if (prices == null) { return profit; }
            else //checking for descending prices and where to start
            {
                bool isLosing = true;
                int i = 0;
                while (isLosing && i < prices.Length-1)
                {
                    if (prices[i] < prices[i + 1])
                    {
                        startIndex = i;
                        isLosing = false;
                    }
                    else 
                        i++;
                }
                if (isLosing) {return profit; }
            }
            
            int bestBuyIndex = startIndex;            
            int bestSellIndex;
            int tempProfit = 0;
            for (int i = startIndex+1; i < prices.Length; i++)
            {
                if (prices[bestBuyIndex] < prices[i])
                {
                    tempProfit = prices[i] - prices[bestBuyIndex];
                    if (tempProfit > profit) 
                    { 
                        profit = tempProfit;
                        bestSellIndex = i;
                    }
                }
                else //next day is a lower price
                {
                    bestBuyIndex = i;
                }
            }
                return profit;
        }
        static void PrintArray(int[] intArr)
        {
            foreach (int num in intArr)
                Console.Write(num + " ");
            Console.WriteLine();
        }



        //ASSIGMENT 2:
        //Given the head of a singly linked list, reverse the list, and return the reversed list.
        public class ListNode
        {
            public int val;
            public ListNode next;
            public ListNode(int val = 0, ListNode next = null)
            {
                this.val = val;
                this.next = next;
            }
            
        }
        public ListNode ReverseList(ListNode head)
        {
            if (head == null) return null;
            if (head.next == null)
            {
                return head;

            }
            else
            {
                ListNode returnNode = ReverseList(head.next);
                ListNode temp = returnNode;
                while (temp.next != null)
                {
                    temp = temp.next;
                }
                temp.next = head;
                temp.next.next = null;
                return returnNode;
            }

        }
    }
}
