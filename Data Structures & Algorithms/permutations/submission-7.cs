public class Solution {
    public List<List<int>> Permute(int[] nums) {
        List<List<int>> res = new ();

        HashSet<int> comb = new ();
        bool[] map = new bool[nums.Length];
        Traverse(nums, res, comb, map);
        return res;
    }

    public void Traverse(int[] nums, List<List<int>> res, HashSet<int> comb, bool[] map) {
        if (comb.Count == nums.Length) {
            res.Add(new List<int>(comb));
            return;
        }

        for (int i = 0; i < nums.Length; i++) {

            if (!map[i]) {
                comb.Add(nums[i]);
                map[i] = true;
                Traverse(nums, res, comb, map);
                comb.Remove(nums[i]);
                map[i] = false;
            }
        }
    }
}
