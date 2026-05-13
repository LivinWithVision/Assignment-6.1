namespace Assignment_6._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            LinkedList houseList = new LinkedList();
            houseList.AddFirst(123, "123 Main St", House.HouseType.Ranch);
            houseList.AddLast(456, "456 Oak Ave", House.HouseType.Colonial);
            houseList.HouseSearch(456);

            int[] nums = {0, 1, 0, 3, 12 };
            SortZeroes(nums);
            foreach (var num in nums)
            {
                Console.Write(num + " ");
            }

        }

        static void SortZeroes(int[] nums)
        {
            int moveTo = 0;
            for (int i = 0; i < nums.Length; i++)
            {
                if (nums[i] != 0)
                {
                    int temp = nums[moveTo];
                    nums[moveTo] = nums[i];
                    nums[i] = temp;
                    moveTo++;
                }
            }
        }
    }
}
