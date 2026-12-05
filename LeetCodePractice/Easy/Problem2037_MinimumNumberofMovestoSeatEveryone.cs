using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCodePractice.Easy
{
    public class Problem2037_MinimumNumberofMovestoSeatEveryone
    {
        public int MinMovesToSeat(int[] seats, int[] students)
        {
            seats = bubbleSort(seats);
            students = bubbleSort(students);
            // Array.Sort(seats);
            // Array.Sort(students);

            int sum = 0;
            for (int i = 0; i < seats.Length; i++)
            {
                sum += Math.Abs(seats[i] - students[i]);
            }

            return sum;

        }

        private int[] bubbleSort(int[] iArr)
        {
            for (int i = 0; i < iArr.Length; i++)
            {
                for (int j = 0; j < iArr.Length - 1 - i; j++)
                {
                    if (iArr[j] > iArr[j + 1])
                    {
                        int temp = iArr[j + 1];
                        iArr[j + 1] = iArr[j];
                        iArr[j] = temp;
                    }
                }
            }

            return iArr;
        }
    }
}
