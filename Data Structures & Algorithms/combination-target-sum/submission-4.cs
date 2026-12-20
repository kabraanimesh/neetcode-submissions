public class Solution {
    public List<List<int>> CombinationSum(int[] nums, int target) {
        List<List<int>> res = new ();

        List<int> comb = new ();

        Traverse(0, res, comb, nums, target);
        return res;
    }

    public void Traverse(int index, List<List<int>> res, List<int> comb, int[] nums, int target) {
        if (index == nums.Length) {
            if (target == 0) {
                res.Add(new List<int>(comb));
            }
            return;        
        }
        
        if (nums[index] <= target) {            
            comb.Add(nums[index]);
            // take
            Traverse(index, res, comb, nums, target - nums[index]);
            comb.RemoveAt(comb.Count - 1);
        }

        Traverse(index+1, res, comb, nums, target);
    }
}
