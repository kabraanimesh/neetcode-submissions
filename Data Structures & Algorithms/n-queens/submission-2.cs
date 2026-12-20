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

        int[] leftRow = new int[n];
        int[] lowerDiag = new int[2*n-1];
        int[] upperDiag = new int[2*n-1];
        Traverse(0, ans, comb, n, leftRow, lowerDiag, upperDiag);
        return ans;        
    }

    public void Traverse(int col, List<List<string>> ans, List<char[]> comb, int n, int[] leftRow, int[] lower, int[] upper) {
        if (col == n) {
            List<string> board = new List<string>();
            foreach (var row in comb) {
                board.Add(new string(row));
            }
            ans.Add(board);
            return;
        }

        for (int r = 0; r < n; r++) {
            if (leftRow[r] == 0 && lower[r+col] == 0 && upper[n-1+col-r] == 0) {
                comb[r][col] = 'Q';
                leftRow[r] = 1;
                lower[r+col] = 1;
                upper[n-1+col-r] = 1;
                Traverse(col+1, ans, comb, n, leftRow, lower, upper);
                comb[r][col] = '.';
                leftRow[r] = 0;
                lower[r+col] = 0;
                upper[n-1+col-r] = 0;
            }
        }
    }
}
