public class Solution {
    public bool isSafe(int row, int col, List<char[]> mat, int n) {
        int drow = row;
        int dcol = col;
        // same row
        while (row >= 0 && col >= 0) {
            if (mat[row][col] == 'Q') return false;
            row--;
            col--;
        }
        row = drow;
        col = dcol;
        while (row >= 0 && col >= 0) {
            if (mat[row][col] == 'Q') return false;
            col--;
        }
        row = drow;
        col = dcol;
        while (col >= 0 && row < n) {
            if (mat[row][col] == 'Q') return false;
            col--;
            row++;
        }

        return true;
    }
    public List<List<string>> SolveNQueens(int n) {
        List<List<string>> ans = new ();
        List<char[]> comb = new ();
        
        for (int i = 0; i < n; i++) {
            char[] row = new char[n];
            Array.Fill(row, '.');
            comb.Add(row);
        }
        Traverse(0, ans, comb, n);
        return ans;        
    }

    public void Traverse(int col, List<List<string>> ans, List<char[]> comb, int n) {
        if (col == n) {
            List<string> board = new List<string>();
            foreach (var row in comb) {
                board.Add(new string(row));
            }
            ans.Add(board);
            return;
        }

        for (int r = 0; r < n; r++) {
            if (isSafe(r, col, comb, n)) {
                comb[r][col] = 'Q';
                Traverse(col+1, ans, comb, n);
                comb[r][col] = '.';
            }
        }
    }
}
