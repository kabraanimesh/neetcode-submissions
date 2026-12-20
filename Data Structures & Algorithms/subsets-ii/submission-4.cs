public class Solution {
    public List<List<int>> SubsetsWithDup(int[] nums) {
        List<List<int>> res = new ();
        List<int> comb = new ();
        Array.Sort(nums);
        Traverse(0, res, comb, nums);
        res.Add(new List<int>());
        return res;
    }

    public void Traverse(int index, List<List<int>> res, List<int> comb, int[] nums) {
        if (comb.Any()) {
            res.Add(new List<int>(comb));
        }

        for (int i = index; i < nums.Length; i++) {
            if (i > index && nums[i] == nums[i-1]) continue;
            comb.Add(nums[i]);
            Traverse(i+1, res, comb, nums);
            comb.RemoveAt(comb.Count - 1);
        }
    }
}
