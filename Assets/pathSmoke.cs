// using UnityEngine;

// public class FollowThePath : MonoBehaviour {

//     // Array of waypoints to walk from one to the next one
//     [SerializeField]
//     private Transform[] waypoints;

//     // Walk speed that can be set in Inspector
//     [SerializeField]
//     private float moveSpeed = 2f;

//     // Index of current waypoint from which Enemy walks
//     // to the next one
//     private int waypointIndex = 0;

// 	// Use this for initialization
// 	private void Start () {

//         // Set position of Enemy as position of the first waypoint
//         transform.position = waypoints[waypointIndex].transform.position;
// 	}
	
// 	// Update is called once per frame
// 	private void Update () {

//         // Move Enemy
//         Move();
// 	}

//     // Method that actually make Enemy walk
//     private void Move()
//     {
//         // If Enemy didn't reach last waypoint it can move
//         // If enemy reached last waypoint then it stops
//         if (waypointIndex <= waypoints.Length - 1)
//         {

//             // Move Enemy from current waypoint to the next one
//             // using MoveTowards method
//             transform.position = Vector2.MoveTowards(transform.position,
//                waypoints[waypointIndex].transform.position,
//                moveSpeed * Time.deltaTime);

//             // If Enemy reaches position of waypoint he walked towards
//             // then waypointIndex is increased by 1
//             // and Enemy starts to walk to the next waypoint
//             if (transform.position == waypoints[waypointIndex].transform.position)
//             {
//                 waypointIndex += 1;
//             }
//         }
//     }
// }
using UnityEngine;

public class FollowThePath : MonoBehaviour
{
    // Array of waypoints to walk from one to the next one
    [SerializeField]
    private Transform[] waypoints;

    // Walk speed that can be set in Inspector
    [SerializeField]
    private float moveSpeed = 2f;

    // Jarak minimum ke waypoint sebelum dianggap tercapai
    [SerializeField]
    private float reachDistance = 0.1f; // Sesuaikan nilai ini sesuai kebutuhan

    // Index of current waypoint from which Enemy walks
    // to the next one
    private int waypointIndex = 0;

    // Use this for initialization
    private void Start()
    {
        // Pastikan ada waypoint yang diatur
        if (waypoints == null || waypoints.Length == 0)
        {
            Debug.LogError("Waypoints array is empty or null! Please assign waypoints in the Inspector.");
            enabled = false; // Menonaktifkan script jika tidak ada waypoint
            return;
        }

        // Set position of the object as position of the first waypoint
        transform.position = waypoints[waypointIndex].transform.position;
    }

    // Update is called once per frame
    private void Update()
    {
        // Move the object
        Move();
    }

    // Method that actually makes the object walk
    private void Move()
    {
        // If the object hasn't reached the last waypoint, it can move
        // If the object reached the last waypoint, it stops
        if (waypointIndex < waypoints.Length) // Gunakan '<' karena index dimulai dari 0
        {
            // Move the object from current waypoint to the next one
            // using Vector3.MoveTowards for 3D compatibility
            transform.position = Vector3.MoveTowards(transform.position,
                                                    waypoints[waypointIndex].transform.position,
                                                    moveSpeed * Time.deltaTime);

            // If the object reaches position of the waypoint it walked towards
            // then waypointIndex is increased by 1
            // and the object starts to walk to the next waypoint
            if (Vector3.Distance(transform.position, waypoints[waypointIndex].transform.position) < reachDistance)
            {
                waypointIndex += 1;
            }
        }
        else
        {
            // Opsional: Lakukan sesuatu ketika objek mencapai waypoint terakhir
            // Misalnya, hentikan pergerakan atau loop kembali ke waypoint pertama
            // Debug.Log("Reached the end of the path!");
            // this.enabled = false; // Menghentikan script
            // waypointIndex = 0; // Mengulang jalur dari awal
        }
    }
}