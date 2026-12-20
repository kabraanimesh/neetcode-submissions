public class Solution {
    public List<List<int>> CombinationSum2(int[] candidates, int target) {
        List<List<int>> res = new ();
        List<int> comb = new ();
        Array.Sort(candidates);
        Traverse(0, res, comb, candidates, target);
        return res;
    }

    public void Traverse(int index, List<List<int>> res, List<int> comb, int[] cand, int target) {
        
            if (target == 0) {
                res.Add(new List<int>(comb));
                return;
            }
        

        for (int i = index; i < cand.Length; i++) {
            if (i > index && cand[i] == cand[i-1]) continue;
            if (cand[i] > target) break;
            comb.Add(cand[i]);
            Traverse(i+1, res, comb, cand, target - cand[i]);
            comb.RemoveAt(comb.Count - 1);
        }
    }
}
