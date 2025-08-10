using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class ArrayDSA
    {
        public void MaxMin()
        {
            int[] ArrNo = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            int MaxNo = ArrNo[0];
            int MinNo = ArrNo[0];
            for (int i = 0;i< ArrNo.Length; i++) {
                if (ArrNo[i] > MaxNo)
                {
                    MaxNo = ArrNo[i];
                }
                if (ArrNo[i] < MinNo) { 
                    MinNo = ArrNo[i]; 
                }
            }

            Console.WriteLine("Max No: " + MaxNo + " and Min No:" + MinNo);
            Console.ReadKey();

        }
        public void ReverseArray()
        {
            int[] ArrNo = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            int[] RevArrNo = new int[ArrNo.Length];
            for (int i = 0; i < ArrNo.Length; i++)
            {
                RevArrNo[i] = ArrNo[ArrNo.Length - 1 - i];
                Console.WriteLine(RevArrNo[i]);
            }
            //Console.WriteLine("Reversed Array: " + string.Join(", ", RevArrNo));
            Console.ReadKey();
        }
        public void RevofNo()
        {
            int No = 123456;
            int RevNo = 0;
            while (No > 0)
            {
                int rem = No % 10;
                RevNo = (RevNo * 10) + rem;
                No = No / 10;
            }
            Console.WriteLine("Reversed Number: " + RevNo);
            Console.ReadKey();
        }
        public void RemoveDuplicatenofromArray()
        {
            //using linq
            //int[] arrno = { 1,1,2,2,3,3};
            //arrno = arrno.Distinct().ToArray();
            //Console.Write(string.Join(",",arrno));

            int[] arr = { 1, 2, 3, 2, 4, 1, 5, 3 };

            int n = arr.Length;
            int[] uniqueArr = new int[n];
            int uniqueCount = 0;

            for (int i = 0; i < n; i++)
            {
                bool isDuplicate = false;
                for (int j = 0; j < uniqueCount; j++)
                {
                    if (arr[i] == uniqueArr[j])
                    {
                        isDuplicate = true;
                        break;
                    }
                }
                if (!isDuplicate)
                {
                    uniqueArr[uniqueCount] = arr[i];
                    uniqueCount++;
                }
            }
            for (int i = 0; i < uniqueCount; i++)
            {
                Console.Write(uniqueArr[i] + " ");
            }
            Console.ReadKey();
        }
        public void FindSecLargNo()
        {
            int[] arrno = { 10,20,30,40};
            int largno = int.MinValue;
            int Secondlargeno = int.MinValue;
            for (int i = 0; i < arrno.Length; i++)
            {
                if (arrno[i] > largno)
                {
                    Secondlargeno = largno;
                    largno = arrno[i];
                }
                else if (arrno[i]>Secondlargeno&& arrno[i]!=largno)
                {
                    Secondlargeno = arrno[i];
                }
            }
            Console.WriteLine("2nd Largest Number: " + Secondlargeno);
            Console.ReadKey();
        }
    }
}
