using System.Collections;
using UnityEngine;

//I used Claude to help make this script

public class CubePatrol : MonoBehaviour
{
    [SerializeField] private Transform[] waypoints;
    [SerializeField] private float speed = 3f;
    [SerializeField] private float waitAtPoint = 0.5f;
    [SerializeField] private bool pingPong = false; // false = loop back to the start
     [SerializeField] private Vector3 axis = Vector3.up;
    [SerializeField] private float degreesPerSecond = 30f;
    [SerializeField] private Space space = Space.Self;

    private int index;
    private int step = 1;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (waypoints.Length < 2) { enabled = false; return; }
        transform.position = waypoints[0].position;
        index = 0;
        StartCoroutine(Patrol());
    }

    private void Update()
    {
        transform.Rotate(axis.normalized * degreesPerSecond * Time.deltaTime, space);
    }


    private IEnumerator Patrol()
    {
        while (true)
        {
            index = NextIndex();
            Vector3 target = waypoints[index].position;

            while ((transform.position - target).sqrMagnitude > 0.0001f)
            {
                transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);
                yield return null;
            }

            if (waitAtPoint > 0f)
                yield return new WaitForSeconds(waitAtPoint);
        }
    }

    private int NextIndex()
    {
        if (!pingPong)
            return (index + 1) % waypoints.Length;

        if (index + step >= waypoints.Length || index + step < 0)
            step = -step;
        return index + step;
    }
}
