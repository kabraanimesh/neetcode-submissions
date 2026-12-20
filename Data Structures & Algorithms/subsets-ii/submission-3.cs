public class Solution {
    public List<List<int>> SubsetsWithDup(int[] nums) {
        Array.Sort(nums);
        List<List<int>> res = new ();

        Traverse(0, nums, res, new List<int>());
        return res;
    }

    public void Traverse(int index, int[] nums, List<List<int>> res, List<int> comb) {
        res.Add(new List<int>(comb));       

        for (int i = index; i < nums.Length; i++) {
            if (i != index && nums[i] == nums[i-1]) continue;
            comb.Add(nums[i]);
            Traverse(i+1, nums, res, comb);
            comb.RemoveAt(comb.Count - 1);
        };
    }
}
