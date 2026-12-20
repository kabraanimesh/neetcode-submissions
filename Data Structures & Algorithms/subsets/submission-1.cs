public class Solution {
    public void FindSubSet(int index, List<List<int>> res, List<int> comb, int[] nums) {
        if (index == nums.Length) {
            res.Add(new List<int>(comb));
            return;
        }
        comb.Add(nums[index]);
        FindSubSet(index+1, res, comb, nums);
        comb.RemoveAt(comb.Count - 1);
        FindSubSet(index+1, res, comb, nums);
    }
    public List<List<int>> Subsets(int[] nums) {
        Array.Sort(nums);
        List<List<int>> res = new ();

        FindSubSet(0, res, new List<int>(), nums);
        return res;
    }
}
