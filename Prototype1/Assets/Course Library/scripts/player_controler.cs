using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    public float speed = 20;
    public float turnSpeed = 10;
    public float horizontalInput;
    public float forwardInput;
    public string inputID;
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        horizontalInput = Input.GetAxis("Horizontal"+inputID);
        forwardInput = Input.GetAxis("Vertical"+inputID);
        //es gribu pabidit uz prieksu
        transform.Translate(Vector3.forward * Time.deltaTime * speed*forwardInput);
        transform.Rotate(Vector3.up, turnSpeed*Time.deltaTime*horizontalInput);
        
        
    }
}
