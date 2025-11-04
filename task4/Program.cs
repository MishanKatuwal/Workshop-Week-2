int[] nums = { 8, 3, 5, 1, 9 };
Array.Sort(nums);
Array.Reverse(nums);
for (int i = 0; i < nums.Length; i++) Console.WriteLine(nums[i]);
Console.WriteLine($"Index of 5: {Array.IndexOf(nums, 5)}");
