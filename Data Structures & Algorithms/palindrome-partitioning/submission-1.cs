public class Solution {
    public List<List<string>> Partition(string s) {
        List<List<string>> res = new ();
        int n = s.Length;
        bool[][] dp = new bool[n][];
        for (int i = 0; i < n; i++) {
            dp[i] = new bool[n];
        }

        BackTrack(s, res, 0, new List<string>(), dp);
        return res;
    }

    public void BackTrack(string s, List<List<string>> res, int i, List<string> comb, bool[][] dp) {
        if (s.Length == i) {
            res.Add(new List<string>(comb));
            return;
        }

        for (int j = i; j < s.Length; j++) {
            if (Palindrome(i,j,s,dp)) {
                var sub = s.Substring(i, j-i+1);
                comb.Add(sub);
                BackTrack(s, res, j+1, comb, dp);
                comb.RemoveAt(comb.Count - 1);
            }
        }        
    }

    public bool Palindrome(int i, int j, string s, bool[][] dp) {
        if (i > j) return true;
        if (dp[i][j]) return true;

        if (s[i] != s[j]) return dp[i][j] = false;

        return dp[i][j] = Palindrome(i+1, j-1, s, dp);
        
    }
}
