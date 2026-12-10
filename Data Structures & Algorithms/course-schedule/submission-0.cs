public class Solution {   

    public bool CanFinish(int numCourses, int[][] pre) {
        List<List<int>> adj = new ();

        for (int i = 0; i < numCourses; i++) {
            adj.Add(new List<int>());
        }

        foreach (var p in pre) {
            adj[p[1]].Add(p[0]);
        }

        bool[] vis = new bool[numCourses];
        bool[] path = new bool[numCourses];

        for (int i = 0; i < numCourses; i++) {
            if (!vis[i] && dfs(i, adj, vis, path)) {
                return false;
            }
        }

        return true;
    }

    public bool dfs(int node, List<List<int>> adj, bool[] vis, bool[] path) {
        vis[node] = true;
        path[node] = true;

        foreach (var next in adj[node]) {
            if (!vis[next] && dfs(next, adj, vis, path)) return true;
            else if (path[next]) return true;
        }

        path[node] = false;
        return false;
    }
}
