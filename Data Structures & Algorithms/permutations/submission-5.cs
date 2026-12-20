public class Solution {
    public List<List<int>> Permute(int[] nums) {
        List<List<int>> res = new ();

        List<int> comb = new ();

        Traverse(nums, res, comb);
        return res;
    }

    public void Traverse(int[] nums, List<List<int>> res, List<int> comb) {
        if (comb.Count == nums.Length) {
            res.Add(new List<int>(comb));
            return;
        }

        for (int i = 0; i < nums.Length; i++) {
            if (!comb.Contains(nums[i])) {
                comb.Add(nums[i]);
                Traverse(nums, res, comb);
                comb.RemoveAt(comb.Count - 1);
            }
        }
    }
}
