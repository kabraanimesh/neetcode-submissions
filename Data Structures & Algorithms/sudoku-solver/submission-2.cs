public class Solution {
    public void SolveSudoku(char[][] board) {
        solve(board);
    }

    public bool solve(char[][] board) {
        for (int i = 0; i < board.Length; i++) {
            for (int j = 0; j < board[0].Length; j++) {
                if (board[i][j] == '.') {
                    for (int n = 1; n <= 9; n++) {
                        char c = (char)(n+'0');
                        if (possible(c, board, i, j)) {
                            board[i][j] = c;

                            if (solve(board)) {
                                return true;
                            }
                            else {
                                board[i][j] = '.';
                            }
                        }
                    }
                    return false;
                }
            }
        }
        return true;
    }

    public bool possible(char c, char[][] board, int row, int col) {
        for (int i = 0; i < 9; i++) {
            if (board[i][col] == c) return false;

            if (board[row][i] == c) return false;

            if (board[3*(row/3) + i/3][3*(col/3) + i % 3] == c) return false;
        }
        return true;
    }
}
