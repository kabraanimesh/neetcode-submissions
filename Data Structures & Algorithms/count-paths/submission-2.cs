public class Solution {
    int[][] dir = new int[][] {
        new int[] {0,1},
        new int[] {1,0}
    };
    public int UniquePaths(int m, int n) {
        int[,] dp = new int[m,n];
        for (int i = 0; i < m; i++) {
            for (int j = 0; j < n; j++) {
                dp[i,j] = -1;
            }
        }

        return Solve(0, 0, m, n, dp);
    }

    public int Solve(int i, int j, int m, int n, int[,] dp) {
        if (i == m-1 && j == n-1) {            
            return 1;
        }
        if (dp[i,j] != -1) {
            return dp[i,j];
        }
        int count = 0;
        foreach (var d in dir) {
            int r = d[0] + i;
            int c = d[1] + j;

            if (!OOB(r, c, m, n)) {
                count += Solve(r, c, m, n, dp);
            }
        }
        return dp[i,j] = count;
    }

    public bool OOB(int i, int j, int m, int n) {
        if (i < 0 || j < 0 || i == m || j == n) return true;
        return false;
    }


}
