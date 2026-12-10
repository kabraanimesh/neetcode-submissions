public class Solution {
    public bool CanFinish(int numCourses, int[][] pre) {
        List<List<int>> adj = new ();

        for (int i = 0; i < numCourses; i++) {
            adj.Add(new List<int>());
        }

        int[] indegree = new int[numCourses];
        foreach (var p in pre) {
            adj[p[1]].Add(p[0]);
            indegree[p[0]]++;
        }

        Queue<int> q = new ();
        for (int i = 0; i < numCourses; i++) {
            if (indegree[i] == 0) {
                q.Enqueue(i);
            }
        }

        int count = 0;
        while (q.Count > 0) {
            var node = q.Dequeue();
            count++;

            foreach (var next in adj[node]) {
                indegree[next]--;
                if (indegree[next] == 0) {
                    q.Enqueue(next);
                }
            }

        }

        return count == numCourses;
    }
}
