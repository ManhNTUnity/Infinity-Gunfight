using UnityEngine;

public class WaypointVisualizer : MonoBehaviour
{
    [Header("Waypoints")]
    public Transform[] waypoints;

    [Header("Gizmos Settings")]
    public float pointSize = 0.3f;
    public Color pointColor = Color.yellow;
    public Color lineColor = Color.cyan;

    private void OnDrawGizmos()
    {
        if (waypoints == null || waypoints.Length == 0) return;

        Gizmos.color = pointColor;

        // Vẽ từng waypoint
        foreach (var wp in waypoints)
        {
            if (wp == null) continue;
            Gizmos.DrawSphere(wp.position, pointSize);
        }

        // Vẽ đường nối giữa các waypoint
        Gizmos.color = lineColor;

        for (int i = 0; i < waypoints.Length - 1; i++)
        {
            if (waypoints[i] == null || waypoints[i + 1] == null) continue;
            Gizmos.DrawLine(waypoints[i].position, waypoints[i + 1].position);
        }
    }
}