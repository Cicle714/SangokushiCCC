using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class Enemy : MonoBehaviour
{

    [SerializeField]
    List<Transform> MovePoint;
    [SerializeField]
    Transform MoveStartPos;
    int MoveNum;
    [SerializeField]
    float MoveTime;
    float MoveCount = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        transform.position = MovePoint[0].transform.position;
        MoveStartPos.transform.position = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        MoveCount += Time.deltaTime; Vector3 dir = MovePoint[MoveNum].position - transform.position;
        Quaternion lookRotation = Quaternion.LookRotation(dir);
        transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * 5f);
        transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * 5f);
        switch (MoveNum) 
        {
            case 0:
                transform.position = Vector3.Lerp(MoveStartPos.transform.position, MovePoint[1].transform.position, MoveCount/MoveTime);
            break;
            case 1:
                transform.position = Vector3.Slerp(MoveStartPos.transform.position, MovePoint[2].transform.position, MoveCount / (MoveTime));
                break;
            case 2:
                transform.position = Vector3.Lerp(MoveStartPos.transform.position, MovePoint[3].transform.position, MoveCount / MoveTime);
                break;
            case 3: transform.position = Vector3.Slerp(MoveStartPos.transform.position, MovePoint[0].transform.position, MoveCount/ (MoveTime ));
            break;
        }   
        if(MoveCount > MoveTime)
        {
            MoveStartPos.transform.position = transform.position;
            MoveNum++;
            if(MoveNum > 3)
            {
                MoveNum = 0;
            }
            MoveCount = 0;
        }
    }

}
