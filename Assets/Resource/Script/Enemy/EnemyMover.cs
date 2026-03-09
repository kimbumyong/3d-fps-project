using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyMover : MonoBehaviour
{
    public Transform p1;              // 시작점
    public Transform p2;              // 끝점
    public float speed = 2f;          // 이동 속도 m/s
    public float waitAtEnds = 0.5f;   // 끝에서 잠깐 쉬는 시간
    public bool faceMoveDir = true;   // 진행 방향을 바라보게

    Transform from, to;
    float wait;

    void Start()
    {
        from = p1; to = p2;
        if (!from || !to)
            enabled = false;
    }

    void Update()
    {
        if (wait > 0f) { wait -= Time.deltaTime; return; }

        // 이동
        transform.position = Vector3.MoveTowards(transform.position, to.position, speed * Time.deltaTime);

        // 회전(선택)
        if (faceMoveDir)
        {
            Vector3 dir = (to.position - transform.position);
            dir.y = 0f;
            if (dir.sqrMagnitude > 0.001f)
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), 10f * Time.deltaTime);
        }

        // 도착 체크 → 왕복
        if (Vector3.Distance(transform.position, to.position) < 0.05f)
        {
            (from, to) = (to, from);
            wait = waitAtEnds;
        }
    }
}
