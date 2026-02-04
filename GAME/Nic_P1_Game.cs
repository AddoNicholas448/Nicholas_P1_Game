using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Nic_P1_Game : MonoBehaviour
{
    public float moveSpeed = 0.5f;
    public float rotationSpeed = 90.0f;
    public float scaleSpeed = 0.5f;
    public float maxScale = 1.0f;

    private Vector3 initialScale;

    // Start is called before the first frame update
    void Start()
    {
        initialScale =transform.localScale;

    }

    // Update is called once per frame
    void Update()
    {
       Vector3 translation = new Vector3(1, 0, 0) * moveSpeed * Time.deltaTime;
        transform.Translate(translation); 

        Vector3 rotation = new Vector3(0, rotationSpeed * Time.deltaTime, 0);
        transform.Rotate(rotation);

        transform.localScale += Vector3.one * scaleSpeed * Time.deltaTime;

        // Restart if object reaches min scale limit
        if (transform.localScale.x <= initialScale.x * 0.5f) // min limit is 50% of initial
        {
            transform.localScale = initialScale;
            transform.position = Vector3.zero;
        }
    }

}
