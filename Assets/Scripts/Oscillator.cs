using UnityEngine;

public class Oscillator : MonoBehaviour
{
    [SerializeField] Vector3 movementVector;
    [SerializeField] float speed;
     Vector3 startingPos;
     Vector3 endpos;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startingPos = transform.position;
        endpos = startingPos + movementVector;
    }

    // Update is called once per frame
    void Update()
    {
        float movementFactor = Mathf.PingPong(Time.time * speed, 1);
        transform.position = Vector3.Lerp(startingPos, endpos, movementFactor);
    }
}
