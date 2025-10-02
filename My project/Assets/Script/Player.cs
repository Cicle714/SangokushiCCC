using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class Player : MonoBehaviour
{

    [SerializeField]
    GameObject AttackArea;
    [SerializeField]
    List<Transform> MovePoint;
    [SerializeField]
    Transform MoveStartPos;
    int MoveNum;
    [SerializeField]
    float MoveTime;
    float MoveCount = 0;
    [SerializeField]
    List<GameObject> Arrow;

    bool Attack = false;
    bool noAttack = false;
    float AttackCount = 0;

    public float AttackTime = 5;
    public bool EnemyMaxAttack;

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

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == AttackArea)
        {
            StartCoroutine(AttackChance());
            Debug.Log("yobi");
        }
    }

    IEnumerator AttackChance()
    {
        Time.timeScale = 0.1f;
        int KeyNum = Random.Range(0, 3);
        while (!Attack) {
            Arrow[KeyNum].SetActive(true);
            AttackCount += Time.unscaledDeltaTime;
            switch (KeyNum)
            {
                case 0:
                    if (Input.GetKeyDown(KeyCode.UpArrow))
                    {
                        Attack = true;
                    }else if (GetKeyArrow())
                    {
                        noAttack = true;
                    }

                    break;
                    case 1:
                    if (Input.GetKeyDown(KeyCode.DownArrow))
                    {
                        Attack = true;
                    }
                    else if (GetKeyArrow())
                    {
                        noAttack = true;
                    }
                    break;
                    case 2:
                    if (Input.GetKeyDown(KeyCode.RightArrow))
                    {
                        Attack = true;
                    }
                    else if (GetKeyArrow())
                    {
                        noAttack = true;
                    }
                    break;
                    case 3:
                    if (Input.GetKeyDown(KeyCode.LeftArrow))
                    {
                        Attack = true;
                    }
                    else if (GetKeyArrow())
                    {
                        noAttack = true;
                    }
                    break;
            }

            Debug.Log(Attack);
            Debug.Log(AttackCount);
            if (AttackCount > AttackTime + 0.2f || noAttack)break;
            yield return null;
        }
        Arrow[KeyNum].SetActive(false);
        noAttack = false;
        Attack = false;
        AttackCount = 0;
        Time.timeScale = 1;
        Debug.Log("‚¨‚í‚è");
    }
    bool GetKeyArrow()
    {
        if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.DownArrow)) return true;

        return false;
    }
    
}
