using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class fanRoll : MonoBehaviour
{
    public int fanRot = 0;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void FixedUpdate()
    {
        fanRot++;
        Quaternion Qrotation = Quaternion.Euler(fanRot, 0, 90);
        transform.rotation = Qrotation;
        fanRot%=360;

        //Vector3 rotationVector = new Vector3(fanRot, 0, 0);
        //Quaternion QQrotation = Quaternion.Euler(rotationVector);
        //transform.rotation=QQrotation;
    }
}
